using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2.Mixer
{
    /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="MIX_InitFlags"]/*'/>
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

    /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Chunk"]/*'/>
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
    /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Chunk"]/*'/>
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

    /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Fading"]/*'/>
    public enum Mix_Fading : int
    {
        MIX_NO_FADING,
        MIX_FADING_OUT,
        MIX_FADING_IN,
    }

    /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_MusicType"]/*'/>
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

    /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_EffectFunc_t"]/*'/>
    public delegate void Mix_EffectFunc_t(int chan, Span<byte> stream);

    /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_EffectDone_t"]/*'/>
    public delegate void Mix_EffectDone_t(int chan);

    public delegate bool Mix_EachSoundFontCallback(string path);

    public static unsafe partial class SDL_mixer
    {
        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Linked_Version"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_Linked_Version")]
        [return: NativeTypeName("const SDL_version *")]
        public static extern SDL_version* Mix_Linked_VersionPtr();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Linked_Version()"]/*'/>
        public static SDL_version Mix_Linked_Version()
        {
            var result = (nint)Mix_Linked_VersionPtr();
            return result == 0 ? default : *(SDL_version*)result;
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Init"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern MIX_InitFlags Mix_Init(MIX_InitFlags flags);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Quit"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_Quit();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_OpenAudio"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_OpenAudio(int frequency, [NativeTypeName("Uint16")] ushort format, int channels, int chunksize);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_OpenAudioDevice"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_OpenAudioDevice")]
        public static extern int Mix_OpenAudioDevicePtr(int frequency, [NativeTypeName("Uint16")] ushort format, int channels, int chunksize, [NativeTypeName("const char *")] byte* device, int allowed_changes);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_OpenAudioDevice(int, ushort, int, int, string, int)"]/*'/>
        public static int Mix_OpenAudioDevice(int frequency, ushort format, int channels, int chunksize, string? device, int allowed_changes)
        {
            using var deviceText = new NativeText(device, stackalloc byte[NativeText.StackSize]);
            fixed (byte* devicePointer = deviceText)
            {
                return Mix_OpenAudioDevicePtr(frequency, format, channels, chunksize, devicePointer, allowed_changes);
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_PauseAudio"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_PauseAudio(int pause_on);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_QuerySpec"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_QuerySpec(int* frequency, [NativeTypeName("Uint16 *")] ushort* format, int* channels);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_QuerySpec(out int, out ushort, out int)"]/*'/>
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

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_AllocateChannels"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_AllocateChannels(int numchans);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_LoadWAV_RW"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_ChunkPtr Mix_LoadWAV_RW(SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_LoadWAV"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_LoadWAV")]
        public static extern Mix_ChunkPtr Mix_LoadWAVPtr([NativeTypeName("const char *")] byte* file);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_LoadWAV(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Mix_ChunkPtr Mix_LoadWAV(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return Mix_LoadWAVPtr(filePointer);
            }
        }

        /// <inheritdoc cref="Mix_LoadWAV(string)"/>
        public static Mix_ChunkPtr Mix_LoadWAV(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return Mix_LoadWAVPtr(filePointer);
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_LoadMUS"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_LoadMUS")]
        public static extern Mix_Music Mix_LoadMUSPtr([NativeTypeName("const char *")] byte* file);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_LoadMUS(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static Mix_Music Mix_LoadMUS(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return Mix_LoadMUSPtr(filePointer);
            }
        }

        /// <inheritdoc cref="Mix_LoadMUS(string)"/>
        public static Mix_Music Mix_LoadMUS(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            {
                return Mix_LoadMUSPtr(filePointer);
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_LoadMUS_RW"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_Music Mix_LoadMUS_RW(SDL_RWops src, int freesrc);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_LoadMUSType_RW"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_Music Mix_LoadMUSType_RW(SDL_RWops src, Mix_MusicType type, int freesrc);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_QuickLoad_WAV"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_ChunkPtr Mix_QuickLoad_WAV([NativeTypeName("Uint8 *")] byte* mem);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_QuickLoad_RAW"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_ChunkPtr Mix_QuickLoad_RAW([NativeTypeName("Uint8 *")] byte* mem, [NativeTypeName("Uint32")] uint len);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FreeChunk"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_FreeChunk(Mix_ChunkPtr chunk);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FreeMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_FreeMusic(Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetNumChunkDecoders"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GetNumChunkDecoders();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetChunkDecoder"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_GetChunkDecoder")]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetChunkDecoderPtr(int index);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetChunkDecoder(int)"]/*'/>
        public static string? Mix_GetChunkDecoder(int index)
        {
            var result = (nint)Mix_GetChunkDecoderPtr(index);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HasChunkDecoder"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_HasChunkDecoder")]
        public static extern SDL_bool Mix_HasChunkDecoderPtr([NativeTypeName("const char *")] byte* name);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HasChunkDecoder(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool Mix_HasChunkDecoder(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return Mix_HasChunkDecoderPtr(namePointer);
            }
        }

        /// <inheritdoc cref="Mix_HasChunkDecoder(string)"/>
        public static SDL_bool Mix_HasChunkDecoder(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return Mix_HasChunkDecoderPtr(namePointer);
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetNumMusicDecoders"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GetNumMusicDecoders();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicDecoder"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_GetMusicDecoder")]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetMusicDecoderPtr(int index);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicDecoder(int)"]/*'/>
        public static string? Mix_GetMusicDecoder(int index)
        {
            var result = (nint)Mix_GetMusicDecoderPtr(index);
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HasMusicDecoder"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_HasMusicDecoder")]
        public static extern SDL_bool Mix_HasMusicDecoderPtr([NativeTypeName("const char *")] byte* name);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HasMusicDecoder(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool Mix_HasMusicDecoder(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return Mix_HasMusicDecoderPtr(namePointer);
            }
        }

        /// <inheritdoc cref="Mix_HasMusicDecoder(string)"/>
        public static SDL_bool Mix_HasMusicDecoder(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return Mix_HasMusicDecoderPtr(namePointer);
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicType"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_MusicType Mix_GetMusicType([NativeTypeName("const Mix_Music *")] Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicTitle"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetMusicTitle([NativeTypeName("const Mix_Music *")] Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicTitleTag"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetMusicTitleTag([NativeTypeName("const Mix_Music *")] Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicArtistTag"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetMusicArtistTag([NativeTypeName("const Mix_Music *")] Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicAlbumTag"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetMusicAlbumTag([NativeTypeName("const Mix_Music *")] Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicCopyrightTag"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetMusicCopyrightTag([NativeTypeName("const Mix_Music *")] Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetPostMix"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_SetPostMix([NativeTypeName("Mix_MixCallback")] delegate* unmanaged[Cdecl]<nint, byte*, int, void> mix_func, [NativeTypeName("void*")] nint arg);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetPostMix(Mix_MixCallback?)"]/*'/>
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
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void Native(nint userdata, byte* stream, int streamLength);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<nint, byte*, int, void> Pointer => (delegate* unmanaged[Cdecl]<nint, byte*, int, void> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static void Run(nint userdata, byte* stream, int streamLength)
            {
                try
                {
                    Current?.Invoke(new Span<byte>((void*)stream, streamLength));
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_SetPostMix", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HookMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_HookMusic([NativeTypeName("Mix_MixCallback")] delegate* unmanaged[Cdecl]<nint, byte*, int, void> mix_func, [NativeTypeName("void*")] nint arg);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HookMusic(Mix_MixCallback?)"]/*'/>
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
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void Native(nint userdata, byte* stream, int streamLength);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<nint, byte*, int, void> Pointer => (delegate* unmanaged[Cdecl]<nint, byte*, int, void> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static void Run(nint userdata, byte* stream, int streamLength)
            {
                try
                {
                    Current?.Invoke(new Span<byte>((void*)stream, streamLength));
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_HookMusic", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HookMusicFinished"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_HookMusicFinished")]
        public static extern void Mix_HookMusicFinishedPtr([NativeTypeName("Mix_MusicFinishedCallback")] delegate* unmanaged[Cdecl]<void> music_finished);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HookMusicFinished(Mix_MusicFinishedCallback?)"]/*'/>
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
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void Native();
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<void> Pointer => (delegate* unmanaged[Cdecl]<void> )Marshal.GetFunctionPointerForDelegate(Rooted);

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

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicHookData"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("void*")]
        public static extern nint Mix_GetMusicHookData();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_ChannelFinished"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_ChannelFinished")]
        public static extern void Mix_ChannelFinishedPtr([NativeTypeName("Mix_ChannelFinishedCallback")] delegate* unmanaged[Cdecl]<int, void> channel_finished);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_ChannelFinished(Mix_ChannelFinishedCallback?)"]/*'/>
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
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void Native(int channel);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<int, void> Pointer => (delegate* unmanaged[Cdecl]<int, void> )Marshal.GetFunctionPointerForDelegate(Rooted);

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

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_RegisterEffect"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_RegisterEffect(int chan, [NativeTypeName("Mix_EffectFunc_t")] delegate* unmanaged[Cdecl]<int, nint, int, nint, void> f, [NativeTypeName("Mix_EffectDone_t")] delegate* unmanaged[Cdecl]<int, nint, void> d, [NativeTypeName("void*")] nint arg);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_RegisterEffect(int, Mix_EffectFunc_t, Mix_EffectDone_t?)"]/*'/>
        public static int Mix_RegisterEffect(int chan, Mix_EffectFunc_t f, Mix_EffectDone_t? d = null)
        {
            var number = Mix_RegisterEffectCallbacks.Table.Add(f ?? throw new ArgumentNullException(nameof(f)), last: d);
            var result = Mix_RegisterEffect(chan, Mix_RegisterEffectCallbacks.Pointer, Mix_RegisterEffectCallbacks.LastPointer, number);
            if (result == 0)
            {
                Mix_RegisterEffectCallbacks.Table.Remove(number);
            }

            return result;
        }

        private static class Mix_RegisterEffectCallbacks
        {
            internal static readonly CallbackTable<Mix_EffectFunc_t> Table = new CallbackTable<Mix_EffectFunc_t>();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void Native(int chan, nint stream, int streamLength, nint userdata);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<int, nint, int, nint, void> Pointer => (delegate* unmanaged[Cdecl]<int, nint, int, nint, void> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static void Run(int chan, nint stream, int streamLength, nint userdata)
            {
                try
                {
                    Table.Find(userdata)?.Invoke(chan, new Span<byte>((void*)stream, streamLength));
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_RegisterEffect", error);
                    throw;
                }
            }

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void NativeLast(int chan, nint userdata);
            private static readonly NativeLast RootedLast = RunLast;
            internal static delegate* unmanaged[Cdecl]<int, nint, void> LastPointer => (delegate* unmanaged[Cdecl]<int, nint, void> )Marshal.GetFunctionPointerForDelegate(RootedLast);

            private static void RunLast(int chan, nint userdata)
            {
                try
                {
                    ((Mix_EffectDone_t? )Table.TakeLast(userdata))?.Invoke(chan);
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_RegisterEffect", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_UnregisterEffect"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_UnregisterEffect(int channel, [NativeTypeName("Mix_EffectFunc_t")] delegate* unmanaged[Cdecl]<int, nint, int, nint, void> f);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_UnregisterAllEffects"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_UnregisterAllEffects(int channel);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetPanning"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_SetPanning(int channel, [NativeTypeName("Uint8")] byte left, [NativeTypeName("Uint8")] byte right);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetPosition"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_SetPosition(int channel, [NativeTypeName("Sint16")] short angle, [NativeTypeName("Uint8")] byte distance);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetDistance"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_SetDistance(int channel, [NativeTypeName("Uint8")] byte distance);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetReverseStereo"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_SetReverseStereo(int channel, int flip);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_ReserveChannels"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_ReserveChannels(int num);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GroupChannel"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GroupChannel(int which, int tag);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GroupChannels"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GroupChannels(int from, int to, int tag);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GroupAvailable"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GroupAvailable(int tag);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GroupCount"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GroupCount(int tag);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GroupOldest"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GroupOldest(int tag);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GroupNewer"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GroupNewer(int tag);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_PlayChannel"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_PlayChannel(int channel, Mix_ChunkPtr chunk, int loops);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_PlayChannelTimed"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_PlayChannelTimed(int channel, Mix_ChunkPtr chunk, int loops, int ticks);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_PlayMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_PlayMusic(Mix_Music music, int loops);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadeInMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_FadeInMusic(Mix_Music music, int loops, int ms);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadeInMusicPos"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_FadeInMusicPos(Mix_Music music, int loops, int ms, double position);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadeInChannel"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_FadeInChannel(int channel, Mix_ChunkPtr chunk, int loops, int ms);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadeInChannelTimed"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_FadeInChannelTimed(int channel, Mix_ChunkPtr chunk, int loops, int ms, int ticks);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Volume"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_Volume(int channel, int volume);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_VolumeChunk"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_VolumeChunk(Mix_ChunkPtr chunk, int volume);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_VolumeMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_VolumeMusic(int volume);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicVolume"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GetMusicVolume(Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_MasterVolume"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_MasterVolume(int volume);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HaltChannel"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_HaltChannel(int channel);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HaltGroup"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_HaltGroup(int tag);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_HaltMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_HaltMusic();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_ExpireChannel"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_ExpireChannel(int channel, int ticks);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadeOutChannel"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_FadeOutChannel(int which, int ms);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadeOutGroup"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_FadeOutGroup(int tag, int ms);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadeOutMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_FadeOutMusic(int ms);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadingMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_Fading Mix_FadingMusic();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_FadingChannel"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_Fading Mix_FadingChannel(int which);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Pause"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_Pause(int channel);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Resume"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_Resume(int channel);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Paused"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_Paused(int channel);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_PauseMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_PauseMusic();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_ResumeMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_ResumeMusic();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_RewindMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_RewindMusic();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_PausedMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_PausedMusic();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_ModMusicJumpToOrder"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_ModMusicJumpToOrder(int order);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_StartTrack"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_StartTrack(Mix_Music music, int track);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetNumTracks"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GetNumTracks(Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetMusicPosition"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_SetMusicPosition(double position);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicPosition"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double Mix_GetMusicPosition(Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_MusicDuration"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double Mix_MusicDuration(Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicLoopStartTime"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double Mix_GetMusicLoopStartTime(Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicLoopEndTime"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double Mix_GetMusicLoopEndTime(Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetMusicLoopLengthTime"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double Mix_GetMusicLoopLengthTime(Mix_Music music);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_Playing"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_Playing(int channel);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_PlayingMusic"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_PlayingMusic();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetMusicCMD"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_SetMusicCMD([NativeTypeName("const char *")] byte* command);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetSynchroValue"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_SetSynchroValue(int value);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetSynchroValue"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_GetSynchroValue();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetSoundFonts"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_SetSoundFonts([NativeTypeName("const char *")] byte* paths);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetSoundFonts"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetSoundFonts();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_EachSoundFont"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Mix_EachSoundFont([NativeTypeName("Mix_EachSoundFontCallback")] delegate* unmanaged[Cdecl]<byte*, nint, int> function, [NativeTypeName("void*")] nint data);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_EachSoundFont(Mix_EachSoundFontCallback)"]/*'/>
        public static int Mix_EachSoundFont(Mix_EachSoundFontCallback function)
        {
            var number = Mix_EachSoundFontCallbacks.Table.Add(function ?? throw new ArgumentNullException(nameof(function)));
            var result = Mix_EachSoundFont(Mix_EachSoundFontCallbacks.Pointer, number);
            Mix_EachSoundFontCallbacks.Table.Remove(number);
            return result;
        }

        private static class Mix_EachSoundFontCallbacks
        {
            internal static readonly CallbackTable<Mix_EachSoundFontCallback> Table = new CallbackTable<Mix_EachSoundFontCallback>();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate int Native(byte* path, nint userdata);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<byte*, nint, int> Pointer => (delegate* unmanaged[Cdecl]<byte*, nint, int> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static int Run(byte* path, nint userdata)
            {
                try
                {
                    return Table.Find(userdata)?.Invoke(NativeText.Read((nint)path)) == false ? 0 : 1;
                }
                catch (Exception error)
                {
                    CallbackFailure.End("Mix_EachSoundFont", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetTimidityCfg"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_SetTimidityCfg")]
        public static extern int Mix_SetTimidityCfgPtr([NativeTypeName("const char *")] byte* path);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_SetTimidityCfg(string)"]/*'/>
        public static int Mix_SetTimidityCfg(string? path)
        {
            using var pathText = new NativeText(path, stackalloc byte[NativeText.StackSize]);
            fixed (byte* pathPointer = pathText)
            {
                return Mix_SetTimidityCfgPtr(pathPointer);
            }
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetTimidityCfg"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "Mix_GetTimidityCfg")]
        [return: NativeTypeName("const char *")]
        public static extern byte* Mix_GetTimidityCfgPtr();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetTimidityCfg()"]/*'/>
        public static string? Mix_GetTimidityCfg()
        {
            var result = (nint)Mix_GetTimidityCfgPtr();
            return result == 0 ? null : NativeText.Read(result);
        }

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_GetChunk"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern Mix_ChunkPtr Mix_GetChunk(int channel);

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="Mix_CloseAudio"]/*'/>
        [DllImport("SDL2_mixer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Mix_CloseAudio();

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="SDL_MIXER_MAJOR_VERSION"]/*'/>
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

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="SDL_MIXER_COMPILEDVERSION"]/*'/>
        [NativeTypeName("#define SDL_MIXER_COMPILEDVERSION SDL_VERSIONNUM(SDL_MIXER_MAJOR_VERSION, SDL_MIXER_MINOR_VERSION, SDL_MIXER_PATCHLEVEL)")]
        public const int SDL_MIXER_COMPILEDVERSION = ((2) * 1000 + (8) * 100 + (2));

        /// <include file='../Documentation/SDL_mixer.xml' path='doc/member[@name="MIX_CHANNELS"]/*'/>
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
