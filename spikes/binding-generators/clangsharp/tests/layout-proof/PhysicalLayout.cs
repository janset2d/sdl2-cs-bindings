using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace Janset.SDL2.LayoutProof;

internal static class PhysicalLayout
{
    internal const DynamicallyAccessedMemberTypes InstanceFields =
        DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.NonPublicFields;

    internal static (int Size, int Alignment, int Stride, FieldInfo[] Fields)
        Measure<[DynamicallyAccessedMembers(InstanceFields)] T>()
        where T : unmanaged
    {
        var prefix = new Prefix<T> { Marker = 1 };
        var pair = new T[2];
        return (Unsafe.SizeOf<T>(), (int)Unsafe.ByteOffset(ref prefix.Marker, ref Unsafe.As<T, byte>(ref prefix.Value)),
            (int)Unsafe.ByteOffset(ref pair[0], ref pair[1]),
            [.. typeof(T).GetTypeInfo().DeclaredFields.Where(field => field.IsStatic == typeof(T).IsEnum)]);
    }

    internal static (int Offset, int Extent) Field(FieldInfo field) => FieldProbe(field, null)(0);

    internal static (int Offset, int Extent)[] FixedElements(FieldInfo field, int count, Type element, int offset, int extent)
    {
        var key = $"{field.DeclaringType!.Name}.{field.Name}";
        var fields = field.FieldType.GetTypeInfo().DeclaredFields.Where(item => !item.IsStatic).ToArray();

        if (fields is not [{ Name: "FixedElementField" } first] || first.FieldType != element)
        {
            throw new InvalidDataException($"{key}: expected a single FixedElementField of type {element}.");
        }

        var probe = FieldProbe(field, first);
        var (start, width) = probe(0);

        if (start != offset || count <= 0 || (long)width * count != extent)
        {
            throw new InvalidDataException($"{key}: fixed-buffer start or extent disagrees with its backing storage.");
        }

        return [.. Enumerable.Range(0, count).Select(probe)];
    }

    private static Func<int, (int Offset, int Extent)> FieldProbe(FieldInfo field, FieldInfo? element)
    {
        var method = CreateProbe(typeof((int, int)), [typeof(int)], field.DeclaringType!);
        var il = method.GetILGenerator();
        il.DeclareLocal(field.DeclaringType!);
        il.Emit(OpCodes.Ldloca_S, (byte)0);
        il.Emit(OpCodes.Ldflda, field);

        if (element is not null)
        {
            // Take the actual first element's address on the owner, then index that contiguous storage.
            il.Emit(OpCodes.Ldflda, element);
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Sizeof, element.FieldType);
            il.Emit(OpCodes.Mul);
            il.Emit(OpCodes.Add);
        }

        il.Emit(OpCodes.Conv_U);
        il.Emit(OpCodes.Ldloca_S, (byte)0);
        il.Emit(OpCodes.Conv_U);
        il.Emit(OpCodes.Sub);
        il.Emit(OpCodes.Conv_I4);
        il.Emit(OpCodes.Sizeof, element?.FieldType ?? field.FieldType);
        il.Emit(OpCodes.Newobj, typeof((int, int)).GetConstructor([typeof(int), typeof(int)])!);
        il.Emit(OpCodes.Ret);
        return (Func<int, (int, int)>)method.CreateDelegate(typeof(Func<int, (int, int)>));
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

    private struct Prefix<T> where T : unmanaged
    {
        internal byte Marker;
        internal T Value;
    }
}
