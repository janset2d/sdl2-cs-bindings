using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    public enum SDL_SensorType : int
    {
        SDL_SENSOR_INVALID = -1,
        SDL_SENSOR_UNKNOWN,
        SDL_SENSOR_ACCEL,
        SDL_SENSOR_GYRO,
        SDL_SENSOR_ACCEL_L,
        SDL_SENSOR_GYRO_L,
        SDL_SENSOR_ACCEL_R,
        SDL_SENSOR_GYRO_R,
    }

    #nullable enable
    public static partial class SDL
    {
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_LockSensors();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_UnlockSensors();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_NumSensors();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_SensorGetDeviceName(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_SensorType SDL_SensorGetDeviceType(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SensorGetDeviceNonPortableType(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_SensorID")]
        public static safe partial int SDL_SensorGetDeviceInstanceID(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Sensor SDL_SensorOpen(int device_index);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_Sensor SDL_SensorFromInstanceID([NativeTypeName("SDL_SensorID")] int instance_id);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static safe partial byte* SDL_SensorGetName(SDL_Sensor sensor);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial SDL_SensorType SDL_SensorGetType(SDL_Sensor sensor);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial int SDL_SensorGetNonPortableType(SDL_Sensor sensor);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_SensorID")]
        public static safe partial int SDL_SensorGetInstanceID(SDL_Sensor sensor);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SensorGetData(SDL_Sensor sensor, float* data, int num_values);

        public static int SDL_SensorGetData(SDL_Sensor sensor, Span<float> data)
        {
            unsafe
            {
                float dataEmpty = default;
                fixed (float* dataPointer = data)
                {
                    return SDL_SensorGetData(sensor, dataPointer != null ? dataPointer : &dataEmpty, data.Length);
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial int SDL_SensorGetDataWithTimestamp(SDL_Sensor sensor, [NativeTypeName("Uint64 *")] ulong* timestamp, float* data, int num_values);

        public static int SDL_SensorGetDataWithTimestamp(SDL_Sensor sensor, out ulong timestamp, Span<float> data)
        {
            unsafe
            {
                ulong timestampValue = default;
                float dataEmpty = default;
                fixed (float* dataPointer = data)
                {
                    var result = SDL_SensorGetDataWithTimestamp(sensor, &timestampValue, dataPointer != null ? dataPointer : &dataEmpty, data.Length);
                    timestamp = timestampValue;
                    return result;
                }
            }
        }

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static unsafe partial void SDL_SensorClose(SDL_Sensor sensor);

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static safe partial void SDL_SensorUpdate();

        [NativeTypeName("#define SDL_STANDARD_GRAVITY 9.80665f")]
        public const float SDL_STANDARD_GRAVITY = 9.80665f;
    }
    #nullable restore
}
