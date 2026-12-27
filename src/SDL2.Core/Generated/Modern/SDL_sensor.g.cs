using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{

    /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType"]/*'/>
    public enum SDL_SensorType : int
    {
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType.SDL_SENSOR_INVALID"]/*'/>
        SDL_SENSOR_INVALID = -1,
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType.SDL_SENSOR_UNKNOWN"]/*'/>
        SDL_SENSOR_UNKNOWN,
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType.SDL_SENSOR_ACCEL"]/*'/>
        SDL_SENSOR_ACCEL,
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType.SDL_SENSOR_GYRO"]/*'/>
        SDL_SENSOR_GYRO,
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType.SDL_SENSOR_ACCEL_L"]/*'/>
        SDL_SENSOR_ACCEL_L,
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType.SDL_SENSOR_GYRO_L"]/*'/>
        SDL_SENSOR_GYRO_L,
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType.SDL_SENSOR_ACCEL_R"]/*'/>
        SDL_SENSOR_ACCEL_R,
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorType.SDL_SENSOR_GYRO_R"]/*'/>
        SDL_SENSOR_GYRO_R,
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_LockSensors"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_LockSensors();

        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnlockSensors();

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_NumSensors"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_NumSensors();

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDeviceName"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_SensorGetDeviceName(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDeviceType"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SensorType SDL_SensorGetDeviceType(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDeviceNonPortableType"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SensorGetDeviceNonPortableType(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDeviceInstanceID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_SensorID")]
        public static partial int SDL_SensorGetDeviceInstanceID(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorOpen"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Sensor SDL_SensorOpen(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorFromInstanceID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_Sensor SDL_SensorFromInstanceID([NativeTypeName("SDL_SensorID")] int instance_id);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetName"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("const char *")]
        public static partial byte* SDL_SensorGetName(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetType"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_SensorType SDL_SensorGetType(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetNonPortableType"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SensorGetNonPortableType(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetInstanceID"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        [return: NativeTypeName("SDL_SensorID")]
        public static partial int SDL_SensorGetInstanceID(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetData"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SensorGetData(SDL_Sensor sensor, float* data, int num_values);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetData(SDL_Sensor, Span{float})"]/*'/>
        public static int SDL_SensorGetData(SDL_Sensor sensor, Span<float> data)
        {
            float dataEmpty = default;
            fixed (float* dataPointer = data)
            {
                return SDL_SensorGetData(sensor, dataPointer != null ? dataPointer : &dataEmpty, data.Length);
            }
        }

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDataWithTimestamp"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial int SDL_SensorGetDataWithTimestamp(SDL_Sensor sensor, [NativeTypeName("Uint64 *")] ulong* timestamp, float* data, int num_values);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDataWithTimestamp(SDL_Sensor, out ulong, Span{float})"]/*'/>
        public static int SDL_SensorGetDataWithTimestamp(SDL_Sensor sensor, out ulong timestamp, Span<float> data)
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

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorClose"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_SensorClose(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorUpdate"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_SensorUpdate();

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_STANDARD_GRAVITY"]/*'/>
        [NativeTypeName("#define SDL_STANDARD_GRAVITY 9.80665f")]
        public const float SDL_STANDARD_GRAVITY = 9.80665f;
    }
    #nullable restore
}
