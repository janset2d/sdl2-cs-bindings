using System.Collections.Immutable;
using Build.Data.BindingGeneration.Models;
using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class CallbackFormsRewriterTests
{
    private const string Source = "BindingGeneration/Generation/callback-forms.cs.txt";
    private const string Warning = "/// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>";

    private static readonly BindingGenerationConfig Profile = ManifestFixture.RealManifest.LibraryManifests[0].BindingGeneration with
    {
        FamilyId = "sdl2-core",
        RawForms = [],
        FriendlyForms = ImmutableDictionary<string, ImmutableDictionary<string, string>>.Empty
            .Add("SDL_GetSpec", ImmutableDictionary<string, string>.Empty.Add("spec", "out")),
        CallbackTypes = ImmutableDictionary<string, string>.Empty
            .Add("SDL_AudioCallback", "void (Span<byte> stream)")
            .Add("SDL_HitTest", "SDL_HitTestResult (SDL_Window win, in SDL_Point area)")
            .Add("SDL_Effect", "void (int chan, Span<byte> stream)")
            .Add("SDL_EffectDone", "void (int chan)")
            .Add("SDL_EventFilter", "bool (ref SDL_Event @event)")
            .Add("SDL_FinishedCallback", "void (int channel)")
            .Add("SDL_TimerCallback", "uint (uint interval)"),
        CallbackForms = ImmutableDictionary<string, string>.Empty
            .Add("SDL_OpenDevice", "until SDL_CloseDevice")
            .Add("SDL_SetHitTest", "slot of window until SDL_DestroyWindow")
            .Add("SDL_AddEffect", "until the call of d")
            .Add("SDL_SetFilter", "slot")
            .Add("SDL_Finished", "slot")
            .Add("SDL_AddTimer", "until zero or SDL_RemoveTimer"),
        RawCallbacks = ImmutableDictionary<string, ImmutableList<string>>.Empty.Add("A reason.", ["SDL_Desc_Update", "SDL_GetHook", "SDL_SetHook"]),
    };

    /// <summary>Modern .NET gets the address of a static method, and only the older frameworks get a delegate that the runtime turns into one.</summary>
    [Test]
    [Arguments(true, "[UnmanagedCallersOnly(", "Marshal.")]
    [Arguments(false, "Marshal.GetFunctionPointerForDelegate(Rooted)", "[UnmanagedCallersOnly(")]
    public async Task Rewrite_Should_Reach_The_Delegate_As_The_Backend_Can(bool isModern, string expected, string unexpected)
    {
        var rewriter = new CallbackFormsRewriter(Profile, isModern);
        var output = PostProcessFixture.RewriteToLf(FixtureLoader.Load(Source), rewriter);

        await Assert.That(rewriter.ThrowOnErrors).ThrowsNothing();
        await Assert.That(output).Contains(expected);
        await Assert.That(output).DoesNotContain(unexpected);
        await Assert.That(output).Contains("public static void SDL_SetFilter(SDL_EventFilter? filter)");
        await Assert.That(output).Contains("SDL_FinishedPtr([NativeTypeName(\"SDL_FinishedCallback\")]").Because("a null fits both forms of a callback without user data");
        await Assert.That(output).Contains("private static extern SDL_bool SDL_RemoveTimer_Import(");
        await Assert.That(output).Contains($"{Warning}\n        #if NET5_0_OR_GREATER").Because("the platform stands between the warning and the function");
        await Assert.That(output.Split(Warning).Length - 1).IsEqualTo(7).Because("seven functions take a callback, and the others only have, fill or give one");
    }

    /// <summary>SDL can give the number to the next device before the call is back, and no test against SDL can hold that moment.</summary>
    [Test]
    public async Task Rewrite_Should_Look_An_Owner_Up_Before_The_Call_That_Ends_It()
    {
        await Assert.That(PostProcessFixture.RewriteToLf(FixtureLoader.Load(Source), new CallbackFormsRewriter(Profile, isModern: true)))
            .Contains("var number = owners?.NumberOf((nint)dev) ?? 0;\n            SDL_CloseDevice_Import(dev);\n            owners?.Remove(number);");
    }

    [Test]
    public async Task Rewrite_Should_Give_The_Delegate_An_Enum_That_The_Roster_Of_Enums_Knows()
    {
        var typed = Profile with
        {
            CallbackTypes = Profile.CallbackTypes.SetItem("SDL_FinishedCallback", "void (SDL_LogCategory channel)"),
            EnumTyping = ImmutableDictionary<string, ImmutableList<string>>.Empty.Add("SDL_LogCategory", ["SDL_Log*.category"]),
        };
        var output = PostProcessFixture.RewriteToLf(FixtureLoader.Load(Source), new CallbackFormsRewriter(typed, isModern: true));

        await Assert.That(output).Contains("public delegate void SDL_FinishedCallback(SDL_LogCategory channel);");
        await Assert.That(output).Contains("Current?.Invoke((SDL_LogCategory)channel);");
        await Assert.That(Errors(typed with { EnumTyping = [] })).Contains("callback_types describes another callback than the header");
    }

    [Test]
    public async Task Rewrite_Should_Ask_For_A_Decision_About_A_Function_And_About_A_Field()
    {
        var undecided = Profile with { RawCallbacks = Profile.RawCallbacks.SetItem("A reason.", ["SDL_GetHook"]) };

        await Assert.That(Errors(undecided)).IsEqualTo(
            "callback-forms: sdl2-core: 'SDL_Desc_Update' has a callback: say in callback_forms how long SDL keeps it, or name it in raw_callbacks with the reason; " +
            "'SDL_SetHook' has a callback: say in callback_forms how long SDL keeps it, or name it in raw_callbacks with the reason.");
    }

    [Test]
    [Arguments("SDL_SetFilter", "SDL_EventFilter", "forever", "bool (ref SDL_Event @event)")]
    [Arguments("SDL_AddTimer", "SDL_TimerCallback", "slot", "uint (uint interval)")]
    [Arguments("SDL_AddTimer", "SDL_TimerCallback", "until SDL_RemoveTimer", "uint (uint interval)")]
    [Arguments("SDL_Finished", "SDL_FinishedCallback", "call", "void (int channel)")]
    [Arguments("SDL_Finished", "SDL_FinishedCallback", "slot", "void (uint channel)")]
    [Arguments("SDL_Finished", "SDL_FinishedCallback", "slot", "void ()")]
    [Arguments("SDL_Finished", "SDL_FinishedCallback", "slot", "void (int channel, int other)")]
    [Arguments("SDL_Finished", "SDL_FinishedCallback", "slot", "bool (int channel)")]
    [Arguments("SDL_SetFilter", "SDL_EventFilter", "slot", "bool (SDL_Event @event)")]
    [Arguments("SDL_SetHitTest", "SDL_HitTest", "slot of win until SDL_DestroyWindow", "SDL_HitTestResult (SDL_Window win, in SDL_Point area)")]
    [Arguments("SDL_AddEffect", "SDL_Effect", "until the call of done", "void (int chan, Span<byte> stream)")]
    [Arguments("SDL_AddEffect", "SDL_Effect", "call", "void (int chan, Span<byte> stream)")]
    [Arguments("SDL_SetFilter", "SDL_EventFilter", "slot", "bool ref SDL_Event @event")]
    public async Task Rewrite_Should_Refuse_What_The_Header_Rules_Out(string function, string type, string lifetime, string signature)
    {
        var profile = Profile with { CallbackForms = Profile.CallbackForms.SetItem(function, lifetime), CallbackTypes = Profile.CallbackTypes.SetItem(type, signature) };

        await Assert.That(Errors(profile)).Contains($"'{function}' takes no '{lifetime}', or callback_types describes another callback than the header");
    }

    [Test]
    public async Task Rewrite_Should_Refuse_A_Leftover_And_A_Function_In_Both_Lists()
    {
        var profile = Profile with
        {
            CallbackTypes = Profile.CallbackTypes.Add("SDL_GoneCallback", "void ()"),
            CallbackForms = Profile.CallbackForms.SetItem("SDL_AddTimer", "until zero or SDL_StopTimer"),
            RawCallbacks = Profile.RawCallbacks.Add("Another reason.", ["SDL_Finished"]),
        };

        await Assert.That(Errors(profile)).IsEqualTo(
            "callback-forms: sdl2-core: 'SDL_Finished' stands in callback_forms and in raw_callbacks; nothing with a callback is named 'SDL_GoneCallback'; " +
            "nothing with a callback is named 'SDL_StopTimer'.");
    }

    private static string Errors(BindingGenerationConfig profile)
    {
        var rewriter = new CallbackFormsRewriter(profile, isModern: true);
        PostProcessFixture.Rewrite(FixtureLoader.Load(Source), rewriter);
        return Assert.Throws<InvalidOperationException>(rewriter.ThrowOnErrors).Message;
    }
}
