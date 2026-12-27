using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_AudioCallback
    {
        private readonly void* _value;

        public SDL_AudioCallback(delegate* unmanaged[Cdecl]<nint, byte*, int, void> value) => _value = value;

        public delegate* unmanaged[Cdecl]<nint, byte*, int, void> Value => (delegate* unmanaged[Cdecl]<nint, byte*, int, void>)_value;

        public static implicit operator SDL_AudioCallback(delegate* unmanaged[Cdecl]<nint, byte*, int, void> value) => new SDL_AudioCallback(value);

        public static implicit operator delegate* unmanaged[Cdecl]<nint, byte*, int, void>(SDL_AudioCallback value) => value.Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe partial struct SDL_AudioFilter
    {
        private readonly void* _value;

        public SDL_AudioFilter(delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void> value) => _value = value;

        public delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void> Value => (delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void>)_value;

        public static implicit operator SDL_AudioFilter(delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void> value) => new SDL_AudioFilter(value);

        public static implicit operator delegate* unmanaged[Cdecl]<SDL_AudioCVTNative*, ushort, void>(SDL_AudioFilter value) => value.Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_AudioSpec
    {
        public int freq;

        [NativeTypeName("SDL_AudioFormat")]
        public ushort format;

        [NativeTypeName("Uint8")]
        public byte channels;

        [NativeTypeName("Uint8")]
        public byte silence;

        [NativeTypeName("Uint16")]
        public ushort samples;

        [NativeTypeName("Uint16")]
        public ushort padding;

        [NativeTypeName("Uint32")]
        public uint size;

        [NativeTypeName("SDL_AudioCallback")]
        public SDL_AudioCallback callback;

        [NativeTypeName("void*")]
        public nint userdata;
    }

    /// <summary>Pointer target only. Never allocate, dereference or index this marker.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct SDL_AudioCVTNative
    {
    }

    /// <summary>Aligned capacity for one conversion. Its size is not the native array stride.</summary>
    [StructLayout(LayoutKind.Sequential, Size = 136)]
    public struct SDL_AudioCVTStorage
    {
        private nint _alignment;
    }

    /// <summary>Borrowed access to one native record. Keep the record and its buffer alive and stationary.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe ref struct SDL_AudioCVT
    {
        private readonly byte* _address;
        private static readonly bool Windows = System.OperatingSystem.IsWindows();
        private static int LengthOffset => 16 + sizeof(nint);
        private static int RatioOffset => sizeof(nint) == 4 ? 32 : Windows ? 40 : 36;
        private static int FiltersOffset => RatioOffset + sizeof(double);

        public static int NativeSize => sizeof(nint) == 4 ? 84 : Windows ? 136 : 128;
        public static int NativeAlignment => Windows ? sizeof(nint) : 1;
        public const int FilterCount = 10;

        /// <summary>Borrow a native pointer, including a filter argument, only while it is valid.</summary>
        public SDL_AudioCVT(SDL_AudioCVTNative* address)
        {
            if (address == null)
            {
                throw new System.ArgumentNullException(nameof(address));
            }

            _address = (byte*)address;
        }

        /// <summary>Keep managed storage pinned for the entire borrow, including nested callbacks.</summary>
        public static SDL_AudioCVT FromStorage(SDL_AudioCVTStorage* storage) => new SDL_AudioCVT((SDL_AudioCVTNative*)storage);

        private byte* Address => _address != null ? _address : throw new System.InvalidOperationException("Uninitialized SDL_AudioCVT view.");
        public SDL_AudioCVTNative* Pointer => (SDL_AudioCVTNative*)Address;

        public int needed
        {
            get => Unsafe.ReadUnaligned<int>(Address);
            set => Unsafe.WriteUnaligned(Address, value);
        }

        [NativeTypeName("SDL_AudioFormat")]
        public ushort src_format
        {
            get => Unsafe.ReadUnaligned<ushort>(Address + 4);
            set => Unsafe.WriteUnaligned(Address + 4, value);
        }

        [NativeTypeName("SDL_AudioFormat")]
        public ushort dst_format
        {
            get => Unsafe.ReadUnaligned<ushort>(Address + 6);
            set => Unsafe.WriteUnaligned(Address + 6, value);
        }

        public double rate_incr
        {
            get => Unsafe.ReadUnaligned<double>(Address + 8);
            set => Unsafe.WriteUnaligned(Address + 8, value);
        }

        [NativeTypeName("Uint8 *")]
        public byte* buf
        {
            get => (byte*)Unsafe.ReadUnaligned<nint>(Address + 16);
            set => Unsafe.WriteUnaligned(Address + 16, (nint)value);
        }

        public int len
        {
            get => Unsafe.ReadUnaligned<int>(Address + LengthOffset);
            set => Unsafe.WriteUnaligned(Address + LengthOffset, value);
        }

        public int len_cvt
        {
            get => Unsafe.ReadUnaligned<int>(Address + LengthOffset + 4);
            set => Unsafe.WriteUnaligned(Address + LengthOffset + 4, value);
        }

        public int len_mult
        {
            get => Unsafe.ReadUnaligned<int>(Address + LengthOffset + 8);
            set => Unsafe.WriteUnaligned(Address + LengthOffset + 8, value);
        }

        public double len_ratio
        {
            get => Unsafe.ReadUnaligned<double>(Address + RatioOffset);
            set => Unsafe.WriteUnaligned(Address + RatioOffset, value);
        }

        public int filter_index
        {
            get => Unsafe.ReadUnaligned<int>(Address + FiltersOffset + FilterCount * sizeof(nint));
            set => Unsafe.WriteUnaligned(Address + FiltersOffset + FilterCount * sizeof(nint), value);
        }

        /// <summary>All ten slots, including non-callable rate payloads after the terminator.</summary>
        [NativeTypeName("SDL_AudioFilter[10]")]
        public SDL_AudioFilter this[int slot]
        {
            get => Unsafe.ReadUnaligned<SDL_AudioFilter>(Slot(slot));
            set => Unsafe.WriteUnaligned(Slot(slot), value);
        }

        private byte* Slot(int slot) => (uint)slot < FilterCount
            ? Address + FiltersOffset + slot * sizeof(nint)
            : throw new System.ArgumentOutOfRangeException(nameof(slot));
    }

    public enum SDL_AudioStatus : int
    {
        SDL_AUDIO_STOPPED = 0,
        SDL_AUDIO_PLAYING,
        SDL_AUDIO_PAUSED,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetNumAudioDrivers();

        [LibraryImport("SDL2", EntryPoint = "SDL_GetAudioDriver")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetAudioDriverPtr(int index);

        public static string? SDL_GetAudioDriver(int index)
        {
            var result = (nint)SDL_GetAudioDriverPtr(index);
            return result == 0 ? null : NativeText.Read(result);
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_AudioInit")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_AudioInitPtr([NativeTypeName("const char *")] byte* driver_name);

        public static int SDL_AudioInit(string? driver_name)
        {
            using var driver_nameText = new NativeText(driver_name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* driver_namePointer = driver_nameText)
            {
                return SDL_AudioInitPtr(driver_namePointer);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_AudioQuit();

        [LibraryImport("SDL2", EntryPoint = "SDL_GetCurrentAudioDriver")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetCurrentAudioDriverPtr();

        public static string? SDL_GetCurrentAudioDriver()
        {
            var result = (nint)SDL_GetCurrentAudioDriverPtr();
            return result == 0 ? null : NativeText.Read(result);
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_OpenAudio(SDL_AudioSpec* desired, SDL_AudioSpec* obtained);

        public static int SDL_OpenAudio(ref SDL_AudioSpec desired, out SDL_AudioSpec obtained)
        {
            SDL_AudioSpec obtainedValue = default;
            fixed (SDL_AudioSpec* desiredPointer = &desired)
            {
                var result = SDL_OpenAudio(desiredPointer, &obtainedValue);
                obtained = obtainedValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetNumAudioDevices(int iscapture);

        [LibraryImport("SDL2", EntryPoint = "SDL_GetAudioDeviceName")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_GetAudioDeviceNamePtr(int index, int iscapture);

        public static string? SDL_GetAudioDeviceName(int index, int iscapture)
        {
            var result = (nint)SDL_GetAudioDeviceNamePtr(index, iscapture);
            return result == 0 ? null : NativeText.Read(result);
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetAudioDeviceSpec(int index, int iscapture, SDL_AudioSpec* spec);

        public static int SDL_GetAudioDeviceSpec(int index, int iscapture, out SDL_AudioSpec spec)
        {
            SDL_AudioSpec specValue = default;
            var result = SDL_GetAudioDeviceSpec(index, iscapture, &specValue);
            spec = specValue;
            return result;
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_GetDefaultAudioInfo")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_GetDefaultAudioInfoPtr([NativeTypeName("char **")] byte** name, SDL_AudioSpec* spec, int iscapture);

        public static int SDL_GetDefaultAudioInfo(out string? name, out SDL_AudioSpec spec, int iscapture)
        {
            byte* nameValue = null;
            SDL_AudioSpec specValue = default;
            var result = SDL_GetDefaultAudioInfoPtr(&nameValue, &specValue, iscapture);
            name = nameValue == null ? null : NativeText.ReadAndFree((nint)nameValue);
            spec = specValue;
            return result;
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_OpenAudioDevice")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_AudioDeviceID")]
        public static partial uint SDL_OpenAudioDevicePtr([NativeTypeName("const char *")] byte* device, int iscapture, [NativeTypeName("const SDL_AudioSpec *")] SDL_AudioSpec* desired, SDL_AudioSpec* obtained, int allowed_changes);

        public static uint SDL_OpenAudioDevice(string? device, int iscapture, in SDL_AudioSpec desired, out SDL_AudioSpec obtained, int allowed_changes)
        {
            using var deviceText = new NativeText(device, stackalloc byte[NativeText.StackSize]);
            SDL_AudioSpec obtainedValue = default;
            fixed (byte* devicePointer = deviceText)
            fixed (SDL_AudioSpec* desiredPointer = &desired)
            {
                var result = SDL_OpenAudioDevicePtr(devicePointer, iscapture, desiredPointer, &obtainedValue, allowed_changes);
                obtained = obtainedValue;
                return result;
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_AudioStatus SDL_GetAudioStatus();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_AudioStatus SDL_GetAudioDeviceStatus([NativeTypeName("SDL_AudioDeviceID")] uint dev);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_PauseAudio(int pause_on);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_PauseAudioDevice([NativeTypeName("SDL_AudioDeviceID")] uint dev, int pause_on);

        [LibraryImport("SDL2", EntryPoint = "SDL_LoadWAV_RW")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_AudioSpec* SDL_LoadWAV_RWPtr(SDL_RWops src, int freesrc, SDL_AudioSpec* spec, [NativeTypeName("Uint8 **")] byte** audio_buf, [NativeTypeName("Uint32 *")] uint* audio_len);

        public static SDL_AudioSpec? SDL_LoadWAV_RW(SDL_RWops src, int freesrc, out SDL_AudioSpec spec, out byte[]? audio_buf)
        {
            SDL_AudioSpec specValue = default;
            byte* audio_bufValue = null;
            uint audio_len = default;
            var result = (nint)SDL_LoadWAV_RWPtr(src, freesrc, &specValue, &audio_bufValue, &audio_len);
            spec = specValue;
            audio_buf = null;
            if (result != 0)
            {
                try
                {
                    audio_buf = new ReadOnlySpan<byte>((void*)audio_bufValue, checked((int)audio_len)).ToArray();
                }
                finally
                {
                    SDL_FreeWAV(audio_bufValue);
                }
            }

            return result == 0 ? null : *(SDL_AudioSpec*)result;
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_FreeWAV([NativeTypeName("Uint8 *")] byte* audio_buf);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_BuildAudioCVT(SDL_AudioCVTNative* cvt, [NativeTypeName("SDL_AudioFormat")] ushort src_format, [NativeTypeName("Uint8")] byte src_channels, int src_rate, [NativeTypeName("SDL_AudioFormat")] ushort dst_format, [NativeTypeName("Uint8")] byte dst_channels, int dst_rate);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_ConvertAudio(SDL_AudioCVTNative* cvt);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_AudioStream SDL_NewAudioStream([NativeTypeName("const SDL_AudioFormat")] ushort src_format, [NativeTypeName("const Uint8")] byte src_channels, [NativeTypeName("const int")] int src_rate, [NativeTypeName("const SDL_AudioFormat")] ushort dst_format, [NativeTypeName("const Uint8")] byte dst_channels, [NativeTypeName("const int")] int dst_rate);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_AudioStreamPut(SDL_AudioStream stream, [NativeTypeName("const void *")] nint buf, int len);

        public static int SDL_AudioStreamPut(SDL_AudioStream stream, ReadOnlySpan<byte> buf)
        {
            byte bufEmpty = default;
            fixed (byte* bufPointer = buf)
            {
                return SDL_AudioStreamPut(stream, (nint)(bufPointer != null ? bufPointer : &bufEmpty), buf.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_AudioStreamGet(SDL_AudioStream stream, [NativeTypeName("void*")] nint buf, int len);

        public static int SDL_AudioStreamGet(SDL_AudioStream stream, Span<byte> buf)
        {
            byte bufEmpty = default;
            fixed (byte* bufPointer = buf)
            {
                return SDL_AudioStreamGet(stream, (nint)(bufPointer != null ? bufPointer : &bufEmpty), buf.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_AudioStreamAvailable(SDL_AudioStream stream);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_AudioStreamFlush(SDL_AudioStream stream);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_AudioStreamClear(SDL_AudioStream stream);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_FreeAudioStream(SDL_AudioStream stream);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_MixAudio([NativeTypeName("Uint8 *")] byte* dst, [NativeTypeName("const Uint8 *")] byte* src, [NativeTypeName("Uint32")] uint len, int volume);

        public static void SDL_MixAudio(Span<byte> dst, ReadOnlySpan<byte> src, int volume)
        {
            if (src.Length != dst.Length)
            {
                throw new ArgumentException("It needs as many elements as 'dst'.", nameof(src));
            }

            byte dstEmpty = default;
            byte srcEmpty = default;
            fixed (byte* dstPointer = dst)
            fixed (byte* srcPointer = src)
            {
                SDL_MixAudio(dstPointer != null ? dstPointer : &dstEmpty, srcPointer != null ? srcPointer : &srcEmpty, (uint)dst.Length, volume);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_MixAudioFormat([NativeTypeName("Uint8 *")] byte* dst, [NativeTypeName("const Uint8 *")] byte* src, [NativeTypeName("SDL_AudioFormat")] ushort format, [NativeTypeName("Uint32")] uint len, int volume);

        public static void SDL_MixAudioFormat(Span<byte> dst, ReadOnlySpan<byte> src, ushort format, int volume)
        {
            if (src.Length != dst.Length)
            {
                throw new ArgumentException("It needs as many elements as 'dst'.", nameof(src));
            }

            byte dstEmpty = default;
            byte srcEmpty = default;
            fixed (byte* dstPointer = dst)
            fixed (byte* srcPointer = src)
            {
                SDL_MixAudioFormat(dstPointer != null ? dstPointer : &dstEmpty, srcPointer != null ? srcPointer : &srcEmpty, format, (uint)dst.Length, volume);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_QueueAudio([NativeTypeName("SDL_AudioDeviceID")] uint dev, [NativeTypeName("const void *")] nint data, [NativeTypeName("Uint32")] uint len);

        public static int SDL_QueueAudio(uint dev, ReadOnlySpan<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_QueueAudio(dev, (nint)(dataPointer != null ? dataPointer : &dataEmpty), (uint)data.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_DequeueAudio([NativeTypeName("SDL_AudioDeviceID")] uint dev, [NativeTypeName("void*")] nint data, [NativeTypeName("Uint32")] uint len);

        public static uint SDL_DequeueAudio(uint dev, Span<byte> data)
        {
            byte dataEmpty = default;
            fixed (byte* dataPointer = data)
            {
                return SDL_DequeueAudio(dev, (nint)(dataPointer != null ? dataPointer : &dataEmpty), (uint)data.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_GetQueuedAudioSize([NativeTypeName("SDL_AudioDeviceID")] uint dev);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_ClearQueuedAudio([NativeTypeName("SDL_AudioDeviceID")] uint dev);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LockAudio();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LockAudioDevice([NativeTypeName("SDL_AudioDeviceID")] uint dev);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnlockAudio();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnlockAudioDevice([NativeTypeName("SDL_AudioDeviceID")] uint dev);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_CloseAudio();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_CloseAudioDevice([NativeTypeName("SDL_AudioDeviceID")] uint dev);

        [NativeTypeName("#define SDL_AUDIO_MASK_BITSIZE (0xFF)")]
        public const int SDL_AUDIO_MASK_BITSIZE = (0xFF);

        [NativeTypeName("#define SDL_AUDIO_MASK_DATATYPE (1<<8)")]
        public const int SDL_AUDIO_MASK_DATATYPE = (1 << 8);

        [NativeTypeName("#define SDL_AUDIO_MASK_ENDIAN (1<<12)")]
        public const int SDL_AUDIO_MASK_ENDIAN = (1 << 12);

        [NativeTypeName("#define SDL_AUDIO_MASK_SIGNED (1<<15)")]
        public const int SDL_AUDIO_MASK_SIGNED = (1 << 15);

        [NativeTypeName("#define AUDIO_U8 0x0008")]
        public const int AUDIO_U8 = 0x0008;

        [NativeTypeName("#define AUDIO_S8 0x8008")]
        public const int AUDIO_S8 = 0x8008;

        [NativeTypeName("#define AUDIO_U16LSB 0x0010")]
        public const int AUDIO_U16LSB = 0x0010;

        [NativeTypeName("#define AUDIO_S16LSB 0x8010")]
        public const int AUDIO_S16LSB = 0x8010;

        [NativeTypeName("#define AUDIO_U16MSB 0x1010")]
        public const int AUDIO_U16MSB = 0x1010;

        [NativeTypeName("#define AUDIO_S16MSB 0x9010")]
        public const int AUDIO_S16MSB = 0x9010;

        [NativeTypeName("#define AUDIO_U16 AUDIO_U16LSB")]
        public const int AUDIO_U16 = 0x0010;

        [NativeTypeName("#define AUDIO_S16 AUDIO_S16LSB")]
        public const int AUDIO_S16 = 0x8010;

        [NativeTypeName("#define AUDIO_S32LSB 0x8020")]
        public const int AUDIO_S32LSB = 0x8020;

        [NativeTypeName("#define AUDIO_S32MSB 0x9020")]
        public const int AUDIO_S32MSB = 0x9020;

        [NativeTypeName("#define AUDIO_S32 AUDIO_S32LSB")]
        public const int AUDIO_S32 = 0x8020;

        [NativeTypeName("#define AUDIO_F32LSB 0x8120")]
        public const int AUDIO_F32LSB = 0x8120;

        [NativeTypeName("#define AUDIO_F32MSB 0x9120")]
        public const int AUDIO_F32MSB = 0x9120;

        [NativeTypeName("#define AUDIO_F32 AUDIO_F32LSB")]
        public const int AUDIO_F32 = 0x8120;

        [NativeTypeName("#define SDL_AUDIO_ALLOW_FREQUENCY_CHANGE 0x00000001")]
        public const int SDL_AUDIO_ALLOW_FREQUENCY_CHANGE = 0x00000001;

        [NativeTypeName("#define SDL_AUDIO_ALLOW_FORMAT_CHANGE 0x00000002")]
        public const int SDL_AUDIO_ALLOW_FORMAT_CHANGE = 0x00000002;

        [NativeTypeName("#define SDL_AUDIO_ALLOW_CHANNELS_CHANGE 0x00000004")]
        public const int SDL_AUDIO_ALLOW_CHANNELS_CHANGE = 0x00000004;

        [NativeTypeName("#define SDL_AUDIO_ALLOW_SAMPLES_CHANGE 0x00000008")]
        public const int SDL_AUDIO_ALLOW_SAMPLES_CHANGE = 0x00000008;

        [NativeTypeName("#define SDL_AUDIO_ALLOW_ANY_CHANGE (SDL_AUDIO_ALLOW_FREQUENCY_CHANGE|SDL_AUDIO_ALLOW_FORMAT_CHANGE|SDL_AUDIO_ALLOW_CHANNELS_CHANGE|SDL_AUDIO_ALLOW_SAMPLES_CHANGE)")]
        public const int SDL_AUDIO_ALLOW_ANY_CHANGE = (0x00000001 | 0x00000002 | 0x00000004 | 0x00000008);

        [NativeTypeName("#define SDL_AUDIOCVT_MAX_FILTERS 9")]
        public const int SDL_AUDIOCVT_MAX_FILTERS = 9;

        [NativeTypeName("#define SDL_MIX_MAXVOLUME 128")]
        public const int SDL_MIX_MAXVOLUME = 128;
    }
    #nullable restore
}
