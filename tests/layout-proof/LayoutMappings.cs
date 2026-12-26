using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Janset.SDL2.LayoutProof;

internal static class LayoutMappings
{
    private static readonly Action<Dictionary<Type, Storage>>[] MeasuredTypes =
    [
        Add<byte>,
        Add<sbyte>,
        Add<short>,
        Add<ushort>,
        Add<int>,
        Add<uint>,
        Add<long>,
        Add<ulong>,
        Add<float>,
        Add<double>,
        Add<nint>,
        Add<nuint>,
        Add<Guid>,
        Add<global::SDL2.Gfx.FPSmanager>,
        Add<global::SDL2.Image.IMG_Animation>,
        Add<global::SDL2.Image.IMG_InitFlags>,
        Add<global::SDL2.Mixer.MIX_InitFlags>,
        Add<global::SDL2.Mixer.Mix_Chunk>,
        Add<global::SDL2.Mixer.Mix_Fading>,
        Add<global::SDL2.Mixer.Mix_Music>,
        Add<global::SDL2.Mixer.Mix_MusicType>,
        Add<global::SDL2.SDL_ArrayOrder>,
        Add<global::SDL2.SDL_AssertData>,
        Add<global::SDL2.SDL_AssertState>,
        Add<global::SDL2.SDL_AudioCVTNative>,
        Add<global::SDL2.SDL_AudioCVTStorage>,
        Add<global::SDL2.SDL_AudioCallback>,
        Add<global::SDL2.SDL_AudioDeviceEvent>,
        Add<global::SDL2.SDL_AudioFilter>,
        Add<global::SDL2.SDL_AudioSpec>,
        Add<global::SDL2.SDL_AudioStatus>,
        Add<global::SDL2.SDL_AudioStream>,
        Add<global::SDL2.SDL_BitmapOrder>,
        Add<global::SDL2.SDL_BlendFactor>,
        Add<global::SDL2.SDL_BlendMode>,
        Add<global::SDL2.SDL_BlendOperation>,
        Add<global::SDL2.SDL_Color>,
        Add<global::SDL2.SDL_CommonEvent>,
        Add<global::SDL2.SDL_ControllerAxisEvent>,
        Add<global::SDL2.SDL_ControllerButtonEvent>,
        Add<global::SDL2.SDL_ControllerDeviceEvent>,
        Add<global::SDL2.SDL_ControllerSensorEvent>,
        Add<global::SDL2.SDL_ControllerTouchpadEvent>,
        Add<global::SDL2.SDL_Cursor>,
        Add<global::SDL2.SDL_DisplayEvent>,
        Add<global::SDL2.SDL_DisplayEventID>,
        Add<global::SDL2.SDL_DisplayMode>,
        Add<global::SDL2.SDL_DisplayOrientation>,
        Add<global::SDL2.SDL_DollarGestureEvent>,
        Add<global::SDL2.SDL_DropEvent>,
        Add<global::SDL2.SDL_Event>,
        Add<global::SDL2.SDL_EventType>,
        Add<global::SDL2.SDL_FPoint>,
        Add<global::SDL2.SDL_FRect>,
        Add<global::SDL2.SDL_Finger>,
        Add<global::SDL2.SDL_FlashOperation>,
        Add<global::SDL2.SDL_GLContext>,
        Add<global::SDL2.SDL_GLContextResetNotification>,
        Add<global::SDL2.SDL_GLattr>,
        Add<global::SDL2.SDL_GLcontextFlag>,
        Add<global::SDL2.SDL_GLcontextReleaseFlag>,
        Add<global::SDL2.SDL_GLprofile>,
        Add<global::SDL2.SDL_GameController>,
        Add<global::SDL2.SDL_GameControllerAxis>,
        Add<global::SDL2.SDL_GameControllerBindType>,
        Add<global::SDL2.SDL_GameControllerButton>,
        Add<global::SDL2.SDL_GameControllerButtonBind>,
        Add<global::SDL2.SDL_GameControllerButtonBind._value_e__Union>,
        Add<global::SDL2.SDL_GameControllerButtonBind._value_e__Union._hat_e__Struct>,
        Add<global::SDL2.SDL_GameControllerType>,
        Add<global::SDL2.SDL_Haptic>,
        Add<global::SDL2.SDL_HapticCondition>,
        Add<global::SDL2.SDL_HapticConstant>,
        Add<global::SDL2.SDL_HapticCustom>,
        Add<global::SDL2.SDL_HapticDirection>,
        Add<global::SDL2.SDL_HapticEffect>,
        Add<global::SDL2.SDL_HapticLeftRight>,
        Add<global::SDL2.SDL_HapticPeriodic>,
        Add<global::SDL2.SDL_HapticRamp>,
        Add<global::SDL2.SDL_HintPriority>,
        Add<global::SDL2.SDL_HitTestResult>,
        Add<global::SDL2.SDL_JoyAxisEvent>,
        Add<global::SDL2.SDL_JoyBallEvent>,
        Add<global::SDL2.SDL_JoyBatteryEvent>,
        Add<global::SDL2.SDL_JoyButtonEvent>,
        Add<global::SDL2.SDL_JoyDeviceEvent>,
        Add<global::SDL2.SDL_JoyHatEvent>,
        Add<global::SDL2.SDL_Joystick>,
        Add<global::SDL2.SDL_JoystickPowerLevel>,
        Add<global::SDL2.SDL_JoystickType>,
        Add<global::SDL2.SDL_KeyCode>,
        Add<global::SDL2.SDL_KeyboardEvent>,
        Add<global::SDL2.SDL_Keymod>,
        Add<global::SDL2.SDL_Keysym>,
        Add<global::SDL2.SDL_Locale>,
        Add<global::SDL2.SDL_LogCategory>,
        Add<global::SDL2.SDL_LogPriority>,
        Add<global::SDL2.SDL_MessageBoxButtonData>,
        Add<global::SDL2.SDL_MessageBoxButtonFlags>,
        Add<global::SDL2.SDL_MessageBoxColor>,
        Add<global::SDL2.SDL_MessageBoxColorScheme>,
        Add<global::SDL2.SDL_MessageBoxColorScheme._colors_e__FixedBuffer>,
        Add<global::SDL2.SDL_MessageBoxColorType>,
        Add<global::SDL2.SDL_MessageBoxData>,
        Add<global::SDL2.SDL_MessageBoxFlags>,
        Add<global::SDL2.SDL_MetalView>,
        Add<global::SDL2.SDL_MouseButtonEvent>,
        Add<global::SDL2.SDL_MouseMotionEvent>,
        Add<global::SDL2.SDL_MouseWheelDirection>,
        Add<global::SDL2.SDL_MouseWheelEvent>,
        Add<global::SDL2.SDL_MultiGestureEvent>,
        Add<global::SDL2.SDL_PackedLayout>,
        Add<global::SDL2.SDL_PackedOrder>,
        Add<global::SDL2.SDL_Palette>,
        Add<global::SDL2.SDL_PixelFormat>,
        Add<global::SDL2.SDL_PixelFormatEnum>,
        Add<global::SDL2.SDL_PixelType>,
        Add<global::SDL2.SDL_Point>,
        Add<global::SDL2.SDL_PowerState>,
        Add<global::SDL2.SDL_QuitEvent>,
        Add<global::SDL2.SDL_RWops>,
        Add<global::SDL2.SDL_Rect>,
        Add<global::SDL2.SDL_Renderer>,
        Add<global::SDL2.SDL_RendererFlags>,
        Add<global::SDL2.SDL_RendererFlip>,
        Add<global::SDL2.SDL_RendererInfo>,
        Add<global::SDL2.SDL_SYSWM_TYPE>,
        Add<global::SDL2.SDL_ScaleMode>,
        Add<global::SDL2.SDL_Scancode>,
        Add<global::SDL2.SDL_Sensor>,
        Add<global::SDL2.SDL_SensorEvent>,
        Add<global::SDL2.SDL_SensorType>,
        Add<global::SDL2.SDL_Surface>,
        Add<global::SDL2.SDL_SysWMEvent>,
        Add<global::SDL2.SDL_SysWMinfo>,
        Add<global::SDL2.SDL_SysWMmsg>,
        Add<global::SDL2.SDL_SystemCursor>,
        Add<global::SDL2.SDL_TextEditingEvent>,
        Add<global::SDL2.SDL_TextEditingExtEvent>,
        Add<global::SDL2.SDL_TextInputEvent>,
        Add<global::SDL2.SDL_Texture>,
        Add<global::SDL2.SDL_TextureAccess>,
        Add<global::SDL2.SDL_TextureModulate>,
        Add<global::SDL2.SDL_Thread>,
        Add<global::SDL2.SDL_ThreadPriority>,
        Add<global::SDL2.SDL_TouchDeviceType>,
        Add<global::SDL2.SDL_TouchFingerEvent>,
        Add<global::SDL2.SDL_UserEvent>,
        Add<global::SDL2.SDL_Vertex>,
        Add<global::SDL2.SDL_VirtualJoystickDesc>,
        Add<global::SDL2.SDL_VirtualJoystickDesc_Rumble>,
        Add<global::SDL2.SDL_VirtualJoystickDesc_RumbleTriggers>,
        Add<global::SDL2.SDL_VirtualJoystickDesc_SendEffect>,
        Add<global::SDL2.SDL_VirtualJoystickDesc_SetLED>,
        Add<global::SDL2.SDL_VirtualJoystickDesc_SetPlayerIndex>,
        Add<global::SDL2.SDL_VirtualJoystickDesc_Update>,
        Add<global::SDL2.SDL_WinRT_DeviceFamily>,
        Add<global::SDL2.SDL_WinRT_Path>,
        Add<global::SDL2.SDL_Window>,
        Add<global::SDL2.SDL_WindowEvent>,
        Add<global::SDL2.SDL_WindowEventID>,
        Add<global::SDL2.SDL_WindowFlags>,
        Add<global::SDL2.SDL_WindowShapeMode>,
        Add<global::SDL2.SDL_WindowShapeParams>,
        Add<global::SDL2.SDL_YUV_CONVERSION_MODE>,
        Add<global::SDL2.SDL_atomic_t>,
        Add<global::SDL2.SDL_bool>,
        Add<global::SDL2.SDL_cond>,
        Add<global::SDL2.SDL_errorcode>,
        Add<global::SDL2.SDL_eventaction>,
        Add<global::SDL2.SDL_hid_device>,
        Add<global::SDL2.SDL_hid_device_info>,
        Add<global::SDL2.SDL_iconv_t>,
        Add<global::SDL2.SDL_mutex>,
        Add<global::SDL2.SDL_sem>,
        Add<global::SDL2.SDL_version>,
        Add<global::SDL2.Ttf.TTF_Direction>,
        Add<global::SDL2.Ttf.TTF_Font>,
        Add<global::SDL2.WindowShapeMode>,
    ];

