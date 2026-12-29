using System.Runtime.InteropServices;

namespace Janset.SDL2
{

    #nullable enable
    /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticDirection"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_HapticDirection
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticDirection.type"]/*'/>
        [NativeTypeName("Uint8")]
        public SDL_HapticDirectionType type;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticDirection.dir"]/*'/>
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
    #nullable restore

    /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_HapticConstant
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.type"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort type;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.direction"]/*'/>
        public SDL_HapticDirection direction;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.length"]/*'/>
        [NativeTypeName("Uint32")]
        public uint length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.delay"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort delay;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.button"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort button;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.interval"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort interval;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.level"]/*'/>
        [NativeTypeName("Sint16")]
        public short level;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.attack_length"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort attack_length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.attack_level"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort attack_level;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.fade_length"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort fade_length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticConstant.fade_level"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort fade_level;
    }

    /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_HapticPeriodic
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.type"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort type;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.direction"]/*'/>
        public SDL_HapticDirection direction;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.length"]/*'/>
        [NativeTypeName("Uint32")]
        public uint length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.delay"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort delay;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.button"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort button;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.interval"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort interval;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.period"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort period;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.magnitude"]/*'/>
        [NativeTypeName("Sint16")]
        public short magnitude;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.offset"]/*'/>
        [NativeTypeName("Sint16")]
        public short offset;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.phase"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort phase;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.attack_length"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort attack_length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.attack_level"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort attack_level;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.fade_length"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort fade_length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPeriodic.fade_level"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort fade_level;
    }

    #nullable enable
    /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_HapticCondition
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.type"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort type;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.direction"]/*'/>
        public SDL_HapticDirection direction;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.length"]/*'/>
        [NativeTypeName("Uint32")]
        public uint length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.delay"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort delay;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.button"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort button;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.interval"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort interval;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.right_sat"]/*'/>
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

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.left_sat"]/*'/>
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

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.right_coeff"]/*'/>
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

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.left_coeff"]/*'/>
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

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.deadband"]/*'/>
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

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCondition.center"]/*'/>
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
    #nullable restore

    /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_HapticRamp
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.type"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort type;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.direction"]/*'/>
        public SDL_HapticDirection direction;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.length"]/*'/>
        [NativeTypeName("Uint32")]
        public uint length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.delay"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort delay;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.button"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort button;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.interval"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort interval;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.start"]/*'/>
        [NativeTypeName("Sint16")]
        public short start;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.end"]/*'/>
        [NativeTypeName("Sint16")]
        public short end;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.attack_length"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort attack_length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.attack_level"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort attack_level;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.fade_length"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort fade_length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRamp.fade_level"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort fade_level;
    }

    /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticLeftRight"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_HapticLeftRight
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticLeftRight.type"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort type;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticLeftRight.length"]/*'/>
        [NativeTypeName("Uint32")]
        public uint length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticLeftRight.large_magnitude"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort large_magnitude;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticLeftRight.small_magnitude"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort small_magnitude;
    }

    /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe partial struct SDL_HapticCustom
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.type"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort type;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.direction"]/*'/>
        public SDL_HapticDirection direction;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.length"]/*'/>
        [NativeTypeName("Uint32")]
        public uint length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.delay"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort delay;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.button"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort button;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.interval"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort interval;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.channels"]/*'/>
        [NativeTypeName("Uint8")]
        public byte channels;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.period"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort period;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.samples"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort samples;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.data"]/*'/>
        [NativeTypeName("Uint16 *")]
        public ushort* data;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.attack_length"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort attack_length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.attack_level"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort attack_level;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.fade_length"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort fade_length;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticCustom.fade_level"]/*'/>
        [NativeTypeName("Uint16")]
        public ushort fade_level;
    }

    /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffect"]/*'/>
    [StructLayout(LayoutKind.Explicit)]
    public partial struct SDL_HapticEffect
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffect.type"]/*'/>
        [FieldOffset(0)]
        [NativeTypeName("Uint16")]
        public ushort type;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffect.constant"]/*'/>
        [FieldOffset(0)]
        public SDL_HapticConstant constant;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffect.periodic"]/*'/>
        [FieldOffset(0)]
        public SDL_HapticPeriodic periodic;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffect.condition"]/*'/>
        [FieldOffset(0)]
        public SDL_HapticCondition condition;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffect.ramp"]/*'/>
        [FieldOffset(0)]
        public SDL_HapticRamp ramp;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffect.leftright"]/*'/>
        [FieldOffset(0)]
        public SDL_HapticLeftRight leftright;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffect.custom"]/*'/>
        [FieldOffset(0)]
        public SDL_HapticCustom custom;
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_NumHaptics"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_NumHaptics();

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_HapticName(int device_index);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticOpen"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Haptic SDL_HapticOpen(int device_index);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticOpened"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticOpened(int device_index);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticIndex"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticIndex(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_MouseIsHaptic"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_MouseIsHaptic();

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticOpenFromMouse"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Haptic SDL_HapticOpenFromMouse();

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_JoystickIsHaptic"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_JoystickIsHaptic(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticOpenFromJoystick"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Haptic SDL_HapticOpenFromJoystick(SDL_Joystick joystick);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticClose"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_HapticClose(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticNumEffects"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticNumEffects(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticNumEffectsPlaying"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticNumEffectsPlaying(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticQuery"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("unsigned int")]
        public static extern uint SDL_HapticQuery(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticNumAxes"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticNumAxes(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffectSupported"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticEffectSupported(SDL_Haptic haptic, SDL_HapticEffect* effect);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticEffectSupported(SDL_Haptic, ref SDL_HapticEffect)"]/*'/>
        public static int SDL_HapticEffectSupported(SDL_Haptic haptic, ref SDL_HapticEffect effect)
        {
            fixed (SDL_HapticEffect* effectPointer = &effect)
            {
                return SDL_HapticEffectSupported(haptic, effectPointer);
            }
        }

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticNewEffect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticNewEffect(SDL_Haptic haptic, SDL_HapticEffect* effect);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticNewEffect(SDL_Haptic, ref SDL_HapticEffect)"]/*'/>
        public static int SDL_HapticNewEffect(SDL_Haptic haptic, ref SDL_HapticEffect effect)
        {
            fixed (SDL_HapticEffect* effectPointer = &effect)
            {
                return SDL_HapticNewEffect(haptic, effectPointer);
            }
        }

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticUpdateEffect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticUpdateEffect(SDL_Haptic haptic, int effect, SDL_HapticEffect* data);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticUpdateEffect(SDL_Haptic, int, ref SDL_HapticEffect)"]/*'/>
        public static int SDL_HapticUpdateEffect(SDL_Haptic haptic, int effect, ref SDL_HapticEffect data)
        {
            fixed (SDL_HapticEffect* dataPointer = &data)
            {
                return SDL_HapticUpdateEffect(haptic, effect, dataPointer);
            }
        }

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRunEffect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticRunEffect(SDL_Haptic haptic, int effect, [NativeTypeName("Uint32")] uint iterations);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticStopEffect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticStopEffect(SDL_Haptic haptic, int effect);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticDestroyEffect"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_HapticDestroyEffect(SDL_Haptic haptic, int effect);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticGetEffectStatus"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticGetEffectStatus(SDL_Haptic haptic, int effect);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticSetGain"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticSetGain(SDL_Haptic haptic, int gain);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticSetAutocenter"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticSetAutocenter(SDL_Haptic haptic, int autocenter);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticPause"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticPause(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticUnpause"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticUnpause(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticStopAll"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticStopAll(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRumbleSupported"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticRumbleSupported(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRumbleInit"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticRumbleInit(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRumblePlay"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticRumblePlay(SDL_Haptic haptic, float strength, [NativeTypeName("Uint32")] uint length);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HapticRumbleStop"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_HapticRumbleStop(SDL_Haptic haptic);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_CONSTANT"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_CONSTANT (1u<<0)")]
        public const int SDL_HAPTIC_CONSTANT = 1;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_SINE"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_SINE (1u<<1)")]
        public const int SDL_HAPTIC_SINE = 2;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_LEFTRIGHT"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_LEFTRIGHT (1u<<2)")]
        public const int SDL_HAPTIC_LEFTRIGHT = 4;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_TRIANGLE"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_TRIANGLE (1u<<3)")]
        public const int SDL_HAPTIC_TRIANGLE = 8;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_SAWTOOTHUP"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_SAWTOOTHUP (1u<<4)")]
        public const int SDL_HAPTIC_SAWTOOTHUP = 16;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_SAWTOOTHDOWN"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_SAWTOOTHDOWN (1u<<5)")]
        public const int SDL_HAPTIC_SAWTOOTHDOWN = 32;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_RAMP"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_RAMP (1u<<6)")]
        public const int SDL_HAPTIC_RAMP = 64;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_SPRING"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_SPRING (1u<<7)")]
        public const int SDL_HAPTIC_SPRING = 128;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_DAMPER"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_DAMPER (1u<<8)")]
        public const int SDL_HAPTIC_DAMPER = 256;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_INERTIA"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_INERTIA (1u<<9)")]
        public const int SDL_HAPTIC_INERTIA = 512;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_FRICTION"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_FRICTION (1u<<10)")]
        public const int SDL_HAPTIC_FRICTION = 1024;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_CUSTOM"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_CUSTOM (1u<<11)")]
        public const int SDL_HAPTIC_CUSTOM = 2048;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_GAIN"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_GAIN (1u<<12)")]
        public const uint SDL_HAPTIC_GAIN = (1U << 12);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_AUTOCENTER"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_AUTOCENTER (1u<<13)")]
        public const uint SDL_HAPTIC_AUTOCENTER = (1U << 13);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_STATUS"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_STATUS (1u<<14)")]
        public const uint SDL_HAPTIC_STATUS = (1U << 14);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_PAUSE"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_PAUSE (1u<<15)")]
        public const uint SDL_HAPTIC_PAUSE = (1U << 15);

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_POLAR"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_POLAR 0")]
        public const SDL_HapticDirectionType SDL_HAPTIC_POLAR = SDL_HapticDirectionType.SDL_HAPTIC_POLAR;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_CARTESIAN"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_CARTESIAN 1")]
        public const SDL_HapticDirectionType SDL_HAPTIC_CARTESIAN = SDL_HapticDirectionType.SDL_HAPTIC_CARTESIAN;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_SPHERICAL"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_SPHERICAL 2")]
        public const SDL_HapticDirectionType SDL_HAPTIC_SPHERICAL = SDL_HapticDirectionType.SDL_HAPTIC_SPHERICAL;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_STEERING_AXIS"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_STEERING_AXIS 3")]
        public const SDL_HapticDirectionType SDL_HAPTIC_STEERING_AXIS = SDL_HapticDirectionType.SDL_HAPTIC_STEERING_AXIS;

        /// <include file='../Documentation/SDL_haptic.xml' path='doc/member[@name="SDL_HAPTIC_INFINITY"]/*'/>
        [NativeTypeName("#define SDL_HAPTIC_INFINITY 4294967295U")]
        public const uint SDL_HAPTIC_INFINITY = 4294967295U;
    }
    #nullable restore

    public enum SDL_HapticDirectionType : byte
    {
        SDL_HAPTIC_POLAR = 0,
        SDL_HAPTIC_CARTESIAN = 1,
        SDL_HAPTIC_SPHERICAL = 2,
        SDL_HAPTIC_STEERING_AXIS = 3,
    }
}
