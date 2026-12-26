using System.IO.Compression;
using System.Reflection;
using System.Reflection.Emit;

namespace Build.Tests.Fixtures;

internal static class PackageAssemblyFixture
{
    public static IReadOnlyList<string> SupportedFrameworks { get; } = ["netstandard2.0", "net472", "net10.0", "net11.0"];

    public static Task<byte[]> WithPublicEnums(string assemblyName = "Fixture", params string[] enumNames) =>
        WithPublicEnums(SupportedFrameworks, assemblyName, enumNames);

    public static Task<byte[]> WithPublicEnums(IEnumerable<string> frameworks, string assemblyName, params string[] enumNames) =>
        WithPublicEnums(assemblyName, frameworks.Select(framework => $"lib/{framework}/{assemblyName}.dll"), enumNames);

    public static async Task<byte[]> WithPublicEnums(string assemblyName, IEnumerable<string> assets, params string[] enumNames)
    {
        var assembly = new PersistedAssemblyBuilder(new AssemblyName(assemblyName), typeof(object).Assembly);
        var module = assembly.DefineDynamicModule(assemblyName);

        foreach (var name in enumNames)
        {
            var definition = module.DefineEnum(name, TypeAttributes.Public, typeof(int));
            definition.DefineLiteral("None", 0);
            definition.CreateType();
        }

        using var package = new MemoryStream();

        await using (var archive = new ZipArchive(package, ZipArchiveMode.Create, leaveOpen: true))
        {
            using var image = new MemoryStream();
            assembly.Save(image);

            foreach (var asset in assets)
            {
                await using var entry = await archive.CreateEntry(asset).OpenAsync();
                image.Position = 0;
                await image.CopyToAsync(entry);
            }

            archive.CreateEntry("Fixture.nuspec");
        }

        return package.ToArray();
    }
}
