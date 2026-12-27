using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    #nullable enable
    public static unsafe partial class SDL
    {
        [LibraryImport("SDL2", EntryPoint = "SDL_RWFromFile")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_RWops SDL_RWFromFilePtr([NativeTypeName("const char *")] byte* file, [NativeTypeName("const char *")] byte* mode);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_RWops SDL_RWFromFile(string file, string mode)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            using var modeText = new NativeText(mode ?? throw new ArgumentNullException(nameof(mode)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            fixed (byte* modePointer = modeText)
            {
                return SDL_RWFromFilePtr(filePointer, modePointer);
            }
        }

        public static SDL_RWops SDL_RWFromFile(ReadOnlySpan<byte> file, ReadOnlySpan<byte> mode)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            using var modeText = new NativeText(mode, stackalloc byte[NativeText.StackSize]);
            fixed (byte* filePointer = fileText)
            fixed (byte* modePointer = modeText)
            {
                return SDL_RWFromFilePtr(filePointer, modePointer);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_RWops SDL_RWFromMem([NativeTypeName("void*")] nint mem, int size);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_RWops SDL_RWFromConstMem([NativeTypeName("const void *")] nint mem, int size);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_RWops SDL_AllocRW();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_FreeRW(SDL_RWops area);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint64")]
        public static partial long SDL_RWsize(SDL_RWops context);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint64")]
        public static partial long SDL_RWseek(SDL_RWops context, [NativeTypeName("Sint64")] long offset, int whence);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint64")]
        public static partial long SDL_RWtell(SDL_RWops context);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_RWread(SDL_RWops context, [NativeTypeName("void*")] nint ptr, [NativeTypeName("size_t")] nuint size, [NativeTypeName("size_t")] nuint maxnum);

        public static nuint SDL_RWread(SDL_RWops context, Span<byte> ptr)
        {
            byte ptrEmpty = default;
            fixed (byte* ptrPointer = ptr)
            {
                return SDL_RWread(context, (nint)(ptrPointer != null ? ptrPointer : &ptrEmpty), 1, (nuint)ptr.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_RWwrite(SDL_RWops context, [NativeTypeName("const void *")] nint ptr, [NativeTypeName("size_t")] nuint size, [NativeTypeName("size_t")] nuint num);

        public static nuint SDL_RWwrite(SDL_RWops context, ReadOnlySpan<byte> ptr)
        {
            byte ptrEmpty = default;
            fixed (byte* ptrPointer = ptr)
            {
                return SDL_RWwrite(context, (nint)(ptrPointer != null ? ptrPointer : &ptrEmpty), 1, (nuint)ptr.Length);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RWclose(SDL_RWops context);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_LoadFile_RW(SDL_RWops src, [NativeTypeName("size_t *")] nuint* datasize, int freesrc);

        public static nint SDL_LoadFile_RW(SDL_RWops src, out nuint datasize, int freesrc)
        {
            nuint datasizeValue = default;
            var result = SDL_LoadFile_RW(src, &datasizeValue, freesrc);
            datasize = datasizeValue;
            return result;
        }

        public static byte[]? SDL_LoadFile_RW(SDL_RWops src, int freesrc)
        {
            nuint datasize = default;
            var result = SDL_LoadFile_RW(src, &datasize, freesrc);
            if (result == 0)
            {
                return null;
            }

            try
            {
                return new ReadOnlySpan<byte>((void*)result, checked((int)datasize)).ToArray();
            }
            finally
            {
                SDL.SDL_free((nint)result);
            }
        }

        [LibraryImport("SDL2", EntryPoint = "SDL_LoadFile")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_LoadFilePtr([NativeTypeName("const char *")] byte* file, [NativeTypeName("size_t *")] nuint* datasize);

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static nint SDL_LoadFile(string file, out nuint datasize)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            nuint datasizeValue = default;
            fixed (byte* filePointer = fileText)
            {
                var result = SDL_LoadFilePtr(filePointer, &datasizeValue);
                datasize = datasizeValue;
                return result;
            }
        }

        public static nint SDL_LoadFile(ReadOnlySpan<byte> file, out nuint datasize)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            nuint datasizeValue = default;
            fixed (byte* filePointer = fileText)
            {
                var result = SDL_LoadFilePtr(filePointer, &datasizeValue);
                datasize = datasizeValue;
                return result;
            }
        }

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static byte[]? SDL_LoadFile(string file)
        {
            using var fileText = new NativeText(file ?? throw new ArgumentNullException(nameof(file)), stackalloc byte[NativeText.StackSize]);
            nuint datasize = default;
            fixed (byte* filePointer = fileText)
            {
                var result = SDL_LoadFilePtr(filePointer, &datasize);
                if (result == 0)
                {
                    return null;
                }

                try
                {
                    return new ReadOnlySpan<byte>((void*)result, checked((int)datasize)).ToArray();
                }
                finally
                {
                    SDL.SDL_free((nint)result);
                }
            }
        }

        public static byte[]? SDL_LoadFile(ReadOnlySpan<byte> file)
        {
            using var fileText = new NativeText(file, stackalloc byte[NativeText.StackSize]);
            nuint datasize = default;
            fixed (byte* filePointer = fileText)
            {
                var result = SDL_LoadFilePtr(filePointer, &datasize);
                if (result == 0)
                {
                    return null;
                }

                try
                {
                    return new ReadOnlySpan<byte>((void*)result, checked((int)datasize)).ToArray();
                }
                finally
                {
                    SDL.SDL_free((nint)result);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint8")]
        public static partial byte SDL_ReadU8(SDL_RWops src);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_ReadLE16(SDL_RWops src);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_ReadBE16(SDL_RWops src);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_ReadLE32(SDL_RWops src);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_ReadBE32(SDL_RWops src);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static partial ulong SDL_ReadLE64(SDL_RWops src);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static partial ulong SDL_ReadBE64(SDL_RWops src);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteU8(SDL_RWops dst, [NativeTypeName("Uint8")] byte value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteLE16(SDL_RWops dst, [NativeTypeName("Uint16")] ushort value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteBE16(SDL_RWops dst, [NativeTypeName("Uint16")] ushort value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteLE32(SDL_RWops dst, [NativeTypeName("Uint32")] uint value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteBE32(SDL_RWops dst, [NativeTypeName("Uint32")] uint value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteLE64(SDL_RWops dst, [NativeTypeName("Uint64")] ulong value);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteBE64(SDL_RWops dst, [NativeTypeName("Uint64")] ulong value);

        [NativeTypeName("#define SDL_RWOPS_UNKNOWN 0U")]
        public const uint SDL_RWOPS_UNKNOWN = 0U;

        [NativeTypeName("#define SDL_RWOPS_WINFILE 1U")]
        public const uint SDL_RWOPS_WINFILE = 1U;

        [NativeTypeName("#define SDL_RWOPS_STDFILE 2U")]
        public const uint SDL_RWOPS_STDFILE = 2U;

        [NativeTypeName("#define SDL_RWOPS_JNIFILE 3U")]
        public const uint SDL_RWOPS_JNIFILE = 3U;

        [NativeTypeName("#define SDL_RWOPS_MEMORY 4U")]
        public const uint SDL_RWOPS_MEMORY = 4U;

        [NativeTypeName("#define SDL_RWOPS_MEMORY_RO 5U")]
        public const uint SDL_RWOPS_MEMORY_RO = 5U;

        [NativeTypeName("#define RW_SEEK_SET 0")]
        public const int RW_SEEK_SET = 0;

        [NativeTypeName("#define RW_SEEK_CUR 1")]
        public const int RW_SEEK_CUR = 1;

        [NativeTypeName("#define RW_SEEK_END 2")]
        public const int RW_SEEK_END = 2;
    }
    #nullable restore
}
