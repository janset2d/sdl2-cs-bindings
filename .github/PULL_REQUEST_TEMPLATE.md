<!--
Thank you for contributing to Janset.SDL2!
Please fill out this template to help us review your pull request.
-->

## 📝 Description

**What goes wrong today, and for whom?**
The problem in the words of the person who has it. Then what is different now.

**From now on:** What has to be installed, downloaded, reachable or run that was not before, on a developer's machine, in CI or in a
release, and which supported user or contributor would notice if it were missing? Or "nothing".

**Related Issue(s):**

- Fixes #(issue number)
- Closes #(issue number)
- Related to #(issue number)

**Size:** The approved lines and the real ones, product and tests apart, or "not priced".

**Proposed squash:**

```text
type(scope): title

message
```

## 🔄 Type of Change

- [ ] 🐛 Bug fix (non-breaking change that fixes an issue)
- [ ] ✨ New feature (non-breaking change that adds functionality)
- [ ] 💥 Breaking change (fix or feature that would cause existing functionality to not work as expected)
- [ ] 📚 Documentation update
- [ ] 🧹 Code cleanup/refactoring
- [ ] ⚡ Performance improvement
- [ ] 🧪 Test improvements
- [ ] 🔧 Build, CI, or tooling

## 🎯 Native Contract & API Surface

- [ ] No change to the public API surface
- [ ] Public API changed **deliberately**, and the API baseline of each changed library is updated in this PR
- [ ] Generated output changed, and it was produced by the generator — **not** hand-edited
- [ ] `dotnet run --file tools.cs -- generate-bindings --check` passes, and it checked the header content too
- [ ] The vcpkg pins are untouched, or the refresh follows
  [native maintenance](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/engineering/native-dependency-maintenance.md)
- [ ] Nothing under `external/` was hand-edited

## 🧪 Testing

**How has this been tested?**

- [ ] Verified against the real native library (say which version below)
- [ ] Verified on the downlevel targets (`net472` / `netstandard2.0`)
- [ ] Package consumer smoke run

**New tests:** Name each new test and the defect that only it catches, or write "none" and how the change was
proven. See
[testing style §1](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/engineering/testing-style.md#1-a-test-protects-the-product).
For a removed test, name the fault you planted and the check that turned red, or say that its subject is gone.

**Test Environment:**

- SDL version and RID:
- Target frameworks tested:
- Operating systems:

## ✅ Completion Gate

Run from the repository root — see
[`docs/engineering/quality-gates.md`](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/engineering/quality-gates.md):

- [ ] The local check in `quality-gates.md` passes

## 📚 Documentation

- [ ] Code is self-documenting with clear naming
- [ ] XML documentation comments added/updated for public APIs
- [ ] `README.md` updated (if needed)
- [ ] Breaking changes documented with impact and migration path

## ✅ Code Quality Checklist

- [ ] Code follows the project's coding standards
- [ ] No new analyzer warnings; any new suppression follows the policy in
  [`docs/engineering/slop-review.md`](https://github.com/janset2d/sdl2-cs-bindings/blob/master/docs/engineering/slop-review.md)
  and is named below
- [ ] The change passes the slop rubric in the same file
- [ ] No tests skipped, weakened, or deleted to make the suite pass
- [ ] Branch is up to date with the target branch, no merge conflicts
- [ ] Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/) and carry **no
  AI-attribution trailers**

## 🔍 Additional Notes

**Breaking Changes:**
If this is a breaking change, describe the impact and the migration path for users.

**Performance Impact:**
Describe any performance implications. If this is a performance change, attach the benchmark
evidence rather than an estimate.

**Dependencies:**
List any new dependencies or version changes.

## 🎯 Reviewer Focus Areas

**Please pay special attention to:**

- [ ] Correctness against the pinned C headers
- [ ] Public API and ABI compatibility
- [ ] Multi-target behavior (`netstandard2.0` / `net472` differences)
- [ ] Ownership, cancellation, disposal, and callback lifetime
- [ ] Security implications (credentials, process lifetime, untrusted files and lengths)
- [ ] Tests: a real defect that nothing catches, such as a refusal path, or a new test that protects nothing
- [ ] Documentation completeness

## 📸 Examples

If applicable, show the change in action.

```csharp
// Example usage
```

---

By submitting this pull request, I confirm that:

- [ ] I have read and agree to the project's
  [Code of Conduct](https://github.com/janset2d/sdl2-cs-bindings/blob/master/.github/CODE_OF_CONDUCT.md)
- [ ] My contribution is licensed under the same terms as the project (MIT License)
