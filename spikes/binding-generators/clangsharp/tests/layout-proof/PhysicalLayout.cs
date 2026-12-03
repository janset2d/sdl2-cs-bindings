using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.LayoutProof;

internal static class PhysicalLayout
{
    internal const DynamicallyAccessedMemberTypes InstanceFields =
        DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.NonPublicFields;

    internal static (int Size, int Alignment, int Stride, FieldInfo[] Fields, Func<int, int, Type, int[]> FixedOffsets)
        Measure<[DynamicallyAccessedMembers(InstanceFields)] T>()
        where T : unmanaged
    {
        var prefix = new Prefix<T> { Marker = 1 };
        var pair = new T[2];
        return (Unsafe.SizeOf<T>(), (int)Unsafe.ByteOffset(ref prefix.Marker, ref Unsafe.As<T, byte>(ref prefix.Value)),
            (int)Unsafe.ByteOffset(ref pair[0], ref pair[1]),
            [.. typeof(T).GetTypeInfo().DeclaredFields.Where(field => field.IsStatic == typeof(T).IsEnum)],
            FixedOffsets<T>);
    }

    internal static (int Offset, int Extent) Field(FieldInfo field)
    {
        var method = CreateProbe(typeof((int, int)), Type.EmptyTypes, field.DeclaringType!);
        var il = method.GetILGenerator();
        il.DeclareLocal(field.DeclaringType!);
        il.Emit(OpCodes.Ldloca_S, (byte)0);
        il.Emit(OpCodes.Ldflda, field);
        il.Emit(OpCodes.Conv_U);
        il.Emit(OpCodes.Ldloca_S, (byte)0);
        il.Emit(OpCodes.Conv_U);
        il.Emit(OpCodes.Sub);
        il.Emit(OpCodes.Conv_I4);
        il.Emit(OpCodes.Sizeof, field.FieldType);
        il.Emit(OpCodes.Newobj, typeof((int, int)).GetConstructor([typeof(int), typeof(int)])!);
        il.Emit(OpCodes.Ret);
        return ((Func<(int, int)>)method.CreateDelegate(typeof(Func<(int, int)>)))();
    }

    internal static Func<int, int, byte, bool, byte> ArmImage(FieldInfo arm)
    {
        var method = CreateProbe(typeof(byte), [typeof(int), typeof(int), typeof(byte), typeof(bool)], arm.DeclaringType!);
        var il = method.GetILGenerator();
        il.DeclareLocal(arm.DeclaringType!);
        var fromNative = il.DefineLabel();

        il.Emit(OpCodes.Ldarg_3);
        il.Emit(OpCodes.Brtrue_S, fromNative);
        EmitAddress(native: false);
        il.Emit(OpCodes.Ldarg_2);
        il.Emit(OpCodes.Stind_I1);
        EmitAddress(native: true);
        il.Emit(OpCodes.Ldind_U1);
        il.Emit(OpCodes.Ret);

        il.MarkLabel(fromNative);
        EmitAddress(native: true);
        il.Emit(OpCodes.Ldarg_2);
        il.Emit(OpCodes.Stind_I1);
        EmitAddress(native: false);
        il.Emit(OpCodes.Ldind_U1);
        il.Emit(OpCodes.Ret);
        return (Func<int, int, byte, bool, byte>)method.CreateDelegate(typeof(Func<int, int, byte, bool, byte>));

        void EmitAddress(bool native)
        {
            il.Emit(OpCodes.Ldloca_S, (byte)0);

            if (!native)
            {
                il.Emit(OpCodes.Ldflda, arm);
            }

            il.Emit(native ? OpCodes.Ldarg_1 : OpCodes.Ldarg_0);
            il.Emit(OpCodes.Add);
        }
    }

    private static DynamicMethod CreateProbe(Type result, Type[] parameters, Type owner)
    {
#if NET
        if (!RuntimeFeature.IsDynamicCodeSupported)
        {
            throw new PlatformNotSupportedException("Physical layout probes require runtime IL generation.");
        }
#endif
        return new DynamicMethod("MeasureStorage", result, parameters, owner);
    }

    private static int[] FixedOffsets<T>(int start, int count, Type element) where T : unmanaged
    {
        T value = default;
        ref var origin = ref Unsafe.As<T, byte>(ref value);
        ref var buffer = ref Unsafe.Add(ref origin, start);
        return element switch
        {
            _ when element == typeof(byte) => Read<byte>(ref buffer, ref origin, count),
            _ when element == typeof(short) => Read<short>(ref buffer, ref origin, count),
            _ when element == typeof(ushort) => Read<ushort>(ref buffer, ref origin, count),
            _ when element == typeof(int) => Read<int>(ref buffer, ref origin, count),
            _ when element == typeof(uint) => Read<uint>(ref buffer, ref origin, count),
            _ when element == typeof(float) => Read<float>(ref buffer, ref origin, count),
            _ => throw new InvalidOperationException($"Unmapped fixed-buffer element {element}.")
        };
    }

    private static int[] Read<T>(ref byte start, ref byte origin, int count) where T : unmanaged
    {
        var offsets = new int[count];
        ref var first = ref Unsafe.As<byte, T>(ref start);

        for (var i = 0; i < offsets.Length; i++)
        {
            offsets[i] = (int)Unsafe.ByteOffset(ref origin, ref Unsafe.As<T, byte>(ref Unsafe.Add(ref first, i)));
        }

        return offsets;
    }

    private struct Prefix<T> where T : unmanaged
    {
        internal byte Marker;
        internal T Value;
    }
}
