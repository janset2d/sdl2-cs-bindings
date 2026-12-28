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
        Add<Gfx.FPSmanager>,
        Add<Image.IMG_Animation>,
        Add<Image.IMG_AnimationPtr>,
        Add<Image.IMG_InitFlags>,
        Add<Mixer.MIX_InitFlags>,
        Add<Mixer.Mix_Chunk>,
        Add<Mixer.Mix_ChunkPtr>,
        Add<Mixer.Mix_Fading>,
        Add<Mixer.Mix_Music>,
        Add<Mixer.Mix_MusicType>,
        Add<Net.IPaddress>,
        Add<Net.SDLNet_GenericSocket>,
        Add<Net.SDLNet_GenericSocketPtr>,
        Add<Net.SDLNet_SocketSet>,
        Add<Net.TCPsocket>,
        Add<Net.UDPpacket>,
        Add<Net.UDPpacketPtr>,
        Add<Net.UDPsocket>,
        Add<SDL_ArrayOrder>,
        Add<SDL_AssertData>,
        Add<SDL_AssertDataPtr>,
        Add<SDL_AssertState>,
        Add<SDL_AudioCVTNative>,
        Add<SDL_AudioCVTStorage>,
        Add<SDL_AudioSpec_callback>,
        Add<SDL_AudioDeviceEvent>,
        Add<SDL_AudioFilter>,
        Add<SDL_AudioSpec>,
        Add<SDL_AudioStatus>,
        Add<SDL_AudioStream>,
        Add<SDL_BitmapOrder>,
        Add<SDL_BlendFactor>,
        Add<SDL_BlendMode>,
        Add<SDL_BlendOperation>,
        Add<SDL_Color>,
        Add<SDL_CommonEvent>,
        Add<SDL_ControllerAxisEvent>,
        Add<SDL_ControllerButtonEvent>,
        Add<SDL_ControllerDeviceEvent>,
        Add<SDL_ControllerSensorEvent>,
        Add<SDL_ControllerSensorEvent._data_e__FixedBuffer>,
        Add<SDL_ControllerTouchpadEvent>,
        Add<SDL_Cursor>,
        Add<SDL_DisplayEvent>,
        Add<SDL_DisplayEventID>,
        Add<SDL_DisplayMode>,
        Add<SDL_DisplayOrientation>,
        Add<SDL_DollarGestureEvent>,
        Add<SDL_DropEvent>,
        Add<SDL_Event>,
        Add<SDL_EventType>,
        Add<SDL_FPoint>,
        Add<SDL_FRect>,
        Add<SDL_Finger>,
        Add<SDL_FingerPtr>,
        Add<SDL_FlashOperation>,
        Add<SDL_GLContext>,
        Add<SDL_GLContextResetNotification>,
        Add<SDL_GLattr>,
        Add<SDL_GLcontextFlag>,
        Add<SDL_GLcontextReleaseFlag>,
        Add<SDL_GLprofile>,
        Add<SDL_GameController>,
        Add<SDL_GameControllerAxis>,
        Add<SDL_GameControllerBindType>,
        Add<SDL_GameControllerButton>,
        Add<SDL_GameControllerButtonBind>,
        Add<SDL_GameControllerButtonBind._value_e__Union>,
        Add<SDL_GameControllerButtonBind._value_e__Union._hat_e__Struct>,
        Add<SDL_GameControllerType>,
        Add<SDL_Haptic>,
        Add<SDL_HapticCondition>,
        Add<SDL_HapticCondition._right_sat_e__FixedBuffer>,
        Add<SDL_HapticCondition._left_sat_e__FixedBuffer>,
        Add<SDL_HapticCondition._right_coeff_e__FixedBuffer>,
        Add<SDL_HapticCondition._left_coeff_e__FixedBuffer>,
        Add<SDL_HapticCondition._deadband_e__FixedBuffer>,
        Add<SDL_HapticCondition._center_e__FixedBuffer>,
        Add<SDL_HapticConstant>,
        Add<SDL_HapticCustom>,
        Add<SDL_HapticDirection>,
        Add<SDL_HapticDirection._dir_e__FixedBuffer>,
        Add<SDL_HapticEffect>,
        Add<SDL_HapticLeftRight>,
        Add<SDL_HapticPeriodic>,
        Add<SDL_HapticRamp>,
        Add<SDL_HintPriority>,
        Add<SDL_HitTestResult>,
        Add<SDL_JoyAxisEvent>,
        Add<SDL_JoyBallEvent>,
        Add<SDL_JoyBatteryEvent>,
        Add<SDL_JoyButtonEvent>,
        Add<SDL_JoyDeviceEvent>,
        Add<SDL_JoyHatEvent>,
        Add<SDL_Joystick>,
        Add<SDL_JoystickPowerLevel>,
        Add<SDL_JoystickType>,
        Add<SDL_KeyCode>,
        Add<SDL_KeyboardEvent>,
        Add<SDL_Keymod>,
        Add<SDL_Keysym>,
        Add<SDL_Locale>,
        Add<SDL_LogCategory>,
        Add<SDL_LogPriority>,
        Add<SDL_MessageBoxButtonData>,
        Add<SDL_MessageBoxButtonFlags>,
        Add<SDL_MessageBoxColor>,
        Add<SDL_MessageBoxColorScheme>,
        Add<SDL_MessageBoxColorScheme._colors_e__FixedBuffer>,
        Add<SDL_MessageBoxColorType>,
        Add<SDL_MessageBoxData>,
        Add<SDL_MessageBoxFlags>,
        Add<SDL_MetalView>,
        Add<SDL_MouseButtonEvent>,
        Add<SDL_MouseMotionEvent>,
        Add<SDL_MouseWheelDirection>,
        Add<SDL_MouseWheelEvent>,
        Add<SDL_MultiGestureEvent>,
        Add<SDL_PackedLayout>,
        Add<SDL_PackedOrder>,
        Add<SDL_Palette>,
        Add<SDL_PalettePtr>,
        Add<SDL_PixelFormat>,
        Add<SDL_PixelFormatPtr>,
        Add<SDL_PixelFormatEnum>,
        Add<SDL_PixelType>,
        Add<SDL_Point>,
        Add<SDL_PowerState>,
        Add<SDL_QuitEvent>,
        Add<SDL_RWops>,
        Add<SDL_Rect>,
        Add<SDL_Renderer>,
        Add<SDL_RendererFlags>,
        Add<SDL_RendererFlip>,
        Add<SDL_RendererInfo>,
        Add<SDL_RendererInfo._texture_formats_e__FixedBuffer>,
        Add<SDL_SYSWM_TYPE>,
        Add<SDL_ScaleMode>,
        Add<SDL_Scancode>,
        Add<SDL_Sensor>,
        Add<SDL_SensorEvent>,
        Add<SDL_SensorEvent._data_e__FixedBuffer>,
        Add<SDL_SensorType>,
        Add<SDL_Surface>,
        Add<SDL_SurfacePtr>,
        Add<SDL_SysWMEvent>,
        Add<SDL_SysWMinfo>,
        Add<SDL_SysWMinfo._info_e__Union>,
        Add<SDL_SysWMinfo._info_e__Union._win_e__Struct>,
        Add<SDL_SysWMinfo._info_e__Union._winrt_e__Struct>,
        Add<SDL_SysWMinfo._info_e__Union._x11_e__Struct>,
        Add<SDL_SysWMinfo._info_e__Union._cocoa_e__Struct>,
        Add<SDL_SysWMinfo._info_e__Union._uikit_e__Struct>,
        Add<SDL_SysWMinfo._info_e__Union._wl_e__Struct>,
        Add<SDL_SysWMinfo._info_e__Union._android_e__Struct>,
        Add<SDL_SysWMinfo._info_e__Union._kmsdrm_e__Struct>,
        Add<SDL_SysWMmsg>,
        Add<SDL_SystemCursor>,
        Add<SDL_TextEditingEvent>,
        Add<SDL_TextEditingExtEvent>,
        Add<SDL_TextInputEvent>,
        Add<SDL_Texture>,
        Add<SDL_TextureAccess>,
        Add<SDL_TextureModulate>,
        Add<SDL_Thread>,
        Add<SDL_ThreadPriority>,
        Add<SDL_TouchDeviceType>,
        Add<SDL_TouchFingerEvent>,
        Add<SDL_UserEvent>,
        Add<SDL_Vertex>,
        Add<SDL_VirtualJoystickDesc>,
        Add<SDL_VirtualJoystickDesc_Rumble>,
        Add<SDL_VirtualJoystickDesc_RumbleTriggers>,
        Add<SDL_VirtualJoystickDesc_SendEffect>,
        Add<SDL_VirtualJoystickDesc_SetLED>,
        Add<SDL_VirtualJoystickDesc_SetPlayerIndex>,
        Add<SDL_VirtualJoystickDesc_Update>,
        Add<SDL_WinRT_DeviceFamily>,
        Add<SDL_WinRT_Path>,
        Add<SDL_Window>,
        Add<SDL_WindowEvent>,
        Add<SDL_WindowEventID>,
        Add<SDL_WindowFlags>,
        Add<SDL_WindowShapeMode>,
        Add<SDL_WindowShapeParams>,
        Add<SDL_YUV_CONVERSION_MODE>,
        Add<SDL_atomic_t>,
        Add<SDL_bool>,
        Add<SDL_cond>,
        Add<SDL_errorcode>,
        Add<SDL_eventaction>,
        Add<SDL_hid_device>,
        Add<SDL_hid_device_info>,
        Add<SDL_hid_device_infoPtr>,
        Add<SDL_iconv_t>,
        Add<SDL_mutex>,
        Add<SDL_sem>,
        Add<SDL_version>,
        Add<Ttf.TTF_Direction>,
        Add<Ttf.TTF_Font>,
        Add<WindowShapeMode>,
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
        ("SDL2", typeof(SDL).Assembly),
        ("SDL2_gfx", typeof(Gfx.FPSmanager).Assembly),
        ("SDL2_image", typeof(Image.IMG_Animation).Assembly),
        ("SDL2_mixer", typeof(Mixer.Mix_Chunk).Assembly),
        ("SDL2_net", typeof(Net.IPaddress).Assembly),
        ("SDL2_ttf", typeof(Ttf.TTF_Font).Assembly)
    ];

    internal static readonly string[] Callbacks =
    [
        "SDL_AudioSpec_callback", "SDL_AudioFilter", "SDL_VirtualJoystickDesc_Rumble", "SDL_VirtualJoystickDesc_RumbleTriggers",
        "SDL_VirtualJoystickDesc_SendEffect", "SDL_VirtualJoystickDesc_SetLED", "SDL_VirtualJoystickDesc_SetPlayerIndex",
        "SDL_VirtualJoystickDesc_Update"
    ];

    /// <summary>The types over the address of a record. The record itself is measured against its native one.</summary>
    internal static readonly string[] RecordPointers =
    [
        "IMG_AnimationPtr", "Mix_ChunkPtr", "SDL_AssertDataPtr", "SDL_FingerPtr", "SDL_PalettePtr", "SDL_PixelFormatPtr", "SDL_SurfacePtr",
        "SDL_hid_device_infoPtr", "SDLNet_GenericSocketPtr", "UDPpacketPtr"
    ];

    internal static readonly string[] Handles =
    [
        "SDL_AudioStream", "SDL_GameController", "SDL_Haptic", "SDL_hid_device", "SDL_Joystick", "SDL_Cursor",
        "SDL_cond", "SDL_mutex", "SDL_sem", "SDL_Renderer", "SDL_Texture", "SDL_Sensor", "SDL_Thread",
        "SDL_Window", "SDL_GLContext", "SDL_MetalView", "Mix_Music", "TTF_Font",
        "TCPsocket", "UDPsocket", "SDLNet_SocketSet"
    ];

    internal static readonly string[] Quarantined = ["SDL_RWops", "SDL_SysWMmsg"];

    /// <summary>Value types that only managed code sees; no record, parameter or return value uses them.</summary>
    internal static readonly string[] ManagedOnly =
    [
        "SDL2/PreformattedText", "SDL2/NativeText", "SDL2_image/NativeText", "SDL2_mixer/NativeText", "SDL2_net/PreformattedText",
        "SDL2_net/NativeText", "SDL2_ttf/NativeText"
    ];

    /// <summary>C names this record by its tag only, because the typedef is a pointer to it.</summary>
    internal static readonly Dictionary<Type, string> Tags = new() { [typeof(Net.SDLNet_GenericSocket)] = "_SDLNet_GenericSocket" };

    /// <summary>The system whose C compiler has to measure a member that needs a header of that system. It may be absent on the others, and no other member may be.</summary>
    internal static readonly Dictionary<string, string> MeasuredOn = new(StringComparer.Ordinal)
    {
        ["SDL2/SDL_SysWMinfo.info.win"] = "win",
        ["SDL2/SDL_SysWMinfo.info.winrt"] = "win",
        ["SDL2/SDL_SysWMinfo.info.x11"] = "linux",
    };

    internal static readonly string[] ConditionalEnums = ["SDL_WinRT_DeviceFamily", "SDL_WinRT_Path"];

    internal static readonly Dictionary<Type, Type> WrapperElements = new()
    {
        [typeof(SDL_MessageBoxColorScheme._colors_e__FixedBuffer)] = typeof(SDL_MessageBoxColor),
        [typeof(SDL_RendererInfo._texture_formats_e__FixedBuffer)] = typeof(SDL_PixelFormatEnum),
        [typeof(SDL_ControllerSensorEvent._data_e__FixedBuffer)] = typeof(float),
        [typeof(SDL_SensorEvent._data_e__FixedBuffer)] = typeof(float),
        [typeof(SDL_HapticDirection._dir_e__FixedBuffer)] = typeof(int),
        [typeof(SDL_HapticCondition._right_sat_e__FixedBuffer)] = typeof(ushort),
        [typeof(SDL_HapticCondition._left_sat_e__FixedBuffer)] = typeof(ushort),
        [typeof(SDL_HapticCondition._right_coeff_e__FixedBuffer)] = typeof(short),
        [typeof(SDL_HapticCondition._left_coeff_e__FixedBuffer)] = typeof(short),
        [typeof(SDL_HapticCondition._deadband_e__FixedBuffer)] = typeof(ushort),
        [typeof(SDL_HapticCondition._center_e__FixedBuffer)] = typeof(short),
    };

    /// <summary>The bindings keep a 64-bit member of a record in private storage of this type, behind a property.</summary>
    internal static bool IsPointerAligned(FieldInfo field) => field.FieldType.FullName == "Janset.SDL2.PointerAligned64";

    internal sealed record Storage(int Size, int Alignment, int Stride, FieldInfo[] Fields, PropertyInfo[] Properties);
}
