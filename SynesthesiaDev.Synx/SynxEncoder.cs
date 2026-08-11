// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Globalization;
using System.Text;
using SynesthesiaDev.Synx.Exceptions;
using SynesthesiaDev.Synx.Types;

namespace SynesthesiaDev.Synx;

public static class SynxEncoder
{
    public static string Encode(ISynxElement root)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        if (root is not SynxObject obj)
            throw new SynxEncodingException("SynesthesiaDev.Synx documents must have an object at the root");

        var sb = new StringBuilder();
        writeObjectFields(sb, obj, indent: 0);
        return sb.ToString();
    }

    private static void writeValue(StringBuilder sb, ISynxElement element, int indent)
    {
        switch (element)
        {
            case SynxObject obj: writeObject(sb, obj, indent); break;
            case SynxList list: writeList(sb, list, indent); break;
            case SynxPrimitive prim: writePrimitive(sb, prim); break;
            case SynxNull: sb.Append("null"); break;
            default: throw new SynxEncodingException($"Unknown element type: {element.GetType()}");
        }
    }

    private static void writeObjectFields(StringBuilder sb, SynxObject obj, int indent)
    {
        foreach (var (key, value) in obj.ToList())
        {
            sb.Append(' ', indent * 4);
            sb.Append(key).Append(" = ");
            writeValue(sb, value, indent);
            sb.Append('\n');
        }
    }

    private static void writeObject(StringBuilder sb, SynxObject obj, int indent)
    {
        sb.Append("{\n");
        writeObjectFields(sb, obj, indent + 1);
        sb.Append(' ', indent * 4).Append('}');
    }

    private static void writeList(StringBuilder sb, SynxList list, int indent)
    {
        bool anyContainer = list.Any(e => e is SynxObject or SynxList);

        if (!anyContainer)
        {
            sb.Append('[');
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                writeValue(sb, list[i], indent);
            }
            sb.Append(']');
            return;
        }

        sb.Append("[\n");
        for (int i = 0; i < list.Count; i++)
        {
            sb.Append(' ', (indent + 1) * 4);
            writeValue(sb, list[i], indent + 1);
            if (i < list.Count - 1) sb.Append(',');
            sb.Append('\n');
        }
        sb.Append(' ', indent * 4).Append(']');
    }

    private static void writePrimitive(StringBuilder sb, SynxPrimitive prim)
    {
        if (prim.IsNull)
        {
            sb.Append("null");
            return;
        }

        sb.Append(prim.Type switch
        {
            SynxType.String => $"\"{prim.Value}\"",
            SynxType.Boolean => (bool)prim.Value! ? "true" : "false",
            SynxType.Int => prim.Value!.ToString(),
            SynxType.Long => $"{prim.Value}l",
            SynxType.Float => FormattableString.Invariant($"{prim.Value}f"),
            SynxType.Double => FormattableString.Invariant($"{prim.Value}"),
            _ => throw new SynxEncodingException($"Unknown primitive type: {prim.Type}")
        });
    }
}
