using Build.Targets.GenerateBindings.PostProcess;
using Build.Tests.Fixtures;

namespace Build.Tests.Unit.Targets.GenerateBindings.PostProcess;

public sealed class CompatCallbackTypingTests
{
    [Test]
    public async Task ApplyAsync_Should_Type_Parameters_Slots_Returns_And_Fields_From_Modern()
    {
        const string compat = """
            public static partial class SDL
            {
                public static extern void SDL_SetEventFilter([NativeTypeName("SDL_EventFilter")] IntPtr filter, nint userdata);
                public static extern int SDL_GetEventFilter(IntPtr* filter, nint* userdata);
                public static extern IntPtr SDL_GetDefaultAssertionHandler();
            }
            public partial struct SDL_AudioSpec
            {
                [NativeTypeName("SDL_AudioCallback")]
                public IntPtr callback;
                public nint userdata;
            }
            public partial struct SDL_VirtualJoystickDesc
            {
                [NativeTypeName("int (*)(void *, Uint16, Uint16) __attribute__((cdecl))")]
                public IntPtr Rumble;
            }
            """;
        const string modern = """
            public static unsafe partial class SDL
            {
                public static partial void SDL_SetEventFilter(delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> filter, nint userdata);
                public static partial int SDL_GetEventFilter(delegate* unmanaged[Cdecl]<nint, SDL_Event*, int>* filter, nint* userdata);
                public static partial delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> SDL_GetDefaultAssertionHandler();
            }
            public unsafe partial struct SDL_AudioSpec
            {
                public delegate* unmanaged[Cdecl]<nint, byte*, int, void> callback;
                public nint userdata;
            }
            public unsafe partial struct SDL_VirtualJoystickDesc
            {
                public delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> Rumble;
            }
            """;
        const string expected = """
            public static unsafe partial class SDL
            {
                public static extern void SDL_SetEventFilter([NativeTypeName("SDL_EventFilter")] delegate* unmanaged[Cdecl]<nint, SDL_Event*, int> filter, nint userdata);
                public static extern int SDL_GetEventFilter(delegate* unmanaged[Cdecl]<nint, SDL_Event*, int>* filter, nint* userdata);
                public static extern delegate* unmanaged[Cdecl]<SDL_AssertData*, nint, SDL_AssertState> SDL_GetDefaultAssertionHandler();
            }
            public unsafe partial struct SDL_AudioSpec
            {
                [NativeTypeName("SDL_AudioCallback")]
                public delegate* unmanaged[Cdecl]<nint, byte*, int, void> callback;
                public nint userdata;
            }
            public unsafe partial struct SDL_VirtualJoystickDesc
            {
                [NativeTypeName("int (*)(void *, Uint16, Uint16) __attribute__((cdecl))")]
                public delegate* unmanaged[Cdecl]<nint, ushort, ushort, int> Rumble;
            }
            """;
        var world = SeedBackends(compat, modern);

        await ApplyAsync(world);

        await Assert.That(world.ReadAllText("Generated/Compat/SDL.g.cs")).IsEqualTo(expected);
        await Assert.That(world.ReadAllText("Generated/Modern/SDL.g.cs")).IsEqualTo(modern);
    }

    [Test]
    public async Task ApplyAsync_Should_Type_A_Function_Pointer_Buffer_And_Its_Indexer()
    {
        const string compat = """
            public unsafe partial struct SDL_AudioCVT
            {
                public partial struct _filters_e__FixedBuffer
                {
                    public IntPtr e0;
                    public IntPtr e1;
                    public IntPtr e2;
                    public unsafe ref IntPtr this[int index]
                    {
                        get
                        {
                            fixed (IntPtr* pThis = &e0)
                            {
                                return ref pThis[index];
                            }
                        }
                    }
                }
            }
            """;
        const string typed = """
            public unsafe partial struct SDL_AudioCVT
            {
                public unsafe partial struct _filters_e__FixedBuffer
                {
                    public delegate* unmanaged[Cdecl]<SDL_AudioCVT*, ushort, void> e0;
                    public delegate* unmanaged[Cdecl]<SDL_AudioCVT*, ushort, void> e1;
                    public delegate* unmanaged[Cdecl]<SDL_AudioCVT*, ushort, void> e2;
                    public unsafe ref delegate* unmanaged[Cdecl]<SDL_AudioCVT*, ushort, void> this[int index]
                    {
                        get
                        {
                            fixed (delegate* unmanaged[Cdecl]<SDL_AudioCVT*, ushort, void>* pThis = &e0)
                            {
                                return ref pThis[index];
                            }
                        }
                    }
                }
            }
            """;
        var world = SeedBackends(compat, typed);

        await Assert.That(() => ApplyAsync(world)).ThrowsNothing();
        await Assert.That(world.ReadAllText("Generated/Compat/SDL.g.cs")).IsEqualTo(typed);
    }

    [Test]
    public async Task ApplyAsync_Should_Remove_Every_Compat_Delegate()
    {
        const string delegates = """
            public delegate int SDL_EventFilter(nint userdata, nint value);
            public delegate int SDL_blit(nint source, nint target);
            public delegate int SDL_ThreadFunction(nint data);
            """;
        const string retained = """public struct Watch { [NativeTypeName("SDL_EventFilter")] public nint Filter; }""";
        var world = SeedBackends(delegates + "\n" + retained, retained);

        await ApplyAsync(world);

        await Assert.That(world.ReadAllText("Generated/Compat/SDL.g.cs")).IsEqualTo(retained);
    }

    [Test]
    public async Task ApplyAsync_Should_Refuse_A_Slot_Without_A_Modern_Function_Pointer()
    {
        var world = SeedBackends("public partial struct Spec { public IntPtr Callback; }", "public partial struct Spec { public nint Callback; }")
            .WithTextFile("Generated/Modern/Platforms/GDK/SDL.g.cs", "public unsafe partial struct Spec { public delegate* unmanaged[Cdecl]<void> Callback; }");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ApplyAsync(world));

        await Assert.That(error?.Message).IsEqualTo("callback-typing: Compat callback slot 'SDL.g.cs|Spec.Callback' has no typed Modern counterpart.");
    }

    private static FakeCakeWorld SeedBackends(string compat, string modern) =>
        FakeCakeWorld.CreateLinux()
            .WithTextFile("Generated/Compat/SDL.g.cs", compat)
            .WithTextFile("Generated/Modern/SDL.g.cs", modern);

    private static Task ApplyAsync(FakeCakeWorld world) =>
        CompatCallbackTyping.ApplyAsync(new GeneratedSyntaxFiles(world.CakeContext), world.RepoRoot.Combine("Generated").Combine("Compat"));
}
