using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.Mixer
{
    [System.Flags]
    public enum MIX_InitFlags : int
    {
        MIX_INIT_FLAC = 0x00000001,
        MIX_INIT_MOD = 0x00000002,
        MIX_INIT_MP3 = 0x00000008,
        MIX_INIT_OGG = 0x00000010,
        MIX_INIT_MID = 0x00000020,
        MIX_INIT_OPUS = 0x00000040,
        MIX_INIT_WAVPACK = 0x00000080,
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct Mix_Chunk
    {
        public int allocated;

        [NativeTypeName("Uint8 *")]
        public byte* abuf;

        [NativeTypeName("Uint32")]
        public uint alen;

        [NativeTypeName("Uint8")]
        public byte volume;
    }

    #nullable enable
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct Mix_ChunkPtr : IEquatable<Mix_ChunkPtr>
    {
        private readonly nint _value;

        public Mix_ChunkPtr(Mix_Chunk* value) => _value = (nint)value;

        public static Mix_ChunkPtr Null => default;

        public Mix_Chunk* Value => (Mix_Chunk*)_value;

        public bool IsNull => _value == 0;

        public bool IsNotNull => _value != 0;

        public int allocated => Value->allocated;

        public Span<byte> abuf => new Span<byte>(Value->abuf, checked((int)Value->alen));

        public uint alen => Value->alen;

        public byte volume => Value->volume;

        public bool Equals(Mix_ChunkPtr other) => _value == other._value;

        public override bool Equals(object? obj) => obj is Mix_ChunkPtr other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();

        public static bool operator ==(Mix_ChunkPtr left, Mix_ChunkPtr right) => left.Equals(right);

        public static bool operator !=(Mix_ChunkPtr left, Mix_ChunkPtr right) => !left.Equals(right);

        public static implicit operator Mix_ChunkPtr(Mix_Chunk* value) => new Mix_ChunkPtr(value);

        public static implicit operator Mix_Chunk*(Mix_ChunkPtr value) => value.Value;

        public static explicit operator Mix_ChunkPtr(nint value) => new Mix_ChunkPtr((Mix_Chunk*)value);

        public static explicit operator nint(Mix_ChunkPtr value) => value._value;
    }
    #nullable restore

    public enum Mix_Fading : int
    {
        MIX_NO_FADING,
        MIX_FADING_OUT,
        MIX_FADING_IN,
    }

    public enum Mix_MusicType : int
    {
        MUS_NONE,
        MUS_CMD,
        MUS_WAV,
        MUS_MOD,
        MUS_MID,
        MUS_OGG,
        MUS_MP3,
        MUS_MP3_MAD_UNUSED,
        MUS_FLAC,
        MUS_MODPLUG_UNUSED,
        MUS_OPUS,
        MUS_WAVPACK,
        MUS_GME,
    }

    #nullable enable
    public delegate void Mix_MixCallback(Span<byte> stream);

    public delegate void Mix_MusicFinishedCallback();

    public delegate void Mix_ChannelFinishedCallback(int channel);

    public static unsafe partial class SDL_mixer
    {
        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_Linked_Version")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const SDL_version *")]
        public static partial SDL_version* Mix_Linked_VersionPtr();

        public static SDL_version Mix_Linked_Version()
        {
            var result = (nint)Mix_Linked_VersionPtr();
            return result == 0 ? default : *(SDL_version*)result;
        }

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial MIX_InitFlags Mix_Init(MIX_InitFlags flags);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_Quit();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_OpenAudio(int frequency, [NativeTypeName("Uint16")] ushort format, int channels, int chunksize);

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_OpenAudioDevice")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_OpenAudioDevicePtr(int frequency, [NativeTypeName("Uint16")] ushort format, int channels, int chunksize, [NativeTypeName("const char *")] byte* device, int allowed_changes);

        public static int Mix_OpenAudioDevice(int frequency, ushort format, int channels, int chunksize, string? device, int allowed_changes)
        {
            using var deviceText = new NativeText(device, stackalloc byte[NativeText.StackSize]);
            fixed (byte* devicePointer = deviceText)
            {
                return Mix_OpenAudioDevicePtr(frequency, format, channels, chunksize, devicePointer, allowed_changes);
            }
        }

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_PauseAudio(int pause_on);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_QuerySpec(int* frequency, [NativeTypeName("Uint16 *")] ushort* format, int* channels);

        public static int Mix_QuerySpec(out int frequency, out ushort format, out int channels)
        {
            int frequencyValue = default;
            ushort formatValue = default;
            int channelsValue = default;
            var result = Mix_QuerySpec(&frequencyValue, &formatValue, &channelsValue);
            frequency = frequencyValue;
            format = formatValue;
            channels = channelsValue;
            return result;
        }

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_AllocateChannels(int numchans);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_ChunkPtr Mix_LoadWAV_RW(SDL_RWops src, int freesrc);

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_LoadWAV")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_ChunkPtr Mix_LoadWAVPtr([NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Mix_ChunkPtr Mix_LoadWAV(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return Mix_LoadWAVPtr(filePointer);
            }
        }

        public static Mix_ChunkPtr Mix_LoadWAV(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return Mix_LoadWAVPtr(filePointer);
            }
        }

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_LoadMUS")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_Music Mix_LoadMUSPtr([NativeTypeName("const char *")] byte* file);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Mix_Music Mix_LoadMUS(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return Mix_LoadMUSPtr(filePointer);
            }
        }

        public static Mix_Music Mix_LoadMUS(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return Mix_LoadMUSPtr(filePointer);
            }
        }

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_Music Mix_LoadMUS_RW(SDL_RWops src, int freesrc);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_Music Mix_LoadMUSType_RW(SDL_RWops src, Mix_MusicType type, int freesrc);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_ChunkPtr Mix_QuickLoad_WAV([NativeTypeName("Uint8 *")] byte* mem);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_ChunkPtr Mix_QuickLoad_RAW([NativeTypeName("Uint8 *")] byte* mem, [NativeTypeName("Uint32")] uint len);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_FreeChunk(Mix_ChunkPtr chunk);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_FreeMusic(Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GetNumChunkDecoders();

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_GetChunkDecoder")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetChunkDecoderPtr(int index);

        public static string? Mix_GetChunkDecoder(int index)
        {
            var result = (nint)Mix_GetChunkDecoderPtr(index);
            return result == 0 ? null : NativeText.Read(result);
        }

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_HasChunkDecoder")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool Mix_HasChunkDecoderPtr([NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool Mix_HasChunkDecoder(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return Mix_HasChunkDecoderPtr(namePointer);
            }
        }

        public static SDL_bool Mix_HasChunkDecoder(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return Mix_HasChunkDecoderPtr(namePointer);
            }
        }

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GetNumMusicDecoders();

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_GetMusicDecoder")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetMusicDecoderPtr(int index);

        public static string? Mix_GetMusicDecoder(int index)
        {
            var result = (nint)Mix_GetMusicDecoderPtr(index);
            return result == 0 ? null : NativeText.Read(result);
        }

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_HasMusicDecoder")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool Mix_HasMusicDecoderPtr([NativeTypeName("const char *")] byte* name);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool Mix_HasMusicDecoder(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return Mix_HasMusicDecoderPtr(namePointer);
            }
        }

        public static SDL_bool Mix_HasMusicDecoder(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return Mix_HasMusicDecoderPtr(namePointer);
            }
        }

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_MusicType Mix_GetMusicType([NativeTypeName("const Mix_Music *")] Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetMusicTitle([NativeTypeName("const Mix_Music *")] Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetMusicTitleTag([NativeTypeName("const Mix_Music *")] Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetMusicArtistTag([NativeTypeName("const Mix_Music *")] Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetMusicAlbumTag([NativeTypeName("const Mix_Music *")] Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetMusicCopyrightTag([NativeTypeName("const Mix_Music *")] Mix_Music music);

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_SetPostMix([NativeTypeName("Mix_MixCallback")] delegate* unmanaged[Cdecl]<nint, byte*, int, void> mix_func, [NativeTypeName("void*")] nint arg);

        /// <summary>
        /// Takes a method or a lambda and keeps it alive until another one or <see langword="null"/> takes its place.
        /// An exception that leaves it ends the process.
        /// </summary>
        public static void Mix_SetPostMix(Mix_MixCallback? mix_func)
        {
            if (mix_func is null)
            {
                Mix_SetPostMix(null, 0);
                Mix_SetPostMixCallbacks.Current = null;
                return;
            }

            Mix_SetPostMixCallbacks.Current = mix_func;
            Mix_SetPostMix(Mix_SetPostMixCallbacks.Pointer, 0);
        }

        private static class Mix_SetPostMixCallbacks
        {
            internal static volatile Mix_MixCallback? Current;
            internal static delegate* unmanaged[Cdecl]<nint, byte*, int, void> Pointer => &Run;

            [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
            private static void Run(nint userdata, byte* stream, int streamLength)
            {
                try
                {
                    Current?.Invoke(new Span<byte>(stream, streamLength));
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_SetPostMix", error);
                    throw;
                }
            }
        }

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_HookMusic([NativeTypeName("Mix_MixCallback")] delegate* unmanaged[Cdecl]<nint, byte*, int, void> mix_func, [NativeTypeName("void*")] nint arg);

        /// <summary>
        /// Takes a method or a lambda and keeps it alive until another one or <see langword="null"/> takes its place.
        /// An exception that leaves it ends the process.
        /// </summary>
        public static void Mix_HookMusic(Mix_MixCallback? mix_func)
        {
            if (mix_func is null)
            {
                Mix_HookMusic(null, 0);
                Mix_HookMusicCallbacks.Current = null;
                return;
            }

            Mix_HookMusicCallbacks.Current = mix_func;
            Mix_HookMusic(Mix_HookMusicCallbacks.Pointer, 0);
        }

        private static class Mix_HookMusicCallbacks
        {
            internal static volatile Mix_MixCallback? Current;
            internal static delegate* unmanaged[Cdecl]<nint, byte*, int, void> Pointer => &Run;

            [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
            private static void Run(nint userdata, byte* stream, int streamLength)
            {
                try
                {
                    Current?.Invoke(new Span<byte>(stream, streamLength));
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_HookMusic", error);
                    throw;
                }
            }
        }

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_HookMusicFinished")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_HookMusicFinishedPtr([NativeTypeName("Mix_MusicFinishedCallback")] delegate* unmanaged[Cdecl]<void> music_finished);

        /// <summary>
        /// Takes a method or a lambda and keeps it alive until another one or <see langword="null"/> takes its place.
        /// An exception that leaves it ends the process.
        /// </summary>
        public static void Mix_HookMusicFinished(Mix_MusicFinishedCallback? music_finished)
        {
            if (music_finished is null)
            {
                Mix_HookMusicFinishedPtr(null);
                Mix_HookMusicFinishedCallbacks.Current = null;
                return;
            }

            Mix_HookMusicFinishedCallbacks.Current = music_finished;
            Mix_HookMusicFinishedPtr(Mix_HookMusicFinishedCallbacks.Pointer);
        }

        private static class Mix_HookMusicFinishedCallbacks
        {
            internal static volatile Mix_MusicFinishedCallback? Current;
            internal static delegate* unmanaged[Cdecl]<void> Pointer => &Run;

            [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
            private static void Run()
            {
                try
                {
                    Current?.Invoke();
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_HookMusicFinished", error);
                    throw;
                }
            }
        }

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint Mix_GetMusicHookData();

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_ChannelFinished")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_ChannelFinishedPtr([NativeTypeName("Mix_ChannelFinishedCallback")] delegate* unmanaged[Cdecl]<int, void> channel_finished);

        /// <summary>
        /// Takes a method or a lambda and keeps it alive until another one or <see langword="null"/> takes its place.
        /// An exception that leaves it ends the process.
        /// </summary>
        public static void Mix_ChannelFinished(Mix_ChannelFinishedCallback? channel_finished)
        {
            if (channel_finished is null)
            {
                Mix_ChannelFinishedPtr(null);
                Mix_ChannelFinishedCallbacks.Current = null;
                return;
            }

            Mix_ChannelFinishedCallbacks.Current = channel_finished;
            Mix_ChannelFinishedPtr(Mix_ChannelFinishedCallbacks.Pointer);
        }

        private static class Mix_ChannelFinishedCallbacks
        {
            internal static volatile Mix_ChannelFinishedCallback? Current;
            internal static delegate* unmanaged[Cdecl]<int, void> Pointer => &Run;

            [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
            private static void Run(int channel)
            {
                try
                {
                    Current?.Invoke(channel);
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_ChannelFinished", error);
                    throw;
                }
            }
        }

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_RegisterEffect(int chan, [NativeTypeName("Mix_EffectFunc_t")] delegate* unmanaged[Cdecl]<int, nint, int, nint, void> f, [NativeTypeName("Mix_EffectDone_t")] delegate* unmanaged[Cdecl]<int, nint, void> d, [NativeTypeName("void*")] nint arg);

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_UnregisterEffect(int channel, [NativeTypeName("Mix_EffectFunc_t")] delegate* unmanaged[Cdecl]<int, nint, int, nint, void> f);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_UnregisterAllEffects(int channel);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetPanning(int channel, [NativeTypeName("Uint8")] byte left, [NativeTypeName("Uint8")] byte right);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetPosition(int channel, [NativeTypeName("Sint16")] short angle, [NativeTypeName("Uint8")] byte distance);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetDistance(int channel, [NativeTypeName("Uint8")] byte distance);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetReverseStereo(int channel, int flip);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_ReserveChannels(int num);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GroupChannel(int which, int tag);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GroupChannels(int from, int to, int tag);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GroupAvailable(int tag);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GroupCount(int tag);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GroupOldest(int tag);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GroupNewer(int tag);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_PlayChannel(int channel, Mix_ChunkPtr chunk, int loops);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_PlayChannelTimed(int channel, Mix_ChunkPtr chunk, int loops, int ticks);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_PlayMusic(Mix_Music music, int loops);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_FadeInMusic(Mix_Music music, int loops, int ms);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_FadeInMusicPos(Mix_Music music, int loops, int ms, double position);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_FadeInChannel(int channel, Mix_ChunkPtr chunk, int loops, int ms);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_FadeInChannelTimed(int channel, Mix_ChunkPtr chunk, int loops, int ms, int ticks);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_Volume(int channel, int volume);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_VolumeChunk(Mix_ChunkPtr chunk, int volume);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_VolumeMusic(int volume);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GetMusicVolume(Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_MasterVolume(int volume);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_HaltChannel(int channel);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_HaltGroup(int tag);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_HaltMusic();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_ExpireChannel(int channel, int ticks);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_FadeOutChannel(int which, int ms);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_FadeOutGroup(int tag, int ms);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_FadeOutMusic(int ms);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_Fading Mix_FadingMusic();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_Fading Mix_FadingChannel(int which);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_Pause(int channel);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_Resume(int channel);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_Paused(int channel);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_PauseMusic();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_ResumeMusic();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_RewindMusic();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_PausedMusic();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_ModMusicJumpToOrder(int order);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_StartTrack(Mix_Music music, int track);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GetNumTracks(Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetMusicPosition(double position);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial double Mix_GetMusicPosition(Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial double Mix_MusicDuration(Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial double Mix_GetMusicLoopStartTime(Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial double Mix_GetMusicLoopEndTime(Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial double Mix_GetMusicLoopLengthTime(Mix_Music music);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_Playing(int channel);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_PlayingMusic();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetMusicCMD([NativeTypeName("const char *")] byte* command);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetSynchroValue(int value);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_GetSynchroValue();

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetSoundFonts([NativeTypeName("const char *")] byte* paths);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetSoundFonts();

        /// <remarks>An exception must not leave the callback: on Windows it ends the call of SDL halfway and leaves the lock of SDL held.</remarks>
        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_EachSoundFont([NativeTypeName("Mix_EachSoundFontCallback")] delegate* unmanaged[Cdecl]<byte*, nint, int> function, [NativeTypeName("void*")] nint data);

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_SetTimidityCfg")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int Mix_SetTimidityCfgPtr([NativeTypeName("const char *")] byte* path);

        public static int Mix_SetTimidityCfg(string? path)
        {
            using var pathText = new NativeText(path, stackalloc byte[NativeText.StackSize]);
            fixed (byte* pathPointer = pathText)
            {
                return Mix_SetTimidityCfgPtr(pathPointer);
            }
        }

        [LibraryImport("SDL2_mixer", EntryPoint = "Mix_GetTimidityCfg")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* Mix_GetTimidityCfgPtr();

        public static string? Mix_GetTimidityCfg()
        {
            var result = (nint)Mix_GetTimidityCfgPtr();
            return result == 0 ? null : NativeText.Read(result);
        }

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial Mix_ChunkPtr Mix_GetChunk(int channel);

        [LibraryImport("SDL2_mixer")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void Mix_CloseAudio();

        [NativeTypeName("#define SDL_MIXER_MAJOR_VERSION 2")]
        public const int SDL_MIXER_MAJOR_VERSION = 2;

        [NativeTypeName("#define SDL_MIXER_MINOR_VERSION 8")]
        public const int SDL_MIXER_MINOR_VERSION = 8;

        [NativeTypeName("#define SDL_MIXER_PATCHLEVEL 2")]
        public const int SDL_MIXER_PATCHLEVEL = 2;

        [NativeTypeName("#define MIX_MAJOR_VERSION SDL_MIXER_MAJOR_VERSION")]
        public const int MIX_MAJOR_VERSION = 2;

        [NativeTypeName("#define MIX_MINOR_VERSION SDL_MIXER_MINOR_VERSION")]
        public const int MIX_MINOR_VERSION = 8;

        [NativeTypeName("#define MIX_PATCHLEVEL SDL_MIXER_PATCHLEVEL")]
        public const int MIX_PATCHLEVEL = 2;

        [NativeTypeName("#define SDL_MIXER_COMPILEDVERSION SDL_VERSIONNUM(SDL_MIXER_MAJOR_VERSION, SDL_MIXER_MINOR_VERSION, SDL_MIXER_PATCHLEVEL)")]
        public const int SDL_MIXER_COMPILEDVERSION = ((2) * 1000 + (8) * 100 + (2));

        [NativeTypeName("#define MIX_CHANNELS 8")]
        public const int MIX_CHANNELS = 8;

        [NativeTypeName("#define MIX_DEFAULT_FREQUENCY 44100")]
        public const int MIX_DEFAULT_FREQUENCY = 44100;

        [NativeTypeName("#define MIX_DEFAULT_CHANNELS 2")]
        public const int MIX_DEFAULT_CHANNELS = 2;

        [NativeTypeName("#define MIX_MAX_VOLUME SDL_MIX_MAXVOLUME")]
        public const int MIX_MAX_VOLUME = 128;

        [NativeTypeName("#define MIX_CHANNEL_POST (-2)")]
        public const int MIX_CHANNEL_POST = (-2);

        [NativeTypeName("#define MIX_EFFECTSMAXSPEED \"MIX_EFFECTSMAXSPEED\"")]
        public static ReadOnlySpan<byte> MIX_EFFECTSMAXSPEED => "MIX_EFFECTSMAXSPEED"u8;
    }
    #nullable restore
}