    internal static Dictionary<Type, Storage> MeasureTypes()
    {
        Dictionary<Type, Storage> types = [];

        foreach (var measure in MeasuredTypes)
        {
            measure(types);
        }

        return types;
    }

    internal static void Add<[DynamicallyAccessedMembers(PhysicalLayout.InstanceFields | DynamicallyAccessedMemberTypes.PublicProperties)] T>(Dictionary<Type, Storage> types)
        where T : unmanaged
    {
        var (size, alignment, stride, fields) = PhysicalLayout.Measure<T>();
        types.Add(typeof(T), new Storage(size, alignment, stride, fields, typeof(T).GetProperties()));
    }

    internal static readonly (string Family, Assembly Assembly)[] Assets =
    [
        ("SDL2", typeof(global::SDL2.SDL).Assembly),
        ("SDL2_gfx", typeof(global::SDL2.Gfx.FPSmanager).Assembly),
        ("SDL2_image", typeof(global::SDL2.Image.IMG_Animation).Assembly),
        ("SDL2_mixer", typeof(global::SDL2.Mixer.Mix_Chunk).Assembly),
        ("SDL2_ttf", typeof(global::SDL2.Ttf.TTF_Font).Assembly)
    ];

    internal static readonly string[] Callbacks =
    [
        "SDL_AudioCallback", "SDL_AudioFilter", "SDL_VirtualJoystickDesc_Rumble", "SDL_VirtualJoystickDesc_RumbleTriggers",
        "SDL_VirtualJoystickDesc_SendEffect", "SDL_VirtualJoystickDesc_SetLED", "SDL_VirtualJoystickDesc_SetPlayerIndex",
        "SDL_VirtualJoystickDesc_Update"
    ];

