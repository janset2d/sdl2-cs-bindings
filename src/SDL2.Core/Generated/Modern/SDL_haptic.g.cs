using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_HapticDirection
    {
        [NativeTypeName("Uint8")]
        public byte type;

        [NativeTypeName("Sint32[3]")]
        public _dir_e__FixedBuffer dir;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _dir_e__FixedBuffer
        {
            public int e0;
            public int e1;
            public int e2;

            public unsafe int this[int index]
            {
                readonly get
                {
                    fixed (int* first = &e0)
                    {
                        return first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (int* first = &e0)
                    {
                        first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_HapticConstant
    {
        [NativeTypeName("Uint16")]
        public ushort type;

        public SDL_HapticDirection direction;

        [NativeTypeName("Uint32")]
        public uint length;

        [NativeTypeName("Uint16")]
        public ushort delay;

        [NativeTypeName("Uint16")]
        public ushort button;

        [NativeTypeName("Uint16")]
        public ushort interval;

        [NativeTypeName("Sint16")]
        public short level;

        [NativeTypeName("Uint16")]
        public ushort attack_length;

        [NativeTypeName("Uint16")]
        public ushort attack_level;

        [NativeTypeName("Uint16")]
        public ushort fade_length;

        [NativeTypeName("Uint16")]
        public ushort fade_level;
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_HapticPeriodic
    {
        [NativeTypeName("Uint16")]
        public ushort type;

        public SDL_HapticDirection direction;

        [NativeTypeName("Uint32")]
        public uint length;

        [NativeTypeName("Uint16")]
        public ushort delay;

        [NativeTypeName("Uint16")]
        public ushort button;

        [NativeTypeName("Uint16")]
        public ushort interval;

        [NativeTypeName("Uint16")]
        public ushort period;

        [NativeTypeName("Sint16")]
        public short magnitude;

        [NativeTypeName("Sint16")]
        public short offset;

        [NativeTypeName("Uint16")]
        public ushort phase;

        [NativeTypeName("Uint16")]
        public ushort attack_length;

        [NativeTypeName("Uint16")]
        public ushort attack_level;

        [NativeTypeName("Uint16")]
        public ushort fade_length;

        [NativeTypeName("Uint16")]
        public ushort fade_level;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_HapticCondition
    {
        [NativeTypeName("Uint16")]
        public ushort type;

        public SDL_HapticDirection direction;

        [NativeTypeName("Uint32")]
        public uint length;

        [NativeTypeName("Uint16")]
        public ushort delay;

        [NativeTypeName("Uint16")]
        public ushort button;

        [NativeTypeName("Uint16")]
        public ushort interval;

        [NativeTypeName("Uint16[3]")]
        public _right_sat_e__FixedBuffer right_sat;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _right_sat_e__FixedBuffer
        {
            public ushort e0;
            public ushort e1;
            public ushort e2;

            public unsafe ushort this[int index]
            {
                readonly get
                {
                    fixed (ushort* first = &e0)
                    {
                        return first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (ushort* first = &e0)
                    {
                        first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }

        [NativeTypeName("Uint16[3]")]
        public _left_sat_e__FixedBuffer left_sat;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _left_sat_e__FixedBuffer
        {
            public ushort e0;
            public ushort e1;
            public ushort e2;

            public unsafe ushort this[int index]
            {
                readonly get
                {
                    fixed (ushort* first = &e0)
                    {
                        return first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (ushort* first = &e0)
                    {
                        first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }

        [NativeTypeName("Sint16[3]")]
        public _right_coeff_e__FixedBuffer right_coeff;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _right_coeff_e__FixedBuffer
        {
            public short e0;
            public short e1;
            public short e2;

            public unsafe short this[int index]
            {
                readonly get
                {
                    fixed (short* first = &e0)
                    {
                        return first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (short* first = &e0)
                    {
                        first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }

        [NativeTypeName("Sint16[3]")]
        public _left_coeff_e__FixedBuffer left_coeff;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _left_coeff_e__FixedBuffer
        {
            public short e0;
            public short e1;
            public short e2;

            public unsafe short this[int index]
            {
                readonly get
                {
                    fixed (short* first = &e0)
                    {
                        return first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (short* first = &e0)
                    {
                        first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }

        [NativeTypeName("Uint16[3]")]
        public _deadband_e__FixedBuffer deadband;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _deadband_e__FixedBuffer
        {
            public ushort e0;
            public ushort e1;
            public ushort e2;

            public unsafe ushort this[int index]
            {
                readonly get
                {
                    fixed (ushort* first = &e0)
                    {
                        return first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (ushort* first = &e0)
                    {
                        first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }

        [NativeTypeName("Sint16[3]")]
        public _center_e__FixedBuffer center;

        [StructLayout(LayoutKind.Sequential)]
        public partial struct _center_e__FixedBuffer
        {
            public short e0;
            public short e1;
            public short e2;

            public unsafe short this[int index]
            {
                readonly get
                {
                    fixed (short* first = &e0)
                    {
                        return first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))];
                    }
                }

                set
                {
                    fixed (short* first = &e0)
                    {
                        first[(uint)index < 3 ? index : throw new System.ArgumentOutOfRangeException(nameof(index))] = value;
                    }
                }
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_HapticRamp
    {
        [NativeTypeName("Uint16")]
        public ushort type;

        public SDL_HapticDirection direction;

        [NativeTypeName("Uint32")]
        public uint length;

        [NativeTypeName("Uint16")]
        public ushort delay;

        [NativeTypeName("Uint16")]
        public ushort button;

        [NativeTypeName("Uint16")]
        public ushort interval;

        [NativeTypeName("Sint16")]
        public short start;

        [NativeTypeName("Sint16")]
        public short end;

        [NativeTypeName("Uint16")]
        public ushort attack_length;

        [NativeTypeName("Uint16")]
        public ushort attack_level;

        [NativeTypeName("Uint16")]
        public ushort fade_length;

        [NativeTypeName("Uint16")]
        public ushort fade_level;
    }

    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_HapticLeftRight
    {
        [NativeTypeName("Uint16")]
        public ushort type;

        [NativeTypeName("Uint32")]
        public uint length;

        [NativeTypeName("Uint16")]
        public ushort large_magnitude;

        [NativeTypeName("Uint16")]
        public ushort small_magnitude;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_HapticCustom
    {
        [NativeTypeName("Uint16")]
        public ushort type;

        public SDL_HapticDirection direction;

        [NativeTypeName("Uint32")]
        public uint length;

        [NativeTypeName("Uint16")]
        public ushort delay;

        [NativeTypeName("Uint16")]
        public ushort button;

        [NativeTypeName("Uint16")]
        public ushort interval;

        [NativeTypeName("Uint8")]
        public byte channels;

        [NativeTypeName("Uint16")]
        public ushort period;

        [NativeTypeName("Uint16")]
        public ushort samples;

        [NativeTypeName("Uint16 *")]
        public ushort* data;

        [NativeTypeName("Uint16")]
        public ushort attack_length;

        [NativeTypeName("Uint16")]
        public ushort attack_level;

        [NativeTypeName("Uint16")]
        public ushort fade_length;

        [NativeTypeName("Uint16")]
        public ushort fade_level;
    }

    [StructLayout(LayoutKind.Explicit)]
    public partial struct SDL_HapticEffect
    {
        [FieldOffset(0)]
        [NativeTypeName("Uint16")]
        public ushort type;

        [FieldOffset(0)]
        public SDL_HapticConstant constant;

        [FieldOffset(0)]
        public SDL_HapticPeriodic periodic;

        [FieldOffset(0)]
        public SDL_HapticCondition condition;

        [FieldOffset(0)]
        public SDL_HapticRamp ramp;

        [FieldOffset(0)]
        public SDL_HapticLeftRight leftright;

        [FieldOffset(0)]
        public SDL_HapticCustom custom;
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_NumHaptics();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_HapticName(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Haptic SDL_HapticOpen(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticOpened(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticIndex(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_MouseIsHaptic();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Haptic SDL_HapticOpenFromMouse();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_JoystickIsHaptic(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Haptic SDL_HapticOpenFromJoystick(SDL_Joystick joystick);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_HapticClose(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticNumEffects(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticNumEffectsPlaying(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("unsigned int")]
        public static partial uint SDL_HapticQuery(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticNumAxes(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticEffectSupported(SDL_Haptic haptic, SDL_HapticEffect* effect);

        public static int SDL_HapticEffectSupported(SDL_Haptic haptic, ref SDL_HapticEffect effect)
        {
            fixed (SDL_HapticEffect* effectPointer = &effect)
            {
                return SDL_HapticEffectSupported(haptic, effectPointer);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticNewEffect(SDL_Haptic haptic, SDL_HapticEffect* effect);

        public static int SDL_HapticNewEffect(SDL_Haptic haptic, ref SDL_HapticEffect effect)
        {
            fixed (SDL_HapticEffect* effectPointer = &effect)
            {
                return SDL_HapticNewEffect(haptic, effectPointer);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticUpdateEffect(SDL_Haptic haptic, int effect, SDL_HapticEffect* data);

        public static int SDL_HapticUpdateEffect(SDL_Haptic haptic, int effect, ref SDL_HapticEffect data)
        {
            fixed (SDL_HapticEffect* dataPointer = &data)
            {
                return SDL_HapticUpdateEffect(haptic, effect, dataPointer);
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticRunEffect(SDL_Haptic haptic, int effect, [NativeTypeName("Uint32")] uint iterations);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticStopEffect(SDL_Haptic haptic, int effect);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_HapticDestroyEffect(SDL_Haptic haptic, int effect);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticGetEffectStatus(SDL_Haptic haptic, int effect);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticSetGain(SDL_Haptic haptic, int gain);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticSetAutocenter(SDL_Haptic haptic, int autocenter);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticPause(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticUnpause(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticStopAll(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticRumbleSupported(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticRumbleInit(SDL_Haptic haptic);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticRumblePlay(SDL_Haptic haptic, float strength, [NativeTypeName("Uint32")] uint length);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_HapticRumbleStop(SDL_Haptic haptic);

        [NativeTypeName("#define SDL_HAPTIC_CONSTANT (1u<<0)")]
        public const int SDL_HAPTIC_CONSTANT = 1;

        [NativeTypeName("#define SDL_HAPTIC_SINE (1u<<1)")]
        public const int SDL_HAPTIC_SINE = 2;

        [NativeTypeName("#define SDL_HAPTIC_LEFTRIGHT (1u<<2)")]
        public const int SDL_HAPTIC_LEFTRIGHT = 4;

        [NativeTypeName("#define SDL_HAPTIC_TRIANGLE (1u<<3)")]
        public const int SDL_HAPTIC_TRIANGLE = 8;

        [NativeTypeName("#define SDL_HAPTIC_SAWTOOTHUP (1u<<4)")]
        public const int SDL_HAPTIC_SAWTOOTHUP = 16;

        [NativeTypeName("#define SDL_HAPTIC_SAWTOOTHDOWN (1u<<5)")]
        public const int SDL_HAPTIC_SAWTOOTHDOWN = 32;

        [NativeTypeName("#define SDL_HAPTIC_RAMP (1u<<6)")]
        public const int SDL_HAPTIC_RAMP = 64;

        [NativeTypeName("#define SDL_HAPTIC_SPRING (1u<<7)")]
        public const int SDL_HAPTIC_SPRING = 128;

        [NativeTypeName("#define SDL_HAPTIC_DAMPER (1u<<8)")]
        public const int SDL_HAPTIC_DAMPER = 256;

        [NativeTypeName("#define SDL_HAPTIC_INERTIA (1u<<9)")]
        public const int SDL_HAPTIC_INERTIA = 512;

        [NativeTypeName("#define SDL_HAPTIC_FRICTION (1u<<10)")]
        public const int SDL_HAPTIC_FRICTION = 1024;

        [NativeTypeName("#define SDL_HAPTIC_CUSTOM (1u<<11)")]
        public const int SDL_HAPTIC_CUSTOM = 2048;

        [NativeTypeName("#define SDL_HAPTIC_GAIN (1u<<12)")]
        public const int SDL_HAPTIC_GAIN = 4096;

        [NativeTypeName("#define SDL_HAPTIC_AUTOCENTER (1u<<13)")]
        public const int SDL_HAPTIC_AUTOCENTER = 8192;

        [NativeTypeName("#define SDL_HAPTIC_STATUS (1u<<14)")]
        public const int SDL_HAPTIC_STATUS = 16384;

        [NativeTypeName("#define SDL_HAPTIC_PAUSE (1u<<15)")]
        public const int SDL_HAPTIC_PAUSE = 32768;

        [NativeTypeName("#define SDL_HAPTIC_POLAR 0")]
        public const int SDL_HAPTIC_POLAR = 0;

        [NativeTypeName("#define SDL_HAPTIC_CARTESIAN 1")]
        public const int SDL_HAPTIC_CARTESIAN = 1;

        [NativeTypeName("#define SDL_HAPTIC_SPHERICAL 2")]
        public const int SDL_HAPTIC_SPHERICAL = 2;

        [NativeTypeName("#define SDL_HAPTIC_STEERING_AXIS 3")]
        public const int SDL_HAPTIC_STEERING_AXIS = 3;

        [NativeTypeName("#define SDL_HAPTIC_INFINITY 4294967295U")]
        public const uint SDL_HAPTIC_INFINITY = 4294967295U;
    }
    #nullable restore
}
