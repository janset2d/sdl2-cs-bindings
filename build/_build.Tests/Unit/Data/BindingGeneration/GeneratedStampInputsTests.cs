using Build.Data.BindingGeneration;
using Build.Data.BindingGeneration.Models;
using Build.Data.Manifest;
using Build.Tests.Fixtures;
using TUnit.Assertions.Enums;

namespace Build.Tests.Unit.Data.BindingGeneration;

public sealed class GeneratedStampInputsTests
{
    [Test]
    public async Task CaptureHeadersAsync_Should_Require_The_Profile_Surface_Header_For_A_Satellite()
    {
        var world = GeneratedStampWorld.Create();
        var context = world.CreateBuildContext();
        var family = new BindingGenerationConfigRepository(new ManifestRepository(context, context.Paths.GetManifestFile())).Load("sdl2-image").Value;
        family = family with { RequiredSurfaceHeader = "umbrella.h" };
        var inputs = new GeneratedStampInputs(context, context.Paths);
        var stamp = await inputs.CaptureAsync(family, [], CancellationToken.None);
        var include = GeneratedStampWorld.IncludeDirectory(world);
        var error = await Assert.ThrowsAsync<Cake.Core.CakeException>(() => inputs.CaptureHeadersAsync(stamp, family, include, CancellationToken.None));
        await Assert.That(error!.Message).IsEqualTo("missing selected header: umbrella.h");
    }

    [Test]
    public async Task CaptureAsync_Should_Serialize_Identically_For_Reversed_Output_Discovery_And_Hash_Empty_Files()
    {
        var world = GeneratedStampWorld.Create();
        var context = world.CreateBuildContext();
        var family = new BindingGenerationConfigRepository(new ManifestRepository(context, context.Paths.GetManifestFile())).Load("sdl2-image").Value;
        var inputs = new GeneratedStampInputs(context, context.Paths);
        GeneratedFile[] generated = [new("Z.g.cs", ""), new("A.g.cs", "a\n")];
        var first = await inputs.CaptureAsync(family, generated, CancellationToken.None);
        var second = await inputs.CaptureAsync(family, [.. generated.Reverse()], CancellationToken.None);
        var repository = new GeneratedStampRepository(context);
        await repository.SaveAsync(world.RepoRoot.Combine("one"), first);
        await repository.SaveAsync(world.RepoRoot.Combine("two"), second);
        await Assert.That(world.ReadAllText("one/.generated-stamp")).IsEqualTo(world.ReadAllText("two/.generated-stamp"));
        await Assert.That(first.GeneratedFiles.Keys).IsEquivalentTo(["A.g.cs", "Z.g.cs"], CollectionOrdering.Matching);
        await Assert.That(first.GeneratedFiles["A.g.cs"]).IsEqualTo("sha256:87428fc522803d31065e7bce3cf03fe475096631e5e07bbd7a0fde60c4cf25c7");
        await Assert.That(first.GeneratedFiles["Z.g.cs"]).IsEqualTo("sha256:e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855");
        var headers = await inputs.CaptureHeadersAsync(first, family, GeneratedStampWorld.IncludeDirectory(world), CancellationToken.None);
        await Assert.That(headers!.HeaderCount).IsEqualTo(1);
        await Assert.That(headers.HeaderInputCount).IsEqualTo(6);
        await Assert.That(headers.SelectedHeaders).IsEquivalentTo(["SDL_image.h"], CollectionOrdering.Matching);
        await Assert.That(world.ReadAllText("one/.generated-stamp")).DoesNotContain("\r");
        await Assert.That(world.ReadAllText("one/.generated-stamp")).EndsWith("}\n");
        await Assert.That(world.ReadAllText("one/.generated-stamp")).DoesNotContain(context.Paths.RepoRoot.FullPath);
    }
}