    internal static readonly string[] Handles =
    [
        "SDL_AudioStream", "SDL_GameController", "SDL_Haptic", "SDL_hid_device", "SDL_Joystick", "SDL_Cursor",
        "SDL_cond", "SDL_mutex", "SDL_sem", "SDL_Renderer", "SDL_Texture", "SDL_Sensor", "SDL_Thread",
        "SDL_Window", "SDL_GLContext", "SDL_MetalView", "Mix_Music", "TTF_Font"
    ];

    internal static readonly string[] Quarantined = ["SDL_RWops", "SDL_SysWMinfo", "SDL_SysWMmsg"];

    /// <summary>Value types that only managed code sees; no record, parameter or return value uses them.</summary>
    internal static readonly string[] ManagedOnly =
        ["SDL2/PreformattedText", "SDL2/NativeText", "SDL2_image/NativeText", "SDL2_mixer/NativeText", "SDL2_ttf/NativeText"];

    internal static readonly string[] ConditionalEnums = ["SDL_WinRT_DeviceFamily", "SDL_WinRT_Path"];

    internal static readonly Dictionary<Type, Type> WrapperElements = new()
    {
        [typeof(global::SDL2.SDL_MessageBoxColorScheme._colors_e__FixedBuffer)] = typeof(global::SDL2.SDL_MessageBoxColor)
    };

    /// <summary>The bindings keep a 64-bit member of a record in private storage of this type, behind a property.</summary>
    internal static bool IsPointerAligned(FieldInfo field) => field.FieldType.FullName == "SDL2.PointerAligned64";

    internal sealed record Storage(int Size, int Alignment, int Stride, FieldInfo[] Fields, PropertyInfo[] Properties);
}
