using System.Runtime.InteropServices;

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
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_LockSensors();

        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_UnlockSensors();

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_NumSensors"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_NumSensors();

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDeviceName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_SensorGetDeviceName(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDeviceType"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SensorType SDL_SensorGetDeviceType(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDeviceNonPortableType"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SensorGetDeviceNonPortableType(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetDeviceInstanceID"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_SensorID")]
        public static extern int SDL_SensorGetDeviceInstanceID(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorOpen"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Sensor SDL_SensorOpen(int device_index);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorFromInstanceID"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_Sensor SDL_SensorFromInstanceID([NativeTypeName("SDL_SensorID")] int instance_id);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetName"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern byte* SDL_SensorGetName(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetType"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern SDL_SensorType SDL_SensorGetType(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetNonPortableType"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SensorGetNonPortableType(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetInstanceID"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("SDL_SensorID")]
        public static extern int SDL_SensorGetInstanceID(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorGetData"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SensorGetData(SDL_Sensor sensor, float* data, int num_values);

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
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SDL_SensorGetDataWithTimestamp(SDL_Sensor sensor, [NativeTypeName("Uint64 *")] ulong* timestamp, float* data, int num_values);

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
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SensorClose(SDL_Sensor sensor);

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_SensorUpdate"]/*'/>
        [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SDL_SensorUpdate();

        /// <include file='../Documentation/SDL_sensor.xml' path='doc/member[@name="SDL_STANDARD_GRAVITY"]/*'/>
        [NativeTypeName("#define SDL_STANDARD_GRAVITY 9.80665f")]
        public const float SDL_STANDARD_GRAVITY = 9.80665f;
    }
    #nullable restore
}
