using System.Globalization;
using System.IO.Compression;
using Build.Data.PackageFeed;
using Cake.Testing;

namespace Build.Tests.Fixtures;

internal static class NuGetFeedData
{
    public const string AuthToken = "ignored";
    public const string Commit = "764c0c5eacd4a8ed00347ee084a8a01ec20b5d96";

    public static NuGetProtocolFeedClient CreateRealClient() => new(new FakeLog());

    public static async Task<string> WritePackageWithSymbolsAsync(string sourceDir)
    {
        var packagePath = await WriteMinimalNupkgAsync(sourceDir, "Test.Pkg", "1.0.0");
        var symbolPath = Path.ChangeExtension(packagePath, ".symbols.nupkg");
        File.Copy(packagePath, symbolPath);

        await using (var archive = await ZipFile.OpenAsync(symbolPath, ZipArchiveMode.Update))
        {
            archive.CreateEntry("symbols.pdb");
        }

        File.Copy(symbolPath, Path.ChangeExtension(packagePath, ".snupkg"));
        return packagePath;
    }

    public static async Task<string> WriteMinimalNupkgAsync(string feedDir, string packageId, string version)
    {
        var nupkgPath = Path.Combine(feedDir, $"{packageId}.{version}.nupkg");
        await using var fs = File.Create(nupkgPath);
        await using var archive = new ZipArchive(fs, ZipArchiveMode.Create);

        var nuspecEntry = archive.CreateEntry($"{packageId}.nuspec");
        await using var nuspecStream = await nuspecEntry.OpenAsync();
        await using var writer = new StreamWriter(nuspecStream);
        await writer.WriteAsync(string.Format(
            CultureInfo.InvariantCulture,
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
            "<package xmlns=\"http://schemas.microsoft.com/packaging/2010/07/nuspec.xsd\">" +
            "<metadata>" +
            "<id>{0}</id>" +
            "<version>{1}</version>" +
            "<authors>test</authors>" +
            "<description>test</description>" +
            "<repository type=\"git\" commit=\"" + Commit + "\" />" +
            "</metadata>" +
            "</package>",
            packageId,
            version));

        return nupkgPath;
    }
}
