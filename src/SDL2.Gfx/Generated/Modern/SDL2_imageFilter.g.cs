using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.Gfx
{
    #nullable enable
    public static unsafe partial class SDL2_gfx
    {
        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterMMXdetect();

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_imageFilterMMXoff();

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_imageFilterMMXon();

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterAdd([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterAdd(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterAdd(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterMean([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterMean(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterMean(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterSub([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterSub(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterSub(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterAbsDiff([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterAbsDiff(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterAbsDiff(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterMult([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterMult(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterMult(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterMultNor([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterMultNor(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterMultNor(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterMultDivby2([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterMultDivby2(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterMultDivby2(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterMultDivby4([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterMultDivby4(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterMultDivby4(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterBitAnd([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterBitAnd(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterBitAnd(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterBitOr([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterBitOr(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterBitOr(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterDiv([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Src2, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterDiv(Span<byte> Src1, Span<byte> Src2, Span<byte> Dest)
        {
            if (Src2.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Src2));
            }

            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte Src2Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* Src2Pointer = Src2)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterDiv(Src1Pointer != null ? Src1Pointer : &Src1Empty, Src2Pointer != null ? Src2Pointer : &Src2Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterBitNegation([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length);

        public static int SDL_imageFilterBitNegation(Span<byte> Src1, Span<byte> Dest)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterBitNegation(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterAddByte([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte C);

        public static int SDL_imageFilterAddByte(Span<byte> Src1, Span<byte> Dest, byte C)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterAddByte(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, C);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterAddUint([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned int")] uint C);

        public static int SDL_imageFilterAddUint(Span<byte> Src1, Span<byte> Dest, uint C)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterAddUint(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, C);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterAddByteToHalf([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte C);

        public static int SDL_imageFilterAddByteToHalf(Span<byte> Src1, Span<byte> Dest, byte C)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterAddByteToHalf(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, C);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterSubByte([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte C);

        public static int SDL_imageFilterSubByte(Span<byte> Src1, Span<byte> Dest, byte C)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterSubByte(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, C);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterSubUint([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned int")] uint C);

        public static int SDL_imageFilterSubUint(Span<byte> Src1, Span<byte> Dest, uint C)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterSubUint(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, C);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterShiftRight([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte N);

        public static int SDL_imageFilterShiftRight(Span<byte> Src1, Span<byte> Dest, byte N)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterShiftRight(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, N);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterShiftRightUint([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte N);

        public static int SDL_imageFilterShiftRightUint(Span<byte> Src1, Span<byte> Dest, byte N)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterShiftRightUint(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, N);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterMultByByte([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte C);

        public static int SDL_imageFilterMultByByte(Span<byte> Src1, Span<byte> Dest, byte C)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterMultByByte(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, C);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterShiftRightAndMultByByte([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte N, [NativeTypeName("unsigned char")] byte C);

        public static int SDL_imageFilterShiftRightAndMultByByte(Span<byte> Src1, Span<byte> Dest, byte N, byte C)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterShiftRightAndMultByByte(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, N, C);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterShiftLeftByte([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte N);

        public static int SDL_imageFilterShiftLeftByte(Span<byte> Src1, Span<byte> Dest, byte N)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterShiftLeftByte(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, N);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterShiftLeftUint([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte N);

        public static int SDL_imageFilterShiftLeftUint(Span<byte> Src1, Span<byte> Dest, byte N)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterShiftLeftUint(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, N);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterShiftLeft([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte N);

        public static int SDL_imageFilterShiftLeft(Span<byte> Src1, Span<byte> Dest, byte N)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterShiftLeft(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, N);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterBinarizeUsingThreshold([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte T);

        public static int SDL_imageFilterBinarizeUsingThreshold(Span<byte> Src1, Span<byte> Dest, byte T)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterBinarizeUsingThreshold(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, T);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterClipToRange([NativeTypeName("unsigned char *")] byte* Src1, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, [NativeTypeName("unsigned char")] byte Tmin, [NativeTypeName("unsigned char")] byte Tmax);

        public static int SDL_imageFilterClipToRange(Span<byte> Src1, Span<byte> Dest, byte Tmin, byte Tmax)
        {
            if (Dest.Length != Src1.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src1'.", nameof(Dest));
            }

            byte Src1Empty = default;
            byte DestEmpty = default;
            fixed (byte* Src1Pointer = Src1)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterClipToRange(Src1Pointer != null ? Src1Pointer : &Src1Empty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src1.Length, Tmin, Tmax);
            }
        }

        [LibraryImport("SDL2_gfx")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_imageFilterNormalizeLinear([NativeTypeName("unsigned char *")] byte* Src, [NativeTypeName("unsigned char *")] byte* Dest, [NativeTypeName("unsigned int")] uint length, int Cmin, int Cmax, int Nmin, int Nmax);

        public static int SDL_imageFilterNormalizeLinear(Span<byte> Src, Span<byte> Dest, int Cmin, int Cmax, int Nmin, int Nmax)
        {
            if (Dest.Length != Src.Length)
            {
                throw new ArgumentException("It needs as many elements as 'Src'.", nameof(Dest));
            }

            byte SrcEmpty = default;
            byte DestEmpty = default;
            fixed (byte* SrcPointer = Src)
            fixed (byte* DestPointer = Dest)
            {
                return SDL_imageFilterNormalizeLinear(SrcPointer != null ? SrcPointer : &SrcEmpty, DestPointer != null ? DestPointer : &DestEmpty, (uint)Src.Length, Cmin, Cmax, Nmin, Nmax);
            }
        }
    }
    #nullable restore
}
