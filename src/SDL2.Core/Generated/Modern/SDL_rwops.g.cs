using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWFromFile"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_RWFromFile")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_RWops SDL_RWFromFilePtr([NativeTypeName("const char *")] byte* file, [NativeTypeName("const char *")] byte* mode);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWFromFile(string, string)"]/*'/>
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

        /// <inheritdoc cref="SDL_RWFromFile(string, string)"/>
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

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWFromMem"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_RWops SDL_RWFromMem([NativeTypeName("void*")] nint mem, int size);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWFromConstMem"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_RWops SDL_RWFromConstMem([NativeTypeName("const void *")] nint mem, int size);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_AllocRW"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_RWops SDL_AllocRW();

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_FreeRW"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_FreeRW(SDL_RWops area);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWsize"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint64")]
        public static partial long SDL_RWsize(SDL_RWops context);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWseek"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint64")]
        public static partial long SDL_RWseek(SDL_RWops context, [NativeTypeName("Sint64")] long offset, int whence);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWtell"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Sint64")]
        public static partial long SDL_RWtell(SDL_RWops context);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWread"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_RWread(SDL_RWops context, [NativeTypeName("void*")] nint ptr, [NativeTypeName("size_t")] nuint size, [NativeTypeName("size_t")] nuint maxnum);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWread(SDL_RWops, Span{byte})"]/*'/>
        public static nuint SDL_RWread(SDL_RWops context, Span<byte> ptr)
        {
            byte ptrEmpty = default;
            fixed (byte* ptrPointer = ptr)
            {
                return SDL_RWread(context, (nint)(ptrPointer != null ? ptrPointer : &ptrEmpty), 1, (nuint)ptr.Length);
            }
        }

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWwrite"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_RWwrite(SDL_RWops context, [NativeTypeName("const void *")] nint ptr, [NativeTypeName("size_t")] nuint size, [NativeTypeName("size_t")] nuint num);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWwrite(SDL_RWops, ReadOnlySpan{byte})"]/*'/>
        public static nuint SDL_RWwrite(SDL_RWops context, ReadOnlySpan<byte> ptr)
        {
            byte ptrEmpty = default;
            fixed (byte* ptrPointer = ptr)
            {
                return SDL_RWwrite(context, (nint)(ptrPointer != null ? ptrPointer : &ptrEmpty), 1, (nuint)ptr.Length);
            }
        }

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWclose"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_RWclose(SDL_RWops context);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_LoadFile_RW"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_LoadFile_RW(SDL_RWops src, [NativeTypeName("size_t *")] nuint* datasize, int freesrc);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_LoadFile_RW(SDL_RWops, out nuint, int)"]/*'/>
        public static nint SDL_LoadFile_RW(SDL_RWops src, out nuint datasize, int freesrc)
        {
            nuint datasizeValue = default;
            var result = SDL_LoadFile_RW(src, &datasizeValue, freesrc);
            datasize = datasizeValue;
            return result;
        }

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_LoadFile_RW(SDL_RWops, int)"]/*'/>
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

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_LoadFile"]/*'/>
        [LibraryImport("SDL2", EntryPoint = "SDL_LoadFile")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("void*")]
        public static partial nint SDL_LoadFilePtr([NativeTypeName("const char *")] byte* file, [NativeTypeName("size_t *")] nuint* datasize);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_LoadFile(string, out nuint)"]/*'/>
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

        /// <inheritdoc cref="SDL_LoadFile(string, out nuint)"/>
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

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_LoadFile(string)"]/*'/>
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

        /// <inheritdoc cref="SDL_LoadFile(string)"/>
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

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_ReadU8"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint8")]
        public static partial byte SDL_ReadU8(SDL_RWops src);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_ReadLE16"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_ReadLE16(SDL_RWops src);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_ReadBE16"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint16")]
        public static partial ushort SDL_ReadBE16(SDL_RWops src);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_ReadLE32"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_ReadLE32(SDL_RWops src);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_ReadBE32"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint32")]
        public static partial uint SDL_ReadBE32(SDL_RWops src);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_ReadLE64"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static partial ulong SDL_ReadLE64(SDL_RWops src);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_ReadBE64"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("Uint64")]
        public static partial ulong SDL_ReadBE64(SDL_RWops src);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_WriteU8"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteU8(SDL_RWops dst, [NativeTypeName("Uint8")] byte value);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_WriteLE16"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteLE16(SDL_RWops dst, [NativeTypeName("Uint16")] ushort value);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_WriteBE16"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteBE16(SDL_RWops dst, [NativeTypeName("Uint16")] ushort value);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_WriteLE32"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteLE32(SDL_RWops dst, [NativeTypeName("Uint32")] uint value);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_WriteBE32"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteBE32(SDL_RWops dst, [NativeTypeName("Uint32")] uint value);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_WriteLE64"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteLE64(SDL_RWops dst, [NativeTypeName("Uint64")] ulong value);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_WriteBE64"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("size_t")]
        public static partial nuint SDL_WriteBE64(SDL_RWops dst, [NativeTypeName("Uint64")] ulong value);

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWOPS_UNKNOWN"]/*'/>
        [NativeTypeName("#define SDL_RWOPS_UNKNOWN 0U")]
        public const uint SDL_RWOPS_UNKNOWN = 0U;

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWOPS_WINFILE"]/*'/>
        [NativeTypeName("#define SDL_RWOPS_WINFILE 1U")]
        public const uint SDL_RWOPS_WINFILE = 1U;

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWOPS_STDFILE"]/*'/>
        [NativeTypeName("#define SDL_RWOPS_STDFILE 2U")]
        public const uint SDL_RWOPS_STDFILE = 2U;

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWOPS_JNIFILE"]/*'/>
        [NativeTypeName("#define SDL_RWOPS_JNIFILE 3U")]
        public const uint SDL_RWOPS_JNIFILE = 3U;

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWOPS_MEMORY"]/*'/>
        [NativeTypeName("#define SDL_RWOPS_MEMORY 4U")]
        public const uint SDL_RWOPS_MEMORY = 4U;

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="SDL_RWOPS_MEMORY_RO"]/*'/>
        [NativeTypeName("#define SDL_RWOPS_MEMORY_RO 5U")]
        public const uint SDL_RWOPS_MEMORY_RO = 5U;

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="RW_SEEK_SET"]/*'/>
        [NativeTypeName("#define RW_SEEK_SET 0")]
        public const int RW_SEEK_SET = 0;

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="RW_SEEK_CUR"]/*'/>
        [NativeTypeName("#define RW_SEEK_CUR 1")]
        public const int RW_SEEK_CUR = 1;

        /// <include file='../Documentation/SDL_rwops.xml' path='doc/member[@name="RW_SEEK_END"]/*'/>
        [NativeTypeName("#define RW_SEEK_END 2")]
        public const int RW_SEEK_END = 2;
    }
    #nullable restore
}
