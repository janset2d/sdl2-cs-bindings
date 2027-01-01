# Adding a Library

Date: 2027-01-02

The steps that bring one more SDL library through the whole pipeline: vcpkg, manifest, generator, packages, tests, CI. Each step ends
with a command that proves it. The pages that a step links own their rules; this page owns the order, the proofs and the places that
nothing else names. The last section says what differs for SDL3.

Expect some 900 lines by hand for a library of 35 functions: over a quarter in the manifest, a sixth copied from a sibling, over 40 % in tests.
Take [SDL2_ttf](../../src/SDL2.Ttf/) as the sibling when the library has texts, spans or handles, and [SDL2_gfx](../../src/SDL2.Gfx/) when it has none.

## Before you start

- Work in a checkout with its submodules, and with a C++ developer environment on Windows. With only the Build Tools installed, run `vcvarsall.bat` first:
  without it the host may find no `dumpbin`.
- Read the library's header and its C source at the pinned version. Steps 3 and 4 ask who frees, how long a pointer lives, what NULL means and what
  holds a length, and the header alone does not say it.
- List what the siblings have. This finds the files that no check names:

```bash
git grep -il gfx -- ':!external' ':!*.g.cs' ':!*/.generated-stamp'
```

## 1. Native library

Follow the first two steps of [Add a satellite family](native-dependency-maintenance.md#add-a-satellite-family): the port with its version in `vcpkg.json`,
the port matcher of the triplets and its line for macOS, then `library_manifests` and `package_families` in the [manifest](../../build/manifest.json).

```pwsh
dotnet run --file tools.cs -- build --target EnsureVcpkgDependencies --rid win-x64
```

**Proof:** the library and its header are in `vcpkg_installed/x64-windows-hybrid/`, below `bin` and `include/SDL2`.

The full generation also reads SDL2's export list from vcpkg's build folder. A warm binary cache does not unpack it, and the generator then says that
`SDL_DYNAPI_entry` is excluded and no header names it. The way out is the clone in the [generator image](../../docker/binding-generator.Dockerfile).

## 2. Projects

Copy both projects of the sibling and rename them: [the managed one](../../src/) with its `Support` folder, and [the native one](../../src/native/) with
`buildTransitive`. Link `NativeText.cs` when the library has a text, and `PreformattedText.cs` when it has a variadic function. Add both to the solution with
exactly these options; without them the command follows the references, adds foreign projects and may leave out yours:

```bash
dotnet sln Janset.SDL2.sln add --include-references false --solution-folder src src/SDL2.Net/SDL2.Net.csproj
dotnet sln Janset.SDL2.sln add --include-references false --solution-folder src/native src/native/SDL2.Net.Native/SDL2.Net.Native.csproj
```

**Proof:** `git diff Janset.SDL2.sln` shows two new projects and nothing else.

## 3. Generator settings

Add `binding_generation` to the library, its family to `family_order`, a [response file](../../build/binding-generation/rsp/) and a
[macro header](../../build/binding-generation/macros/). [Configuration](../architecture/binding-generation.md#configuration-owns-scope-code-owns-mechanism) describes each
field, and the [audit](binding-generator-maintenance.md#configuration-audit) says what to read before you fill it.

- A handle whose typedef is the pointer (`typedef struct _X *X;`) needs a remap from the tag to the typedef. Put it into the response file of the family:
  one for a single header does not reach the macro header.
- A header that Core lists under `left_out` as "no binding yet" leaves that list.
- `peer_evidence` wants a file name even when SDL2-CS has no such library.
- Compare the comments of the header with the C code: what a result means, what a failure leaves behind, what the caller has to set. The entry `mistakes`
  corrects the tooltip.

**Proof:** run this until it ends with 0. Each stop names one decision that is missing; the reason stands in `artifacts/binding-generation/generation-run.md`.

```pwsh
dotnet tool restore
dotnet run --file tools.cs -- generate-bindings --execute --scope sdl2-net
```

## 4. What the generator does not ask

It stays silent about these, so look for them yourself:

| Look for | How |
|---|---|
| An inline function of the header | It is translated without a question. Compile, and read its body: a cast between two handles or a compiler builtin does not work in C# |
| A struct that the header names only by its tag | `grep '^} \*' vcpkg_installed/x64-windows-hybrid/include/SDL2/SDL_net.h`. Decide between a handle and an entry in `records` |
| A new constant | Read the constants at the end of the generated class. Exclude what describes the C compiler |

When a function needs a new rule in the generator, [propose it](workflow.md#design-proposals). C# by hand is for what no rule can serve, and
[a gate](../../build/_build.Tests/Integration/RepositoryGates/HandWrittenBindingsGateTests.cs) asks for its reason. Such a file also joins the `CA1707` section of
[.editorconfig](../../.editorconfig), which the maintainer approves.

**Proof:** the managed project builds without a warning, and after the full generation the other families differ in their stamps only:

```pwsh
dotnet build src/SDL2.Net/SDL2.Net.csproj -c Release
dotnet run --file tools.cs -- generate-bindings --execute
git status --short src
```

## 5. Tests and checks

Run `git add` first: the repository gates and the ledger read only files that Git knows. Then extend each place below. **Most checks do not notice a library
that is missing in them.** The last column is how you see today that the check covers yours.

| Check | Where it lists the libraries | It covers yours when |
|---|---|---|
| Build-host suite | Reasons and source versions in the gate above, [ledger](../../build/_build.Tests/Integration/QualityGates/suppression-ledger.baseline) | It fails without the entries |
| Clone gate | [Baseline](quality-gates.md#clone-gate), because every family carries the same `NativeTypeNameAttribute.cs` | It fails and names the file |
| Native reader | [Handles](../../build/_build.ClangSharp.Tests/ClangSharpFrontendTests.cs) | It fails and names each missing row of the layout inventory |
| Native smoke | `find_package` and the link list in `CMakeLists.txt`, and a call in `main.c` of the [C program](../../tests/smoke-tests/native-smoke/) | **Silent.** The log of the stage prints a section for the library |
| Native layout | `binding_layout.c`, `binding_layout.inc` and `binding_macros.inc` of the same program; [mappings](../../tests/layout-proof/LayoutMappings.cs) and macro owner of the layout proof, and its project | **Silent.** `grep -c SDL2_net artifacts/binding-layout/win-x64/native.json` is not 0. A row on one side alone fails |
| API text | [Project](../../tests/api-snapshot/ApiSnapshot.csproj), asset list, class list, baseline | **Silent.** Its output names `(Net)`, and there is a baseline for the library |
| Exports | The class and one function of each new static dependency in [NativeExportsAbiTests](../../tests/abi-tests/NativeExportsAbiTests.cs) | **Silent.** Its output names the class |
| ABI | [Project](../../tests/abi-tests/AbiTests.csproj), `LoadedLibraryAbiTests`, `GuardedBuffers`, version macros | **Silent** until the project knows it. The spans of the manifest then fail without an entry in `GuardedBuffers` |
| Packages | The version in [Janset.Smoke.props](../../build/msbuild/Janset.Smoke.props), the reference and its guard in `Janset.Smoke.targets`, the five [consumer projects](../../tests/smoke-tests/package-smoke/) that cover all families | It fails and names the project. **Silent** about the calls: add one to each of those programs and a test of behaviour to the consumer, which the [public preview](../architecture/packaging-and-release.md#promotion-gates) requires for each family |
| Workflows | Two lists each in [ci.yml](../../.github/workflows/ci.yml) and [binding-checks.yml](../../.github/workflows/binding-checks.yml) | **Silent.** The four lists name the project |

Commit before the next command: the layout proof refuses a receipt whose C sources are not the committed ones.

**Proof:** every stage passes, and the third column holds for your library. `ci-sim` does not run the build-host suite, the native reader, the API text
and the clone gate; run them too, with the commands in [quality gates](quality-gates.md#completion-gate).

```pwsh
dotnet run --file tools.cs -- ci-sim
```

## 6. Documents

The `Package` stage writes the version table of the [README](../../README.md). By hand come its package list and status, the header's notice in the
[notices](../../THIRD-PARTY-NOTICES.txt), the [release command](../architecture/packaging-and-release.md#each-wave) with all versions, and the
[roadmap](../ROADMAP.md) when the library changes the direction. Nothing checks these four. `PackageValidationTests` asks for the last public version in [Janset.PackageValidation.props](../../build/msbuild/Janset.PackageValidation.props); except a new library there until its first release.

**Proof:** this lists no page that still counts or names the libraries without yours:

```bash
git grep -nE 'Mixer.*Ttf|Ttf.*Gfx|\b(five|six) (libraries|packages|assemblies)' -- '*.md' '*.txt' ':!docs/adr'
```

## 7. Other platforms and release

`ci-sim` proves one RID. [Developing](developing.md#cross-os-validation-loop) says how the others follow. From the merge on, every release wave takes the
library along, because a wave holds all families of the manifest.

## An SDL3 library

The steps stay; these places know only SDL2 today, and SDL3's Core has to change them before the first satellite:

- **Core identity:** the manifest allows exactly one `core_lib`, and the handles of every satellite come from it.
- **Generator:** the headers stand in another include folder with their own shims and platform macros, and their annotation is `SDL_DECLSPEC`, which some checks of comments do not read.
  `bool` has one byte ([ABI policy](../architecture/binding-abi-policy.md#sdl_bool)).
- **Native checks:** one C program cannot include the headers of both generations, so the layout receipt needs a second one.
- **Consumer projects:** each takes one generation, and the scope check asks every one of them for all families of the manifest.
- **Names:** `sdl3-<role>`, `Janset.SDL3.<Role>` and the port matcher of the triplets. The version properties of the smoke projects exist already.
