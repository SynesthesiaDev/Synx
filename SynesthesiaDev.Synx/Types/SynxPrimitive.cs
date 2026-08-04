// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynesthesiaDev.Synx.Exceptions;

namespace SynesthesiaDev.Synx.Types;

public record SynxPrimitive(SynxType Type, object? Value) : ISynxElement
{
    public bool IsNull => Value == null;

    public override string ToString() => $"SynxPrimitive(Type={Type}, Value={Value}, IsNull={IsNull})";

    public string AsString() => getPrimitiveValue<string>(SynxType.String);
    public int AsInt() => getPrimitiveValue<int>(SynxType.Int);
    public float AsFloat() => getPrimitiveValue<float>(SynxType.Float);
    public double AsDouble() => getPrimitiveValue<double>(SynxType.Double);
    public long AsLong() => getPrimitiveValue<long>(SynxType.Long);
    public bool AsBool() => getPrimitiveValue<bool>(SynxType.Boolean);

    private T getPrimitiveValue<T>(SynxType type)
    {
        if (Type != type) throw new SynxDecodingException($"Type of this primitive is not {type}");
        return (T)Value!;
    }

    public static SynxPrimitive From<T>(T value)
    {
        return value switch
        {
            string _ => new SynxPrimitive(SynxType.String, value),
            int _ => new SynxPrimitive(SynxType.Int, value),
            float _ => new SynxPrimitive(SynxType.Float, value),
            double _ => new SynxPrimitive(SynxType.Double, value),
            long _ => new SynxPrimitive(SynxType.Long, value),
            bool _ => new SynxPrimitive(SynxType.Boolean, value),

            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
        };
    }
}
