using Cake.Core.IO;

namespace Build.Targets.Package.Models;

public sealed record PackageArtifacts(
    FilePath ManagedPackage, FilePath ManagedSymbolsPackage, FilePath NativePackage, DateTimeOffset NativePackStarted, DateTimeOffset NativePackFinished,
    string? ReleaseCommit = null, bool SourceChanged = false);
