using System;
using System.Runtime.InteropServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HintPriority"]/*'/>
    public enum SDL_HintPriority : int
    {
        SDL_HINT_DEFAULT,
        SDL_HINT_NORMAL,
        SDL_HINT_OVERRIDE,
    }

    #nullable enable
    /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HintCallback"]/*'/>
    public delegate void SDL_HintCallback(string name, string? oldValue, string? newValue);

    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_SetHintWithPriority"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetHintWithPriority")]
        public static extern SDL_bool SDL_SetHintWithPriorityPtr([NativeTypeName("const char *")] byte* name, [NativeTypeName("const char *")] byte* value, SDL_HintPriority priority);

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_SetHintWithPriority(string, string, SDL_HintPriority)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool SDL_SetHintWithPriority(string name, string? value, SDL_HintPriority priority)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            using var valueText = new NativeText(value, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            fixed (byte* valuePointer = valueText)
            {
                return SDL_SetHintWithPriorityPtr(namePointer, valuePointer, priority);
            }
        }

        /// <inheritdoc cref="SDL_SetHintWithPriority(string, string, SDL_HintPriority)"/>
        public static SDL_bool SDL_SetHintWithPriority(ReadOnlySpan<byte> name, string? value, SDL_HintPriority priority)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            using var valueText = new NativeText(value, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            fixed (byte* valuePointer = valueText)
            {
                return SDL_SetHintWithPriorityPtr(namePointer, valuePointer, priority);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_SetHint"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_SetHint")]
        public static extern SDL_bool SDL_SetHintPtr([NativeTypeName("const char *")] byte* name, [NativeTypeName("const char *")] byte* value);

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_SetHint(string, string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool SDL_SetHint(string name, string? value)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            using var valueText = new NativeText(value, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            fixed (byte* valuePointer = valueText)
            {
                return SDL_SetHintPtr(namePointer, valuePointer);
            }
        }

        /// <inheritdoc cref="SDL_SetHint(string, string)"/>
        public static SDL_bool SDL_SetHint(ReadOnlySpan<byte> name, string? value)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            using var valueText = new NativeText(value, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            fixed (byte* valuePointer = valueText)
            {
                return SDL_SetHintPtr(namePointer, valuePointer);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_ResetHint"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_ResetHint")]
        public static extern SDL_bool SDL_ResetHintPtr([NativeTypeName("const char *")] byte* name);

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_ResetHint(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool SDL_ResetHint(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_ResetHintPtr(namePointer);
            }
        }

        /// <inheritdoc cref="SDL_ResetHint(string)"/>
        public static SDL_bool SDL_ResetHint(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_ResetHintPtr(namePointer);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_ResetHints"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ResetHints();

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_GetHint"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetHint")]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_GetHintPtr([NativeTypeName("const char *")] byte* name);

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_GetHint(string)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static string? SDL_GetHint(string name)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                var result = (nint)SDL_GetHintPtr(namePointer);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        /// <inheritdoc cref="SDL_GetHint(string)"/>
        public static string? SDL_GetHint(ReadOnlySpan<byte> name)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                var result = (nint)SDL_GetHintPtr(namePointer);
                return result == 0 ? null : NativeText.Read(result);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_GetHintBoolean"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_GetHintBoolean")]
        public static extern SDL_bool SDL_GetHintBooleanPtr([NativeTypeName("const char *")] byte* name, SDL_bool default_value);

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_GetHintBoolean(string, SDL_bool)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static SDL_bool SDL_GetHintBoolean(string name, SDL_bool default_value)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetHintBooleanPtr(namePointer, default_value);
            }
        }

        /// <inheritdoc cref="SDL_GetHintBoolean(string, SDL_bool)"/>
        public static SDL_bool SDL_GetHintBoolean(ReadOnlySpan<byte> name, SDL_bool default_value)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                return SDL_GetHintBooleanPtr(namePointer, default_value);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_AddHintCallback"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_AddHintCallback")]
        public static extern void SDL_AddHintCallbackPtr([NativeTypeName("const char *")] byte* name, [NativeTypeName("SDL_HintCallback")] delegate* unmanaged[Cdecl]<nint, byte*, byte*, byte*, void> callback, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_AddHintCallback(string, delegate* unmanaged[Cdecl]{nint, byte*, byte*, byte*, void}, nint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static void SDL_AddHintCallback(string name, delegate* unmanaged[Cdecl]<nint, byte*, byte*, byte*, void> callback, nint userdata)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                SDL_AddHintCallbackPtr(namePointer, callback, userdata);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_AddHintCallback(string, SDL_HintCallback)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static void SDL_AddHintCallback(string name, SDL_HintCallback callback)
        {
            SDL_DelHintCallback(name, callback);
            var number = SDL_AddHintCallbackCallbacks.Table.Add(callback ?? throw new ArgumentNullException(nameof(callback)), name ?? throw new ArgumentNullException(nameof(name)));
            SDL_AddHintCallback(name, SDL_AddHintCallbackCallbacks.Pointer, number);
        }

        private static class SDL_AddHintCallbackCallbacks
        {
            internal static readonly CallbackTable<SDL_HintCallback> Table = new CallbackTable<SDL_HintCallback>();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void Native(nint userdata, byte* name, byte* oldValue, byte* newValue);
            private static readonly Native Rooted = Run;
            internal static delegate* unmanaged[Cdecl]<nint, byte*, byte*, byte*, void> Pointer => (delegate* unmanaged[Cdecl]<nint, byte*, byte*, byte*, void> )Marshal.GetFunctionPointerForDelegate(Rooted);

            private static void Run(nint userdata, byte* name, byte* oldValue, byte* newValue)
            {
                try
                {
                    Table.Find(userdata)?.Invoke(NativeText.Read((nint)name), oldValue == null ? null : NativeText.Read((nint)oldValue), newValue == null ? null : NativeText.Read((nint)newValue));
                }
                catch (Exception error)
                {
                    CallbackFailure.End("SDL_AddHintCallback", error);
                    throw;
                }
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_AddHintCallback(ReadOnlySpan{byte}, delegate* unmanaged[Cdecl]{nint, byte*, byte*, byte*, void}, nint)"]/*'/>
        public static void SDL_AddHintCallback(ReadOnlySpan<byte> name, delegate* unmanaged[Cdecl]<nint, byte*, byte*, byte*, void> callback, nint userdata)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                SDL_AddHintCallbackPtr(namePointer, callback, userdata);
            }
        }

        /// <inheritdoc cref="SDL_AddHintCallback(string, SDL_HintCallback)"/>
        public static void SDL_AddHintCallback(ReadOnlySpan<byte> name, SDL_HintCallback callback)
        {
            SDL_DelHintCallback(name, callback);
            var number = SDL_AddHintCallbackCallbacks.Table.Add(callback ?? throw new ArgumentNullException(nameof(callback)), NativeText.Read(name));
            SDL_AddHintCallback(name, SDL_AddHintCallbackCallbacks.Pointer, number);
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_DelHintCallback"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, EntryPoint = "SDL_DelHintCallback")]
        public static extern void SDL_DelHintCallbackPtr([NativeTypeName("const char *")] byte* name, [NativeTypeName("SDL_HintCallback")] delegate* unmanaged[Cdecl]<nint, byte*, byte*, byte*, void> callback, [NativeTypeName("void*")] nint userdata);

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_DelHintCallback(string, delegate* unmanaged[Cdecl]{nint, byte*, byte*, byte*, void}, nint)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static void SDL_DelHintCallback(string name, delegate* unmanaged[Cdecl]<nint, byte*, byte*, byte*, void> callback, nint userdata)
        {
            using var nameText = new NativeText(name ?? throw new ArgumentNullException(nameof(name)), stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                SDL_DelHintCallbackPtr(namePointer, callback, userdata);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_DelHintCallback(string, SDL_HintCallback)"]/*'/>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static void SDL_DelHintCallback(string name, SDL_HintCallback callback)
        {
            var number = SDL_AddHintCallbackCallbacks.Table.Take(callback, name);
            if (number != 0)
            {
                SDL_DelHintCallback(name, SDL_AddHintCallbackCallbacks.Pointer, number);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_DelHintCallback(ReadOnlySpan{byte}, delegate* unmanaged[Cdecl]{nint, byte*, byte*, byte*, void}, nint)"]/*'/>
        public static void SDL_DelHintCallback(ReadOnlySpan<byte> name, delegate* unmanaged[Cdecl]<nint, byte*, byte*, byte*, void> callback, nint userdata)
        {
            using var nameText = new NativeText(name, stackalloc byte[NativeText.StackSize]);
            fixed (byte* namePointer = nameText)
            {
                SDL_DelHintCallbackPtr(namePointer, callback, userdata);
            }
        }

        /// <inheritdoc cref="SDL_DelHintCallback(string, SDL_HintCallback)"/>
        public static void SDL_DelHintCallback(ReadOnlySpan<byte> name, SDL_HintCallback callback)
        {
            var number = SDL_AddHintCallbackCallbacks.Table.Take(callback, NativeText.Read(name));
            if (number != 0)
            {
                SDL_DelHintCallback(name, SDL_AddHintCallbackCallbacks.Pointer, number);
            }
        }

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_ClearHints"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_ClearHints();

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ACCELEROMETER_AS_JOYSTICK"]/*'/>
        [NativeTypeName("#define SDL_HINT_ACCELEROMETER_AS_JOYSTICK \"SDL_ACCELEROMETER_AS_JOYSTICK\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ACCELEROMETER_AS_JOYSTICK => "SDL_ACCELEROMETER_AS_JOYSTICK"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ALLOW_ALT_TAB_WHILE_GRABBED"]/*'/>
        [NativeTypeName("#define SDL_HINT_ALLOW_ALT_TAB_WHILE_GRABBED \"SDL_ALLOW_ALT_TAB_WHILE_GRABBED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ALLOW_ALT_TAB_WHILE_GRABBED => "SDL_ALLOW_ALT_TAB_WHILE_GRABBED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ALLOW_TOPMOST"]/*'/>
        [NativeTypeName("#define SDL_HINT_ALLOW_TOPMOST \"SDL_ALLOW_TOPMOST\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ALLOW_TOPMOST => "SDL_ALLOW_TOPMOST"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ANDROID_APK_EXPANSION_MAIN_FILE_VERSION"]/*'/>
        [NativeTypeName("#define SDL_HINT_ANDROID_APK_EXPANSION_MAIN_FILE_VERSION \"SDL_ANDROID_APK_EXPANSION_MAIN_FILE_VERSION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ANDROID_APK_EXPANSION_MAIN_FILE_VERSION => "SDL_ANDROID_APK_EXPANSION_MAIN_FILE_VERSION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ANDROID_APK_EXPANSION_PATCH_FILE_VERSION"]/*'/>
        [NativeTypeName("#define SDL_HINT_ANDROID_APK_EXPANSION_PATCH_FILE_VERSION \"SDL_ANDROID_APK_EXPANSION_PATCH_FILE_VERSION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ANDROID_APK_EXPANSION_PATCH_FILE_VERSION => "SDL_ANDROID_APK_EXPANSION_PATCH_FILE_VERSION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ANDROID_BLOCK_ON_PAUSE"]/*'/>
        [NativeTypeName("#define SDL_HINT_ANDROID_BLOCK_ON_PAUSE \"SDL_ANDROID_BLOCK_ON_PAUSE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ANDROID_BLOCK_ON_PAUSE => "SDL_ANDROID_BLOCK_ON_PAUSE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ANDROID_BLOCK_ON_PAUSE_PAUSEAUDIO"]/*'/>
        [NativeTypeName("#define SDL_HINT_ANDROID_BLOCK_ON_PAUSE_PAUSEAUDIO \"SDL_ANDROID_BLOCK_ON_PAUSE_PAUSEAUDIO\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ANDROID_BLOCK_ON_PAUSE_PAUSEAUDIO => "SDL_ANDROID_BLOCK_ON_PAUSE_PAUSEAUDIO"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ANDROID_TRAP_BACK_BUTTON"]/*'/>
        [NativeTypeName("#define SDL_HINT_ANDROID_TRAP_BACK_BUTTON \"SDL_ANDROID_TRAP_BACK_BUTTON\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ANDROID_TRAP_BACK_BUTTON => "SDL_ANDROID_TRAP_BACK_BUTTON"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_APP_NAME"]/*'/>
        [NativeTypeName("#define SDL_HINT_APP_NAME \"SDL_APP_NAME\"")]
        public static ReadOnlySpan<byte> SDL_HINT_APP_NAME => "SDL_APP_NAME"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_APPLE_TV_CONTROLLER_UI_EVENTS"]/*'/>
        [NativeTypeName("#define SDL_HINT_APPLE_TV_CONTROLLER_UI_EVENTS \"SDL_APPLE_TV_CONTROLLER_UI_EVENTS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_APPLE_TV_CONTROLLER_UI_EVENTS => "SDL_APPLE_TV_CONTROLLER_UI_EVENTS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_APPLE_TV_REMOTE_ALLOW_ROTATION"]/*'/>
        [NativeTypeName("#define SDL_HINT_APPLE_TV_REMOTE_ALLOW_ROTATION \"SDL_APPLE_TV_REMOTE_ALLOW_ROTATION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_APPLE_TV_REMOTE_ALLOW_ROTATION => "SDL_APPLE_TV_REMOTE_ALLOW_ROTATION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUDIO_CATEGORY"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUDIO_CATEGORY \"SDL_AUDIO_CATEGORY\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUDIO_CATEGORY => "SDL_AUDIO_CATEGORY"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUDIO_DEVICE_APP_NAME"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUDIO_DEVICE_APP_NAME \"SDL_AUDIO_DEVICE_APP_NAME\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUDIO_DEVICE_APP_NAME => "SDL_AUDIO_DEVICE_APP_NAME"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUDIO_DEVICE_STREAM_NAME"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUDIO_DEVICE_STREAM_NAME \"SDL_AUDIO_DEVICE_STREAM_NAME\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUDIO_DEVICE_STREAM_NAME => "SDL_AUDIO_DEVICE_STREAM_NAME"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUDIO_DEVICE_STREAM_ROLE"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUDIO_DEVICE_STREAM_ROLE \"SDL_AUDIO_DEVICE_STREAM_ROLE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUDIO_DEVICE_STREAM_ROLE => "SDL_AUDIO_DEVICE_STREAM_ROLE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUDIO_RESAMPLING_MODE"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUDIO_RESAMPLING_MODE \"SDL_AUDIO_RESAMPLING_MODE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUDIO_RESAMPLING_MODE => "SDL_AUDIO_RESAMPLING_MODE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUTO_UPDATE_JOYSTICKS"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUTO_UPDATE_JOYSTICKS \"SDL_AUTO_UPDATE_JOYSTICKS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUTO_UPDATE_JOYSTICKS => "SDL_AUTO_UPDATE_JOYSTICKS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUTO_UPDATE_SENSORS"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUTO_UPDATE_SENSORS \"SDL_AUTO_UPDATE_SENSORS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUTO_UPDATE_SENSORS => "SDL_AUTO_UPDATE_SENSORS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_BMP_SAVE_LEGACY_FORMAT"]/*'/>
        [NativeTypeName("#define SDL_HINT_BMP_SAVE_LEGACY_FORMAT \"SDL_BMP_SAVE_LEGACY_FORMAT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_BMP_SAVE_LEGACY_FORMAT => "SDL_BMP_SAVE_LEGACY_FORMAT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_DISPLAY_USABLE_BOUNDS"]/*'/>
        [NativeTypeName("#define SDL_HINT_DISPLAY_USABLE_BOUNDS \"SDL_DISPLAY_USABLE_BOUNDS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_DISPLAY_USABLE_BOUNDS => "SDL_DISPLAY_USABLE_BOUNDS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_EMSCRIPTEN_ASYNCIFY"]/*'/>
        [NativeTypeName("#define SDL_HINT_EMSCRIPTEN_ASYNCIFY \"SDL_EMSCRIPTEN_ASYNCIFY\"")]
        public static ReadOnlySpan<byte> SDL_HINT_EMSCRIPTEN_ASYNCIFY => "SDL_EMSCRIPTEN_ASYNCIFY"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_EMSCRIPTEN_KEYBOARD_ELEMENT"]/*'/>
        [NativeTypeName("#define SDL_HINT_EMSCRIPTEN_KEYBOARD_ELEMENT \"SDL_EMSCRIPTEN_KEYBOARD_ELEMENT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_EMSCRIPTEN_KEYBOARD_ELEMENT => "SDL_EMSCRIPTEN_KEYBOARD_ELEMENT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ENABLE_SCREEN_KEYBOARD"]/*'/>
        [NativeTypeName("#define SDL_HINT_ENABLE_SCREEN_KEYBOARD \"SDL_ENABLE_SCREEN_KEYBOARD\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ENABLE_SCREEN_KEYBOARD => "SDL_ENABLE_SCREEN_KEYBOARD"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_EVENT_LOGGING"]/*'/>
        [NativeTypeName("#define SDL_HINT_EVENT_LOGGING \"SDL_EVENT_LOGGING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_EVENT_LOGGING => "SDL_EVENT_LOGGING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_FORCE_RAISEWINDOW"]/*'/>
        [NativeTypeName("#define SDL_HINT_FORCE_RAISEWINDOW \"SDL_HINT_FORCE_RAISEWINDOW\"")]
        public static ReadOnlySpan<byte> SDL_HINT_FORCE_RAISEWINDOW => "SDL_HINT_FORCE_RAISEWINDOW"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_FRAMEBUFFER_ACCELERATION"]/*'/>
        [NativeTypeName("#define SDL_HINT_FRAMEBUFFER_ACCELERATION \"SDL_FRAMEBUFFER_ACCELERATION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_FRAMEBUFFER_ACCELERATION => "SDL_FRAMEBUFFER_ACCELERATION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_GAMECONTROLLERCONFIG"]/*'/>
        [NativeTypeName("#define SDL_HINT_GAMECONTROLLERCONFIG \"SDL_GAMECONTROLLERCONFIG\"")]
        public static ReadOnlySpan<byte> SDL_HINT_GAMECONTROLLERCONFIG => "SDL_GAMECONTROLLERCONFIG"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_GAMECONTROLLERCONFIG_FILE"]/*'/>
        [NativeTypeName("#define SDL_HINT_GAMECONTROLLERCONFIG_FILE \"SDL_GAMECONTROLLERCONFIG_FILE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_GAMECONTROLLERCONFIG_FILE => "SDL_GAMECONTROLLERCONFIG_FILE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_GAMECONTROLLERTYPE"]/*'/>
        [NativeTypeName("#define SDL_HINT_GAMECONTROLLERTYPE \"SDL_GAMECONTROLLERTYPE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_GAMECONTROLLERTYPE => "SDL_GAMECONTROLLERTYPE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_GAMECONTROLLER_IGNORE_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_GAMECONTROLLER_IGNORE_DEVICES \"SDL_GAMECONTROLLER_IGNORE_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_GAMECONTROLLER_IGNORE_DEVICES => "SDL_GAMECONTROLLER_IGNORE_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_GAMECONTROLLER_IGNORE_DEVICES_EXCEPT"]/*'/>
        [NativeTypeName("#define SDL_HINT_GAMECONTROLLER_IGNORE_DEVICES_EXCEPT \"SDL_GAMECONTROLLER_IGNORE_DEVICES_EXCEPT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_GAMECONTROLLER_IGNORE_DEVICES_EXCEPT => "SDL_GAMECONTROLLER_IGNORE_DEVICES_EXCEPT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_GAMECONTROLLER_USE_BUTTON_LABELS"]/*'/>
        [NativeTypeName("#define SDL_HINT_GAMECONTROLLER_USE_BUTTON_LABELS \"SDL_GAMECONTROLLER_USE_BUTTON_LABELS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_GAMECONTROLLER_USE_BUTTON_LABELS => "SDL_GAMECONTROLLER_USE_BUTTON_LABELS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_GRAB_KEYBOARD"]/*'/>
        [NativeTypeName("#define SDL_HINT_GRAB_KEYBOARD \"SDL_GRAB_KEYBOARD\"")]
        public static ReadOnlySpan<byte> SDL_HINT_GRAB_KEYBOARD => "SDL_GRAB_KEYBOARD"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_HIDAPI_IGNORE_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_HIDAPI_IGNORE_DEVICES \"SDL_HIDAPI_IGNORE_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_HIDAPI_IGNORE_DEVICES => "SDL_HIDAPI_IGNORE_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_IDLE_TIMER_DISABLED"]/*'/>
        [NativeTypeName("#define SDL_HINT_IDLE_TIMER_DISABLED \"SDL_IOS_IDLE_TIMER_DISABLED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_IDLE_TIMER_DISABLED => "SDL_IOS_IDLE_TIMER_DISABLED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_IME_INTERNAL_EDITING"]/*'/>
        [NativeTypeName("#define SDL_HINT_IME_INTERNAL_EDITING \"SDL_IME_INTERNAL_EDITING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_IME_INTERNAL_EDITING => "SDL_IME_INTERNAL_EDITING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_IME_SHOW_UI"]/*'/>
        [NativeTypeName("#define SDL_HINT_IME_SHOW_UI \"SDL_IME_SHOW_UI\"")]
        public static ReadOnlySpan<byte> SDL_HINT_IME_SHOW_UI => "SDL_IME_SHOW_UI"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_IME_SUPPORT_EXTENDED_TEXT"]/*'/>
        [NativeTypeName("#define SDL_HINT_IME_SUPPORT_EXTENDED_TEXT \"SDL_IME_SUPPORT_EXTENDED_TEXT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_IME_SUPPORT_EXTENDED_TEXT => "SDL_IME_SUPPORT_EXTENDED_TEXT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_IOS_HIDE_HOME_INDICATOR"]/*'/>
        [NativeTypeName("#define SDL_HINT_IOS_HIDE_HOME_INDICATOR \"SDL_IOS_HIDE_HOME_INDICATOR\"")]
        public static ReadOnlySpan<byte> SDL_HINT_IOS_HIDE_HOME_INDICATOR => "SDL_IOS_HIDE_HOME_INDICATOR"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_ALLOW_BACKGROUND_EVENTS"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_ALLOW_BACKGROUND_EVENTS \"SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_ALLOW_BACKGROUND_EVENTS => "SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_ARCADESTICK_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_ARCADESTICK_DEVICES \"SDL_JOYSTICK_ARCADESTICK_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_ARCADESTICK_DEVICES => "SDL_JOYSTICK_ARCADESTICK_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_ARCADESTICK_DEVICES_EXCLUDED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_ARCADESTICK_DEVICES_EXCLUDED \"SDL_JOYSTICK_ARCADESTICK_DEVICES_EXCLUDED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_ARCADESTICK_DEVICES_EXCLUDED => "SDL_JOYSTICK_ARCADESTICK_DEVICES_EXCLUDED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_BLACKLIST_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_BLACKLIST_DEVICES \"SDL_JOYSTICK_BLACKLIST_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_BLACKLIST_DEVICES => "SDL_JOYSTICK_BLACKLIST_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_BLACKLIST_DEVICES_EXCLUDED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_BLACKLIST_DEVICES_EXCLUDED \"SDL_JOYSTICK_BLACKLIST_DEVICES_EXCLUDED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_BLACKLIST_DEVICES_EXCLUDED => "SDL_JOYSTICK_BLACKLIST_DEVICES_EXCLUDED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_FLIGHTSTICK_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_FLIGHTSTICK_DEVICES \"SDL_JOYSTICK_FLIGHTSTICK_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_FLIGHTSTICK_DEVICES => "SDL_JOYSTICK_FLIGHTSTICK_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_FLIGHTSTICK_DEVICES_EXCLUDED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_FLIGHTSTICK_DEVICES_EXCLUDED \"SDL_JOYSTICK_FLIGHTSTICK_DEVICES_EXCLUDED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_FLIGHTSTICK_DEVICES_EXCLUDED => "SDL_JOYSTICK_FLIGHTSTICK_DEVICES_EXCLUDED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_GAMECUBE_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_GAMECUBE_DEVICES \"SDL_JOYSTICK_GAMECUBE_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_GAMECUBE_DEVICES => "SDL_JOYSTICK_GAMECUBE_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_GAMECUBE_DEVICES_EXCLUDED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_GAMECUBE_DEVICES_EXCLUDED \"SDL_JOYSTICK_GAMECUBE_DEVICES_EXCLUDED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_GAMECUBE_DEVICES_EXCLUDED => "SDL_JOYSTICK_GAMECUBE_DEVICES_EXCLUDED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI \"SDL_JOYSTICK_HIDAPI\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI => "SDL_JOYSTICK_HIDAPI"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_GAMECUBE"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_GAMECUBE \"SDL_JOYSTICK_HIDAPI_GAMECUBE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_GAMECUBE => "SDL_JOYSTICK_HIDAPI_GAMECUBE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_GAMECUBE_RUMBLE_BRAKE"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_GAMECUBE_RUMBLE_BRAKE \"SDL_JOYSTICK_GAMECUBE_RUMBLE_BRAKE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_GAMECUBE_RUMBLE_BRAKE => "SDL_JOYSTICK_GAMECUBE_RUMBLE_BRAKE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_JOY_CONS"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_JOY_CONS \"SDL_JOYSTICK_HIDAPI_JOY_CONS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_JOY_CONS => "SDL_JOYSTICK_HIDAPI_JOY_CONS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_COMBINE_JOY_CONS"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_COMBINE_JOY_CONS \"SDL_JOYSTICK_HIDAPI_COMBINE_JOY_CONS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_COMBINE_JOY_CONS => "SDL_JOYSTICK_HIDAPI_COMBINE_JOY_CONS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_VERTICAL_JOY_CONS"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_VERTICAL_JOY_CONS \"SDL_JOYSTICK_HIDAPI_VERTICAL_JOY_CONS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_VERTICAL_JOY_CONS => "SDL_JOYSTICK_HIDAPI_VERTICAL_JOY_CONS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_LUNA"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_LUNA \"SDL_JOYSTICK_HIDAPI_LUNA\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_LUNA => "SDL_JOYSTICK_HIDAPI_LUNA"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_NINTENDO_CLASSIC"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_NINTENDO_CLASSIC \"SDL_JOYSTICK_HIDAPI_NINTENDO_CLASSIC\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_NINTENDO_CLASSIC => "SDL_JOYSTICK_HIDAPI_NINTENDO_CLASSIC"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_SHIELD"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_SHIELD \"SDL_JOYSTICK_HIDAPI_SHIELD\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_SHIELD => "SDL_JOYSTICK_HIDAPI_SHIELD"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_PS3"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_PS3 \"SDL_JOYSTICK_HIDAPI_PS3\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_PS3 => "SDL_JOYSTICK_HIDAPI_PS3"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_PS4"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_PS4 \"SDL_JOYSTICK_HIDAPI_PS4\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_PS4 => "SDL_JOYSTICK_HIDAPI_PS4"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_PS4_RUMBLE"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_PS4_RUMBLE \"SDL_JOYSTICK_HIDAPI_PS4_RUMBLE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_PS4_RUMBLE => "SDL_JOYSTICK_HIDAPI_PS4_RUMBLE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_PS5"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_PS5 \"SDL_JOYSTICK_HIDAPI_PS5\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_PS5 => "SDL_JOYSTICK_HIDAPI_PS5"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_PS5_PLAYER_LED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_PS5_PLAYER_LED \"SDL_JOYSTICK_HIDAPI_PS5_PLAYER_LED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_PS5_PLAYER_LED => "SDL_JOYSTICK_HIDAPI_PS5_PLAYER_LED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_PS5_RUMBLE"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_PS5_RUMBLE \"SDL_JOYSTICK_HIDAPI_PS5_RUMBLE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_PS5_RUMBLE => "SDL_JOYSTICK_HIDAPI_PS5_RUMBLE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_STADIA"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_STADIA \"SDL_JOYSTICK_HIDAPI_STADIA\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_STADIA => "SDL_JOYSTICK_HIDAPI_STADIA"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_STEAM"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_STEAM \"SDL_JOYSTICK_HIDAPI_STEAM\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_STEAM => "SDL_JOYSTICK_HIDAPI_STEAM"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_STEAMDECK"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_STEAMDECK \"SDL_JOYSTICK_HIDAPI_STEAMDECK\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_STEAMDECK => "SDL_JOYSTICK_HIDAPI_STEAMDECK"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_SWITCH"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_SWITCH \"SDL_JOYSTICK_HIDAPI_SWITCH\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_SWITCH => "SDL_JOYSTICK_HIDAPI_SWITCH"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_SWITCH_HOME_LED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_SWITCH_HOME_LED \"SDL_JOYSTICK_HIDAPI_SWITCH_HOME_LED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_SWITCH_HOME_LED => "SDL_JOYSTICK_HIDAPI_SWITCH_HOME_LED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_JOYCON_HOME_LED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_JOYCON_HOME_LED \"SDL_JOYSTICK_HIDAPI_JOYCON_HOME_LED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_JOYCON_HOME_LED => "SDL_JOYSTICK_HIDAPI_JOYCON_HOME_LED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_SWITCH_PLAYER_LED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_SWITCH_PLAYER_LED \"SDL_JOYSTICK_HIDAPI_SWITCH_PLAYER_LED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_SWITCH_PLAYER_LED => "SDL_JOYSTICK_HIDAPI_SWITCH_PLAYER_LED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_WII"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_WII \"SDL_JOYSTICK_HIDAPI_WII\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_WII => "SDL_JOYSTICK_HIDAPI_WII"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_WII_PLAYER_LED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_WII_PLAYER_LED \"SDL_JOYSTICK_HIDAPI_WII_PLAYER_LED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_WII_PLAYER_LED => "SDL_JOYSTICK_HIDAPI_WII_PLAYER_LED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_XBOX"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_XBOX \"SDL_JOYSTICK_HIDAPI_XBOX\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_XBOX => "SDL_JOYSTICK_HIDAPI_XBOX"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_XBOX_360"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_XBOX_360 \"SDL_JOYSTICK_HIDAPI_XBOX_360\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_XBOX_360 => "SDL_JOYSTICK_HIDAPI_XBOX_360"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_XBOX_360_PLAYER_LED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_XBOX_360_PLAYER_LED \"SDL_JOYSTICK_HIDAPI_XBOX_360_PLAYER_LED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_XBOX_360_PLAYER_LED => "SDL_JOYSTICK_HIDAPI_XBOX_360_PLAYER_LED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_XBOX_360_WIRELESS"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_XBOX_360_WIRELESS \"SDL_JOYSTICK_HIDAPI_XBOX_360_WIRELESS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_XBOX_360_WIRELESS => "SDL_JOYSTICK_HIDAPI_XBOX_360_WIRELESS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_XBOX_ONE"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_XBOX_ONE \"SDL_JOYSTICK_HIDAPI_XBOX_ONE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_XBOX_ONE => "SDL_JOYSTICK_HIDAPI_XBOX_ONE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HIDAPI_XBOX_ONE_HOME_LED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HIDAPI_XBOX_ONE_HOME_LED \"SDL_JOYSTICK_HIDAPI_XBOX_ONE_HOME_LED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HIDAPI_XBOX_ONE_HOME_LED => "SDL_JOYSTICK_HIDAPI_XBOX_ONE_HOME_LED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_IOKIT"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_IOKIT \"SDL_JOYSTICK_IOKIT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_IOKIT => "SDL_JOYSTICK_IOKIT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_MFI"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_MFI \"SDL_JOYSTICK_MFI\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_MFI => "SDL_JOYSTICK_MFI"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_RAWINPUT"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_RAWINPUT \"SDL_JOYSTICK_RAWINPUT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_RAWINPUT => "SDL_JOYSTICK_RAWINPUT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_RAWINPUT_CORRELATE_XINPUT"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_RAWINPUT_CORRELATE_XINPUT \"SDL_JOYSTICK_RAWINPUT_CORRELATE_XINPUT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_RAWINPUT_CORRELATE_XINPUT => "SDL_JOYSTICK_RAWINPUT_CORRELATE_XINPUT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_ROG_CHAKRAM"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_ROG_CHAKRAM \"SDL_JOYSTICK_ROG_CHAKRAM\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_ROG_CHAKRAM => "SDL_JOYSTICK_ROG_CHAKRAM"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_THREAD"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_THREAD \"SDL_JOYSTICK_THREAD\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_THREAD => "SDL_JOYSTICK_THREAD"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_THROTTLE_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_THROTTLE_DEVICES \"SDL_JOYSTICK_THROTTLE_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_THROTTLE_DEVICES => "SDL_JOYSTICK_THROTTLE_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_THROTTLE_DEVICES_EXCLUDED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_THROTTLE_DEVICES_EXCLUDED \"SDL_JOYSTICK_THROTTLE_DEVICES_EXCLUDED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_THROTTLE_DEVICES_EXCLUDED => "SDL_JOYSTICK_THROTTLE_DEVICES_EXCLUDED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_WGI"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_WGI \"SDL_JOYSTICK_WGI\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_WGI => "SDL_JOYSTICK_WGI"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_WHEEL_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_WHEEL_DEVICES \"SDL_JOYSTICK_WHEEL_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_WHEEL_DEVICES => "SDL_JOYSTICK_WHEEL_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_WHEEL_DEVICES_EXCLUDED"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_WHEEL_DEVICES_EXCLUDED \"SDL_JOYSTICK_WHEEL_DEVICES_EXCLUDED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_WHEEL_DEVICES_EXCLUDED => "SDL_JOYSTICK_WHEEL_DEVICES_EXCLUDED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_ZERO_CENTERED_DEVICES"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_ZERO_CENTERED_DEVICES \"SDL_JOYSTICK_ZERO_CENTERED_DEVICES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_ZERO_CENTERED_DEVICES => "SDL_JOYSTICK_ZERO_CENTERED_DEVICES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_KMSDRM_REQUIRE_DRM_MASTER"]/*'/>
        [NativeTypeName("#define SDL_HINT_KMSDRM_REQUIRE_DRM_MASTER \"SDL_KMSDRM_REQUIRE_DRM_MASTER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_KMSDRM_REQUIRE_DRM_MASTER => "SDL_KMSDRM_REQUIRE_DRM_MASTER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_DEVICE"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_DEVICE \"SDL_JOYSTICK_DEVICE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_DEVICE => "SDL_JOYSTICK_DEVICE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_JOYSTICK_HAPTIC_AXES"]/*'/>
        [NativeTypeName("#define SDL_HINT_JOYSTICK_HAPTIC_AXES \"SDL_JOYSTICK_HAPTIC_AXES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_JOYSTICK_HAPTIC_AXES => "SDL_JOYSTICK_HAPTIC_AXES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_LINUX_DIGITAL_HATS"]/*'/>
        [NativeTypeName("#define SDL_HINT_LINUX_DIGITAL_HATS \"SDL_LINUX_DIGITAL_HATS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_LINUX_DIGITAL_HATS => "SDL_LINUX_DIGITAL_HATS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_LINUX_HAT_DEADZONES"]/*'/>
        [NativeTypeName("#define SDL_HINT_LINUX_HAT_DEADZONES \"SDL_LINUX_HAT_DEADZONES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_LINUX_HAT_DEADZONES => "SDL_LINUX_HAT_DEADZONES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_LINUX_JOYSTICK_CLASSIC"]/*'/>
        [NativeTypeName("#define SDL_HINT_LINUX_JOYSTICK_CLASSIC \"SDL_LINUX_JOYSTICK_CLASSIC\"")]
        public static ReadOnlySpan<byte> SDL_HINT_LINUX_JOYSTICK_CLASSIC => "SDL_LINUX_JOYSTICK_CLASSIC"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_LINUX_JOYSTICK_DEADZONES"]/*'/>
        [NativeTypeName("#define SDL_HINT_LINUX_JOYSTICK_DEADZONES \"SDL_LINUX_JOYSTICK_DEADZONES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_LINUX_JOYSTICK_DEADZONES => "SDL_LINUX_JOYSTICK_DEADZONES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_LOGGING"]/*'/>
        [NativeTypeName("#define SDL_HINT_LOGGING \"SDL_LOGGING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_LOGGING => "SDL_LOGGING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MAC_BACKGROUND_APP"]/*'/>
        [NativeTypeName("#define SDL_HINT_MAC_BACKGROUND_APP \"SDL_MAC_BACKGROUND_APP\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MAC_BACKGROUND_APP => "SDL_MAC_BACKGROUND_APP"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MAC_CTRL_CLICK_EMULATE_RIGHT_CLICK"]/*'/>
        [NativeTypeName("#define SDL_HINT_MAC_CTRL_CLICK_EMULATE_RIGHT_CLICK \"SDL_MAC_CTRL_CLICK_EMULATE_RIGHT_CLICK\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MAC_CTRL_CLICK_EMULATE_RIGHT_CLICK => "SDL_MAC_CTRL_CLICK_EMULATE_RIGHT_CLICK"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MAC_OPENGL_ASYNC_DISPATCH"]/*'/>
        [NativeTypeName("#define SDL_HINT_MAC_OPENGL_ASYNC_DISPATCH \"SDL_MAC_OPENGL_ASYNC_DISPATCH\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MAC_OPENGL_ASYNC_DISPATCH => "SDL_MAC_OPENGL_ASYNC_DISPATCH"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_DOUBLE_CLICK_RADIUS"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_DOUBLE_CLICK_RADIUS \"SDL_MOUSE_DOUBLE_CLICK_RADIUS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_DOUBLE_CLICK_RADIUS => "SDL_MOUSE_DOUBLE_CLICK_RADIUS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_DOUBLE_CLICK_TIME"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_DOUBLE_CLICK_TIME \"SDL_MOUSE_DOUBLE_CLICK_TIME\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_DOUBLE_CLICK_TIME => "SDL_MOUSE_DOUBLE_CLICK_TIME"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_FOCUS_CLICKTHROUGH"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_FOCUS_CLICKTHROUGH \"SDL_MOUSE_FOCUS_CLICKTHROUGH\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_FOCUS_CLICKTHROUGH => "SDL_MOUSE_FOCUS_CLICKTHROUGH"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_NORMAL_SPEED_SCALE"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_NORMAL_SPEED_SCALE \"SDL_MOUSE_NORMAL_SPEED_SCALE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_NORMAL_SPEED_SCALE => "SDL_MOUSE_NORMAL_SPEED_SCALE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_RELATIVE_MODE_CENTER"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_RELATIVE_MODE_CENTER \"SDL_MOUSE_RELATIVE_MODE_CENTER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_RELATIVE_MODE_CENTER => "SDL_MOUSE_RELATIVE_MODE_CENTER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_RELATIVE_MODE_WARP"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_RELATIVE_MODE_WARP \"SDL_MOUSE_RELATIVE_MODE_WARP\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_RELATIVE_MODE_WARP => "SDL_MOUSE_RELATIVE_MODE_WARP"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_RELATIVE_SCALING"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_RELATIVE_SCALING \"SDL_MOUSE_RELATIVE_SCALING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_RELATIVE_SCALING => "SDL_MOUSE_RELATIVE_SCALING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_RELATIVE_SPEED_SCALE"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_RELATIVE_SPEED_SCALE \"SDL_MOUSE_RELATIVE_SPEED_SCALE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_RELATIVE_SPEED_SCALE => "SDL_MOUSE_RELATIVE_SPEED_SCALE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_RELATIVE_SYSTEM_SCALE"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_RELATIVE_SYSTEM_SCALE \"SDL_MOUSE_RELATIVE_SYSTEM_SCALE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_RELATIVE_SYSTEM_SCALE => "SDL_MOUSE_RELATIVE_SYSTEM_SCALE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_RELATIVE_WARP_MOTION"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_RELATIVE_WARP_MOTION \"SDL_MOUSE_RELATIVE_WARP_MOTION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_RELATIVE_WARP_MOTION => "SDL_MOUSE_RELATIVE_WARP_MOTION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_RELATIVE_CURSOR_VISIBLE"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_RELATIVE_CURSOR_VISIBLE \"SDL_MOUSE_RELATIVE_CURSOR_VISIBLE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_RELATIVE_CURSOR_VISIBLE => "SDL_MOUSE_RELATIVE_CURSOR_VISIBLE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_TOUCH_EVENTS"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_TOUCH_EVENTS \"SDL_MOUSE_TOUCH_EVENTS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_TOUCH_EVENTS => "SDL_MOUSE_TOUCH_EVENTS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_MOUSE_AUTO_CAPTURE"]/*'/>
        [NativeTypeName("#define SDL_HINT_MOUSE_AUTO_CAPTURE \"SDL_MOUSE_AUTO_CAPTURE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_MOUSE_AUTO_CAPTURE => "SDL_MOUSE_AUTO_CAPTURE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_NO_SIGNAL_HANDLERS"]/*'/>
        [NativeTypeName("#define SDL_HINT_NO_SIGNAL_HANDLERS \"SDL_NO_SIGNAL_HANDLERS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_NO_SIGNAL_HANDLERS => "SDL_NO_SIGNAL_HANDLERS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_OPENGL_ES_DRIVER"]/*'/>
        [NativeTypeName("#define SDL_HINT_OPENGL_ES_DRIVER \"SDL_OPENGL_ES_DRIVER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_OPENGL_ES_DRIVER => "SDL_OPENGL_ES_DRIVER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ORIENTATIONS"]/*'/>
        [NativeTypeName("#define SDL_HINT_ORIENTATIONS \"SDL_IOS_ORIENTATIONS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ORIENTATIONS => "SDL_IOS_ORIENTATIONS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_POLL_SENTINEL"]/*'/>
        [NativeTypeName("#define SDL_HINT_POLL_SENTINEL \"SDL_POLL_SENTINEL\"")]
        public static ReadOnlySpan<byte> SDL_HINT_POLL_SENTINEL => "SDL_POLL_SENTINEL"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_PREFERRED_LOCALES"]/*'/>
        [NativeTypeName("#define SDL_HINT_PREFERRED_LOCALES \"SDL_PREFERRED_LOCALES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_PREFERRED_LOCALES => "SDL_PREFERRED_LOCALES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_QTWAYLAND_CONTENT_ORIENTATION"]/*'/>
        [NativeTypeName("#define SDL_HINT_QTWAYLAND_CONTENT_ORIENTATION \"SDL_QTWAYLAND_CONTENT_ORIENTATION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_QTWAYLAND_CONTENT_ORIENTATION => "SDL_QTWAYLAND_CONTENT_ORIENTATION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_QTWAYLAND_WINDOW_FLAGS"]/*'/>
        [NativeTypeName("#define SDL_HINT_QTWAYLAND_WINDOW_FLAGS \"SDL_QTWAYLAND_WINDOW_FLAGS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_QTWAYLAND_WINDOW_FLAGS => "SDL_QTWAYLAND_WINDOW_FLAGS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_BATCHING"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_BATCHING \"SDL_RENDER_BATCHING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_BATCHING => "SDL_RENDER_BATCHING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_LINE_METHOD"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_LINE_METHOD \"SDL_RENDER_LINE_METHOD\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_LINE_METHOD => "SDL_RENDER_LINE_METHOD"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_DIRECT3D11_DEBUG"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_DIRECT3D11_DEBUG \"SDL_RENDER_DIRECT3D11_DEBUG\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_DIRECT3D11_DEBUG => "SDL_RENDER_DIRECT3D11_DEBUG"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_DIRECT3D_THREADSAFE"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_DIRECT3D_THREADSAFE \"SDL_RENDER_DIRECT3D_THREADSAFE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_DIRECT3D_THREADSAFE => "SDL_RENDER_DIRECT3D_THREADSAFE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_DRIVER"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_DRIVER \"SDL_RENDER_DRIVER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_DRIVER => "SDL_RENDER_DRIVER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_LOGICAL_SIZE_MODE"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_LOGICAL_SIZE_MODE \"SDL_RENDER_LOGICAL_SIZE_MODE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_LOGICAL_SIZE_MODE => "SDL_RENDER_LOGICAL_SIZE_MODE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_OPENGL_SHADERS"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_OPENGL_SHADERS \"SDL_RENDER_OPENGL_SHADERS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_OPENGL_SHADERS => "SDL_RENDER_OPENGL_SHADERS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_SCALE_QUALITY"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_SCALE_QUALITY \"SDL_RENDER_SCALE_QUALITY\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_SCALE_QUALITY => "SDL_RENDER_SCALE_QUALITY"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_VSYNC"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_VSYNC \"SDL_RENDER_VSYNC\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_VSYNC => "SDL_RENDER_VSYNC"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RENDER_METAL_PREFER_LOW_POWER_DEVICE"]/*'/>
        [NativeTypeName("#define SDL_HINT_RENDER_METAL_PREFER_LOW_POWER_DEVICE \"SDL_RENDER_METAL_PREFER_LOW_POWER_DEVICE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RENDER_METAL_PREFER_LOW_POWER_DEVICE => "SDL_RENDER_METAL_PREFER_LOW_POWER_DEVICE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ROG_GAMEPAD_MICE"]/*'/>
        [NativeTypeName("#define SDL_HINT_ROG_GAMEPAD_MICE \"SDL_ROG_GAMEPAD_MICE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ROG_GAMEPAD_MICE => "SDL_ROG_GAMEPAD_MICE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_ROG_GAMEPAD_MICE_EXCLUDED"]/*'/>
        [NativeTypeName("#define SDL_HINT_ROG_GAMEPAD_MICE_EXCLUDED \"SDL_ROG_GAMEPAD_MICE_EXCLUDED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_ROG_GAMEPAD_MICE_EXCLUDED => "SDL_ROG_GAMEPAD_MICE_EXCLUDED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_PS2_DYNAMIC_VSYNC"]/*'/>
        [NativeTypeName("#define SDL_HINT_PS2_DYNAMIC_VSYNC \"SDL_PS2_DYNAMIC_VSYNC\"")]
        public static ReadOnlySpan<byte> SDL_HINT_PS2_DYNAMIC_VSYNC => "SDL_PS2_DYNAMIC_VSYNC"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RETURN_KEY_HIDES_IME"]/*'/>
        [NativeTypeName("#define SDL_HINT_RETURN_KEY_HIDES_IME \"SDL_RETURN_KEY_HIDES_IME\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RETURN_KEY_HIDES_IME => "SDL_RETURN_KEY_HIDES_IME"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_RPI_VIDEO_LAYER"]/*'/>
        [NativeTypeName("#define SDL_HINT_RPI_VIDEO_LAYER \"SDL_RPI_VIDEO_LAYER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_RPI_VIDEO_LAYER => "SDL_RPI_VIDEO_LAYER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_SCREENSAVER_INHIBIT_ACTIVITY_NAME"]/*'/>
        [NativeTypeName("#define SDL_HINT_SCREENSAVER_INHIBIT_ACTIVITY_NAME \"SDL_SCREENSAVER_INHIBIT_ACTIVITY_NAME\"")]
        public static ReadOnlySpan<byte> SDL_HINT_SCREENSAVER_INHIBIT_ACTIVITY_NAME => "SDL_SCREENSAVER_INHIBIT_ACTIVITY_NAME"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_THREAD_FORCE_REALTIME_TIME_CRITICAL"]/*'/>
        [NativeTypeName("#define SDL_HINT_THREAD_FORCE_REALTIME_TIME_CRITICAL \"SDL_THREAD_FORCE_REALTIME_TIME_CRITICAL\"")]
        public static ReadOnlySpan<byte> SDL_HINT_THREAD_FORCE_REALTIME_TIME_CRITICAL => "SDL_THREAD_FORCE_REALTIME_TIME_CRITICAL"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_THREAD_PRIORITY_POLICY"]/*'/>
        [NativeTypeName("#define SDL_HINT_THREAD_PRIORITY_POLICY \"SDL_THREAD_PRIORITY_POLICY\"")]
        public static ReadOnlySpan<byte> SDL_HINT_THREAD_PRIORITY_POLICY => "SDL_THREAD_PRIORITY_POLICY"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_THREAD_STACK_SIZE"]/*'/>
        [NativeTypeName("#define SDL_HINT_THREAD_STACK_SIZE \"SDL_THREAD_STACK_SIZE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_THREAD_STACK_SIZE => "SDL_THREAD_STACK_SIZE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_TIMER_RESOLUTION"]/*'/>
        [NativeTypeName("#define SDL_HINT_TIMER_RESOLUTION \"SDL_TIMER_RESOLUTION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_TIMER_RESOLUTION => "SDL_TIMER_RESOLUTION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_TOUCH_MOUSE_EVENTS"]/*'/>
        [NativeTypeName("#define SDL_HINT_TOUCH_MOUSE_EVENTS \"SDL_TOUCH_MOUSE_EVENTS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_TOUCH_MOUSE_EVENTS => "SDL_TOUCH_MOUSE_EVENTS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VITA_TOUCH_MOUSE_DEVICE"]/*'/>
        [NativeTypeName("#define SDL_HINT_VITA_TOUCH_MOUSE_DEVICE \"SDL_HINT_VITA_TOUCH_MOUSE_DEVICE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VITA_TOUCH_MOUSE_DEVICE => "SDL_HINT_VITA_TOUCH_MOUSE_DEVICE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_TV_REMOTE_AS_JOYSTICK"]/*'/>
        [NativeTypeName("#define SDL_HINT_TV_REMOTE_AS_JOYSTICK \"SDL_TV_REMOTE_AS_JOYSTICK\"")]
        public static ReadOnlySpan<byte> SDL_HINT_TV_REMOTE_AS_JOYSTICK => "SDL_TV_REMOTE_AS_JOYSTICK"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_ALLOW_SCREENSAVER"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_ALLOW_SCREENSAVER \"SDL_VIDEO_ALLOW_SCREENSAVER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_ALLOW_SCREENSAVER => "SDL_VIDEO_ALLOW_SCREENSAVER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_DOUBLE_BUFFER"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_DOUBLE_BUFFER \"SDL_VIDEO_DOUBLE_BUFFER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_DOUBLE_BUFFER => "SDL_VIDEO_DOUBLE_BUFFER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_EGL_ALLOW_TRANSPARENCY"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_EGL_ALLOW_TRANSPARENCY \"SDL_VIDEO_EGL_ALLOW_TRANSPARENCY\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_EGL_ALLOW_TRANSPARENCY => "SDL_VIDEO_EGL_ALLOW_TRANSPARENCY"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_EXTERNAL_CONTEXT"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_EXTERNAL_CONTEXT \"SDL_VIDEO_EXTERNAL_CONTEXT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_EXTERNAL_CONTEXT => "SDL_VIDEO_EXTERNAL_CONTEXT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_HIGHDPI_DISABLED"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_HIGHDPI_DISABLED \"SDL_VIDEO_HIGHDPI_DISABLED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_HIGHDPI_DISABLED => "SDL_VIDEO_HIGHDPI_DISABLED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_MAC_FULLSCREEN_SPACES"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_MAC_FULLSCREEN_SPACES \"SDL_VIDEO_MAC_FULLSCREEN_SPACES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_MAC_FULLSCREEN_SPACES => "SDL_VIDEO_MAC_FULLSCREEN_SPACES"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_MINIMIZE_ON_FOCUS_LOSS"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_MINIMIZE_ON_FOCUS_LOSS \"SDL_VIDEO_MINIMIZE_ON_FOCUS_LOSS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_MINIMIZE_ON_FOCUS_LOSS => "SDL_VIDEO_MINIMIZE_ON_FOCUS_LOSS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_WAYLAND_ALLOW_LIBDECOR"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_WAYLAND_ALLOW_LIBDECOR \"SDL_VIDEO_WAYLAND_ALLOW_LIBDECOR\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_WAYLAND_ALLOW_LIBDECOR => "SDL_VIDEO_WAYLAND_ALLOW_LIBDECOR"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_WAYLAND_PREFER_LIBDECOR"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_WAYLAND_PREFER_LIBDECOR \"SDL_VIDEO_WAYLAND_PREFER_LIBDECOR\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_WAYLAND_PREFER_LIBDECOR => "SDL_VIDEO_WAYLAND_PREFER_LIBDECOR"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_WAYLAND_MODE_EMULATION"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_WAYLAND_MODE_EMULATION \"SDL_VIDEO_WAYLAND_MODE_EMULATION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_WAYLAND_MODE_EMULATION => "SDL_VIDEO_WAYLAND_MODE_EMULATION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_WAYLAND_EMULATE_MOUSE_WARP"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_WAYLAND_EMULATE_MOUSE_WARP \"SDL_VIDEO_WAYLAND_EMULATE_MOUSE_WARP\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_WAYLAND_EMULATE_MOUSE_WARP => "SDL_VIDEO_WAYLAND_EMULATE_MOUSE_WARP"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_WINDOW_SHARE_PIXEL_FORMAT"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_WINDOW_SHARE_PIXEL_FORMAT \"SDL_VIDEO_WINDOW_SHARE_PIXEL_FORMAT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_WINDOW_SHARE_PIXEL_FORMAT => "SDL_VIDEO_WINDOW_SHARE_PIXEL_FORMAT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_FOREIGN_WINDOW_OPENGL"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_FOREIGN_WINDOW_OPENGL \"SDL_VIDEO_FOREIGN_WINDOW_OPENGL\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_FOREIGN_WINDOW_OPENGL => "SDL_VIDEO_FOREIGN_WINDOW_OPENGL"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_FOREIGN_WINDOW_VULKAN"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_FOREIGN_WINDOW_VULKAN \"SDL_VIDEO_FOREIGN_WINDOW_VULKAN\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_FOREIGN_WINDOW_VULKAN => "SDL_VIDEO_FOREIGN_WINDOW_VULKAN"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_WIN_D3DCOMPILER"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_WIN_D3DCOMPILER \"SDL_VIDEO_WIN_D3DCOMPILER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_WIN_D3DCOMPILER => "SDL_VIDEO_WIN_D3DCOMPILER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_X11_FORCE_EGL"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_X11_FORCE_EGL \"SDL_VIDEO_X11_FORCE_EGL\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_X11_FORCE_EGL => "SDL_VIDEO_X11_FORCE_EGL"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_X11_NET_WM_BYPASS_COMPOSITOR"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_X11_NET_WM_BYPASS_COMPOSITOR \"SDL_VIDEO_X11_NET_WM_BYPASS_COMPOSITOR\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_X11_NET_WM_BYPASS_COMPOSITOR => "SDL_VIDEO_X11_NET_WM_BYPASS_COMPOSITOR"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_X11_NET_WM_PING"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_X11_NET_WM_PING \"SDL_VIDEO_X11_NET_WM_PING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_X11_NET_WM_PING => "SDL_VIDEO_X11_NET_WM_PING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_X11_WINDOW_VISUALID"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_X11_WINDOW_VISUALID \"SDL_VIDEO_X11_WINDOW_VISUALID\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_X11_WINDOW_VISUALID => "SDL_VIDEO_X11_WINDOW_VISUALID"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_X11_XINERAMA"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_X11_XINERAMA \"SDL_VIDEO_X11_XINERAMA\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_X11_XINERAMA => "SDL_VIDEO_X11_XINERAMA"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_X11_XRANDR"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_X11_XRANDR \"SDL_VIDEO_X11_XRANDR\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_X11_XRANDR => "SDL_VIDEO_X11_XRANDR"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEO_X11_XVIDMODE"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEO_X11_XVIDMODE \"SDL_VIDEO_X11_XVIDMODE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEO_X11_XVIDMODE => "SDL_VIDEO_X11_XVIDMODE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WAVE_FACT_CHUNK"]/*'/>
        [NativeTypeName("#define SDL_HINT_WAVE_FACT_CHUNK \"SDL_WAVE_FACT_CHUNK\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WAVE_FACT_CHUNK => "SDL_WAVE_FACT_CHUNK"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WAVE_RIFF_CHUNK_SIZE"]/*'/>
        [NativeTypeName("#define SDL_HINT_WAVE_RIFF_CHUNK_SIZE \"SDL_WAVE_RIFF_CHUNK_SIZE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WAVE_RIFF_CHUNK_SIZE => "SDL_WAVE_RIFF_CHUNK_SIZE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WAVE_TRUNCATION"]/*'/>
        [NativeTypeName("#define SDL_HINT_WAVE_TRUNCATION \"SDL_WAVE_TRUNCATION\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WAVE_TRUNCATION => "SDL_WAVE_TRUNCATION"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_DISABLE_THREAD_NAMING"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_DISABLE_THREAD_NAMING \"SDL_WINDOWS_DISABLE_THREAD_NAMING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_DISABLE_THREAD_NAMING => "SDL_WINDOWS_DISABLE_THREAD_NAMING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_ENABLE_MENU_MNEMONICS"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_ENABLE_MENU_MNEMONICS \"SDL_WINDOWS_ENABLE_MENU_MNEMONICS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_ENABLE_MENU_MNEMONICS => "SDL_WINDOWS_ENABLE_MENU_MNEMONICS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_ENABLE_MESSAGELOOP"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_ENABLE_MESSAGELOOP \"SDL_WINDOWS_ENABLE_MESSAGELOOP\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_ENABLE_MESSAGELOOP => "SDL_WINDOWS_ENABLE_MESSAGELOOP"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_FORCE_MUTEX_CRITICAL_SECTIONS"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_FORCE_MUTEX_CRITICAL_SECTIONS \"SDL_WINDOWS_FORCE_MUTEX_CRITICAL_SECTIONS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_FORCE_MUTEX_CRITICAL_SECTIONS => "SDL_WINDOWS_FORCE_MUTEX_CRITICAL_SECTIONS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_FORCE_SEMAPHORE_KERNEL"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_FORCE_SEMAPHORE_KERNEL \"SDL_WINDOWS_FORCE_SEMAPHORE_KERNEL\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_FORCE_SEMAPHORE_KERNEL => "SDL_WINDOWS_FORCE_SEMAPHORE_KERNEL"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_INTRESOURCE_ICON"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_INTRESOURCE_ICON \"SDL_WINDOWS_INTRESOURCE_ICON\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_INTRESOURCE_ICON => "SDL_WINDOWS_INTRESOURCE_ICON"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_INTRESOURCE_ICON_SMALL"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_INTRESOURCE_ICON_SMALL \"SDL_WINDOWS_INTRESOURCE_ICON_SMALL\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_INTRESOURCE_ICON_SMALL => "SDL_WINDOWS_INTRESOURCE_ICON_SMALL"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_NO_CLOSE_ON_ALT_F4"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_NO_CLOSE_ON_ALT_F4 \"SDL_WINDOWS_NO_CLOSE_ON_ALT_F4\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_NO_CLOSE_ON_ALT_F4 => "SDL_WINDOWS_NO_CLOSE_ON_ALT_F4"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_USE_D3D9EX"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_USE_D3D9EX \"SDL_WINDOWS_USE_D3D9EX\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_USE_D3D9EX => "SDL_WINDOWS_USE_D3D9EX"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_DPI_AWARENESS"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_DPI_AWARENESS \"SDL_WINDOWS_DPI_AWARENESS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_DPI_AWARENESS => "SDL_WINDOWS_DPI_AWARENESS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOWS_DPI_SCALING"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOWS_DPI_SCALING \"SDL_WINDOWS_DPI_SCALING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOWS_DPI_SCALING => "SDL_WINDOWS_DPI_SCALING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOW_FRAME_USABLE_WHILE_CURSOR_HIDDEN"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOW_FRAME_USABLE_WHILE_CURSOR_HIDDEN \"SDL_WINDOW_FRAME_USABLE_WHILE_CURSOR_HIDDEN\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOW_FRAME_USABLE_WHILE_CURSOR_HIDDEN => "SDL_WINDOW_FRAME_USABLE_WHILE_CURSOR_HIDDEN"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINDOW_NO_ACTIVATION_WHEN_SHOWN"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINDOW_NO_ACTIVATION_WHEN_SHOWN \"SDL_WINDOW_NO_ACTIVATION_WHEN_SHOWN\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINDOW_NO_ACTIVATION_WHEN_SHOWN => "SDL_WINDOW_NO_ACTIVATION_WHEN_SHOWN"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINRT_HANDLE_BACK_BUTTON"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINRT_HANDLE_BACK_BUTTON \"SDL_WINRT_HANDLE_BACK_BUTTON\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINRT_HANDLE_BACK_BUTTON => "SDL_WINRT_HANDLE_BACK_BUTTON"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINRT_PRIVACY_POLICY_LABEL"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINRT_PRIVACY_POLICY_LABEL \"SDL_WINRT_PRIVACY_POLICY_LABEL\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINRT_PRIVACY_POLICY_LABEL => "SDL_WINRT_PRIVACY_POLICY_LABEL"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_WINRT_PRIVACY_POLICY_URL"]/*'/>
        [NativeTypeName("#define SDL_HINT_WINRT_PRIVACY_POLICY_URL \"SDL_WINRT_PRIVACY_POLICY_URL\"")]
        public static ReadOnlySpan<byte> SDL_HINT_WINRT_PRIVACY_POLICY_URL => "SDL_WINRT_PRIVACY_POLICY_URL"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_X11_FORCE_OVERRIDE_REDIRECT"]/*'/>
        [NativeTypeName("#define SDL_HINT_X11_FORCE_OVERRIDE_REDIRECT \"SDL_X11_FORCE_OVERRIDE_REDIRECT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_X11_FORCE_OVERRIDE_REDIRECT => "SDL_X11_FORCE_OVERRIDE_REDIRECT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_XINPUT_ENABLED"]/*'/>
        [NativeTypeName("#define SDL_HINT_XINPUT_ENABLED \"SDL_XINPUT_ENABLED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_XINPUT_ENABLED => "SDL_XINPUT_ENABLED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_DIRECTINPUT_ENABLED"]/*'/>
        [NativeTypeName("#define SDL_HINT_DIRECTINPUT_ENABLED \"SDL_DIRECTINPUT_ENABLED\"")]
        public static ReadOnlySpan<byte> SDL_HINT_DIRECTINPUT_ENABLED => "SDL_DIRECTINPUT_ENABLED"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_XINPUT_USE_OLD_JOYSTICK_MAPPING"]/*'/>
        [NativeTypeName("#define SDL_HINT_XINPUT_USE_OLD_JOYSTICK_MAPPING \"SDL_XINPUT_USE_OLD_JOYSTICK_MAPPING\"")]
        public static ReadOnlySpan<byte> SDL_HINT_XINPUT_USE_OLD_JOYSTICK_MAPPING => "SDL_XINPUT_USE_OLD_JOYSTICK_MAPPING"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUDIO_INCLUDE_MONITORS"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUDIO_INCLUDE_MONITORS \"SDL_AUDIO_INCLUDE_MONITORS\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUDIO_INCLUDE_MONITORS => "SDL_AUDIO_INCLUDE_MONITORS"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_X11_WINDOW_TYPE"]/*'/>
        [NativeTypeName("#define SDL_HINT_X11_WINDOW_TYPE \"SDL_X11_WINDOW_TYPE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_X11_WINDOW_TYPE => "SDL_X11_WINDOW_TYPE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_QUIT_ON_LAST_WINDOW_CLOSE"]/*'/>
        [NativeTypeName("#define SDL_HINT_QUIT_ON_LAST_WINDOW_CLOSE \"SDL_QUIT_ON_LAST_WINDOW_CLOSE\"")]
        public static ReadOnlySpan<byte> SDL_HINT_QUIT_ON_LAST_WINDOW_CLOSE => "SDL_QUIT_ON_LAST_WINDOW_CLOSE"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_VIDEODRIVER"]/*'/>
        [NativeTypeName("#define SDL_HINT_VIDEODRIVER \"SDL_VIDEODRIVER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_VIDEODRIVER => "SDL_VIDEODRIVER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_AUDIODRIVER"]/*'/>
        [NativeTypeName("#define SDL_HINT_AUDIODRIVER \"SDL_AUDIODRIVER\"")]
        public static ReadOnlySpan<byte> SDL_HINT_AUDIODRIVER => "SDL_AUDIODRIVER"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_KMSDRM_DEVICE_INDEX"]/*'/>
        [NativeTypeName("#define SDL_HINT_KMSDRM_DEVICE_INDEX \"SDL_KMSDRM_DEVICE_INDEX\"")]
        public static ReadOnlySpan<byte> SDL_HINT_KMSDRM_DEVICE_INDEX => "SDL_KMSDRM_DEVICE_INDEX"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_TRACKPAD_IS_TOUCH_ONLY"]/*'/>
        [NativeTypeName("#define SDL_HINT_TRACKPAD_IS_TOUCH_ONLY \"SDL_TRACKPAD_IS_TOUCH_ONLY\"")]
        public static ReadOnlySpan<byte> SDL_HINT_TRACKPAD_IS_TOUCH_ONLY => "SDL_TRACKPAD_IS_TOUCH_ONLY"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_SHUTDOWN_DBUS_ON_QUIT"]/*'/>
        [NativeTypeName("#define SDL_HINT_SHUTDOWN_DBUS_ON_QUIT \"SDL_SHUTDOWN_DBUS_ON_QUIT\"")]
        public static ReadOnlySpan<byte> SDL_HINT_SHUTDOWN_DBUS_ON_QUIT => "SDL_SHUTDOWN_DBUS_ON_QUIT"u8;

        /// <include file='../Documentation/SDL_hints.xml' path='doc/member[@name="SDL_HINT_APPLE_RWFROMFILE_USE_RESOURCES"]/*'/>
        [NativeTypeName("#define SDL_HINT_APPLE_RWFROMFILE_USE_RESOURCES \"SDL_APPLE_RWFROMFILE_USE_RESOURCES\"")]
        public static ReadOnlySpan<byte> SDL_HINT_APPLE_RWFROMFILE_USE_RESOURCES => "SDL_APPLE_RWFROMFILE_USE_RESOURCES"u8;
    }
    #nullable restore
}
