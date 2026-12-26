using Build.Targets.GenerateBindings;
using Build.Tests.Fixtures;

namespace Build.Tests.Scenarios.GenerateBindings;

public sealed class AudioCvtTests
{
    private const string Fixture = "BindingGeneration/Generation/audio-cvt.cs.txt";

    [Test]
    [Arguments("Compat")]
    [Arguments("Modern")]
    public async Task PostProcess_Should_Keep_Imports_And_Filters_On_The_Same_Native_Pointer(string codegen)
    {
        var output = await GenerateAsync(codegen, FixtureLoader.Load(Fixture));

        await Assert.That(output).Contains("readonly unsafe ref struct SDL_AudioCVT");
        await Assert.That(output).Contains("struct SDL_AudioCVTStorage");
        await Assert.That(output).Contains("SDL_ConvertAudio(SDL_AudioCVTNative* cvt)");
        await Assert.That(output).Contains("delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void>");
        await Assert.That(output).DoesNotContain("SDL_AudioCVT*");

        await Assert.That(await GenerateAsync(codegen, output)).IsEqualTo(output);
    }

    [Test]
    [Arguments("")]
    [Arguments("namespace SDL2 { public struct Other { } }")]
    public async Task PostProcess_Should_Reject_Missing_Audio_When_The_Header_Is_Selected(string input)
    {
        await Assert.That(() => (Task)GenerateAsync("Compat", input))
            .Throws<InvalidOperationException>()
            .WithMessageContaining("missing SDL_AudioCVT", StringComparison.Ordinal);
    }

    [Test]
    [Arguments("double len_ratio", "long len_ratio")]
    [Arguments("SDL_AudioFilter e4", "nint e4")]
    [Arguments("public SDL_AudioFilter e9;", "")]
    [Arguments("public int len;", "public int extra; public int len;")]
    [Arguments("SDL_AudioCVT* cvt", "SDL_AudioCVT cvt")]
    public async Task PostProcess_Should_Refuse_Changes_To_The_Native_Contract(string before, string after)
    {
        var input = FixtureLoader.Load(Fixture).Replace(before, after, StringComparison.Ordinal);

        await Assert.That(() => (Task)GenerateAsync("Modern", input))
            .Throws<InvalidOperationException>()
            .WithMessageContaining("audio-cvt:", StringComparison.Ordinal);
    }

    [Test]
    public async Task PostProcess_Should_Refuse_A_Second_Declaration_In_Another_File()
    {
        var input = FixtureLoader.Load(Fixture);

        await Assert.That(() => (Task)GenerateAsync("Modern", input, input))
            .Throws<InvalidOperationException>()
            .WithMessageContaining("duplicate SDL_AudioCVT", StringComparison.Ordinal);
    }

    private static async Task<string> GenerateAsync(string codegen, string input, string otherFile = "")
    {
        var path = $"Janset.SDL2.Core/Generated/{codegen}/SDL_audio.g.cs";
        var world = PostProcessFixture.World().WithTextFile(path, input).WithTextFile($"Janset.SDL2.Core/Generated/{codegen}/SDL_other.g.cs", otherFile);
        var config = await PostProcessFixture.ConfigAsync(world);
        var profile = ManifestFixture.RealCoreLibrary.BindingGeneration with { IsCoreLib = true };
        var directory = world.RepoRoot.CombineWithFilePath(path).GetDirectory();

        foreach (var pass in BindingPostProcess.Invocations([profile]).Where(pass => pass.Codegen == codegen && pass.Mode == "audio-cvt"))
        {
            await BindingPostProcess.ApplyAsync(world.CakeContext, config, profile, directory, pass.Mode);
        }

        return world.ReadAllText(path);
    }
}
