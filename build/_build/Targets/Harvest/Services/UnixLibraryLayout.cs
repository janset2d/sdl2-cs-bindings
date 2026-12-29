using Build.Data.Manifest.Models;
using Build.Host.Runtime;
using Build.Targets.Harvest.Models;
using Build.Tools.Otool;
using Build.Tools.Readelf;
using Cake.Core;
using Cake.Core.IO;

namespace Build.Targets.Harvest.Services;

internal sealed class UnixLibraryLayout(ICakeContext context, IRuntimeProfile profile)
{
    private sealed record Library(LibraryManifest Manifest, FilePath Source, string Import, string Identity, IReadOnlyList<string> Dependencies);

    private readonly Dictionary<string, Library> _names = [with(StringComparer.Ordinal)];
    private readonly HashSet<Library> _linked = [];

    internal void Add(LibraryManifest manifest, IReadOnlyList<string> owned, DirectoryPath root)
    {
        var mac = profile.Family == RuntimeFamily.OSX;
        var import = $"lib{manifest.Name}.{(mac ? "dylib" : "so")}";
        var files = owned
            .Select(path => new FilePath(path))
            .Where(file => file.GetDirectory().Equals(root) && (mac ? file.GetExtension() == ".dylib" : file.GetFilename().FullPath.Contains(".so", StringComparison.Ordinal)))
            .ToArray();
        var real = files.Select(Resolve).Distinct().ToArray();

        if (real.Length != 1 || !files.Contains(real[0]))
        {
            throw new InvalidDataException($"{manifest.Name} needs one installed library in {root}, found [{string.Join(", ", real.AsEnumerable())}].");
        }

        var source = real[0];
        Library library;

        if (mac)
        {
            var dylib = context.ReadMachOLibrary(source);
            library = new Library(manifest, source, import, System.IO.Path.GetFileName(dylib.InstallName), dylib.LinkedLibraries);
            CheckName(library, dylib.InstallName, library);
        }
        else
        {
            var elf = context.ReadElfLibrary(source);
            library = new Library(manifest, source, import, elf.Soname ?? throw new InvalidDataException($"{source} has no SONAME."), elf.Needed);
            CheckName(library, library.Identity, library);
        }

        var names = files.Select(file => file.GetFilename().FullPath).Append(import).Append(library.Identity).Distinct(StringComparer.Ordinal);

        foreach (var name in names)
        {
            if (_names.TryGetValue(name, out var prior))
            {
                throw new InvalidDataException($"{prior.Manifest.Name} and {manifest.Name} both claim '{name}'.");
            }

            _names.Add(name, library);
        }
    }

    internal void CheckDependencies()
    {
        foreach (var library in _names.Values.Distinct())
        {
            foreach (var dependency in library.Dependencies)
            {
                if (_names.TryGetValue(System.IO.Path.GetFileName(dependency), out var target))
                {
                    CheckName(library, dependency, target);

                    if (target != library)
                    {
                        _linked.Add(target);
                    }
                }
            }
        }
    }

    internal IEnumerable<DeploymentAction> Plan(LibraryManifest manifest, DirectoryPath output, BinaryClosure closure)
    {
        var library = _names.Values.First(item => item.Manifest.Name == manifest.Name);

        if (!closure.IsPrimaryFile(library.Source.FullPath))
        {
            throw new InvalidDataException($"{library.Source} is absent from the primary binaries of {manifest.Name}.");
        }

        var name = manifest.IsCoreLib || _linked.Contains(library) ? library.Identity : library.Import;
        var real = output.CombineWithFilePath(name);
        yield return new FileCopyAction(library.Source, real, manifest.VcpkgName, ArtifactOrigin.Primary);

        if (name != library.Import)
        {
            yield return new ForwardingLibraryAction(real, output.CombineWithFilePath(library.Import), profile.Rid);
        }
    }

    private FilePath Resolve(FilePath path)
    {
        var file = context.FileSystem.GetFile(path);

        if (!file.Exists)
        {
            throw new FileNotFoundException($"Missing vcpkg library: {path}.");
        }

        // Cake exposes the link flag, but only FileInfo can follow the chain to its final target.
        return !file.Attributes.HasFlag(FileAttributes.ReparsePoint) ? path
            : new FilePath(new FileInfo(path.FullPath).ResolveLinkTarget(true)?.FullName ?? throw new InvalidDataException($"Broken link: {path}."));
    }

    private void CheckName(Library from, string reference, Library to)
    {
        var name = to.Identity;
        var matches = profile.Family == RuntimeFamily.OSX ? reference == $"@rpath/{name}" || reference == $"@loader_path/{name}" : reference == name;

        if (!matches || name is "" or "." or ".." || System.IO.Path.GetFileName(name) != name)
        {
            throw new InvalidDataException($"{from.Source} names '{reference}' for {to.Source}, expected '{name}' with a relocatable path.");
        }
    }
}
