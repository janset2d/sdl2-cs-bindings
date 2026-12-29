using System.Runtime.InteropServices;
using Build.Targets.Harvest.Models;
using Build.Tests.Fixtures;
using Build.Tools.ForwardingLibrary;
using Build.Tools.Otool;
using Build.Tools.Readelf;
using Cake.Core;
using Cake.Core.Configuration;
using Cake.Core.IO;
using Cake.Core.Tooling;
using NSubstitute;
using Path = System.IO.Path;

namespace Build.Tests.Integration;

public sealed class ForwardingLibraryToolTests
{
    private const string Source = "int answer(void) { return 42; }";

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int Answer();

    [Test]
    [NonWindowsOnly]
    public async Task Create_Should_Expose_The_Real_Library_Function_Through_The_Forwarder()
    {
        using var directory = new TempDirectory("native tools ");
        var context = CreateContext();
        var mac = OperatingSystem.IsMacOS();
        var source = Path.Combine(directory.Path, "real.c");
        var realName = mac ? "libreal.1.dylib" : "libreal.so.1";
        var alias = mac ? "libforward.dylib" : "libforward.so";
        var real = Path.Combine(directory.Path, realName);
        var output = Path.Combine(directory.Path, alias);
        await File.WriteAllTextAsync(source, Source);
        new FixtureCompiler(context).Compile(source, realName, real);
        var arm = RuntimeInformation.ProcessArchitecture == Architecture.Arm64;
        var settings = new ForwardingLibrarySettings(real, alias, output) { MacOSArchitecture = arm ? "arm64" : "x86_64" };

        context.CreateForwardingLibrary(settings);
        new ForwardingLibraryAction(real, output, $"{(mac ? "osx" : "linux")}-{(arm ? "arm64" : "x64")}").Verify(context);

        if (mac)
        {
            var target = context.ReadMachOLibrary(real);
            var forwarder = context.ReadMachOLibrary(output);
            await Assert.That(target.InstallName).IsEqualTo($"@rpath/{realName}");
            await Assert.That(forwarder.InstallName).IsEqualTo($"@rpath/{alias}");
            await Assert.That(forwarder.ReexportedLibraries).Contains(target.InstallName);
            await Assert.That(forwarder.RPaths).Contains("@loader_path");
            await Assert.That(forwarder.MinimumVersion).IsEqualTo(new Version(11, 0));
        }
        else
        {
            var target = context.ReadElfLibrary(real);
            var forwarder = context.ReadElfLibrary(output);
            await Assert.That(target.Soname).IsEqualTo(realName);
            await Assert.That(forwarder.Soname).IsEqualTo(alias);
            await Assert.That(forwarder.Needed).Contains(realName);
            await Assert.That(forwarder.RunPath).IsEqualTo("$ORIGIN");
            await Assert.That(forwarder.GnuStackFlags).IsEqualTo("RW");
        }

        var handle = NativeLibrary.Load(output);

        try
        {
            var answer = Marshal.GetDelegateForFunctionPointer<Answer>(NativeLibrary.GetExport(handle, "answer"));
            await Assert.That(answer()).IsEqualTo(42);
        }
        finally
        {
            NativeLibrary.Free(handle);
        }
    }

    private static ICakeContext CreateContext()
    {
        var context = Substitute.For<ICakeContext>();
        var environment = new CakeEnvironment(new CakePlatform(), new CakeRuntime());
        var files = new FileSystem();
        var log = new TestLog();
        var configuration = new CakeConfiguration(new Dictionary<string, string>(StringComparer.Ordinal));
        var strategy = new ToolResolutionStrategy(files, environment, new Globber(files, environment), configuration, log);
        var tools = new ToolLocator(environment, new ToolRepository(environment), strategy);
        context.Environment.Returns(environment);
        context.FileSystem.Returns(files);
        context.Tools.Returns(tools);
        context.ProcessRunner.Returns(new ProcessRunner(files, environment, log, tools, configuration));
        return context;
    }

    private sealed class FixtureCompiler(ICakeContext context)
        : Tool<ToolSettings>(context.FileSystem, context.Environment, context.ProcessRunner, context.Tools)
    {
        protected override string GetToolName() => OperatingSystem.IsMacOS() ? "clang" : "gcc";

        protected override IEnumerable<string> GetToolExecutableNames() => [GetToolName()];

        public void Compile(string source, string name, string output)
        {
            var flags = OperatingSystem.IsMacOS() ? $"-dynamiclib -mmacosx-version-min=11.0 -install_name @rpath/{name}" : $"-shared -fPIC -Wl,-soname,{name}";
            var arguments = new ProcessArgumentBuilder().Append(flags).AppendQuoted(source).Append("-o").AppendQuoted(output);
            Run(new ToolSettings(), arguments);
        }
    }
}
