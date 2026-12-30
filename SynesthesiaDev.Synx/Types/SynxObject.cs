// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using SynesthesiaDev.Synx.Exceptions;

namespace SynesthesiaDev.Synx.Types;

public class SynxObject(Dictionary<string, ISynxElement> map) : ISynxElement, IReadOnlyDictionary<string, ISynxElement>
{
    public bool IsNull => false;
    public SynxType Type => SynxType.Object;

    public int Count => map.Count;

    public bool ContainsKey(string key) => map.ContainsKey(key);

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out ISynxElement value) => map.TryGetValue(key, out value);

    public ISynxElement this[string key] => map[key];

    public IEnumerable<string> Keys => map.Keys;
    public IEnumerable<ISynxElement> Values => map.Values;

    public IEnumerator<KeyValuePair<string, ISynxElement>> GetEnumerator() => map.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public string GetString(string key) => getPrimitiveValue<string>(SynxType.String, key);
    public int GetInt(string key) => getPrimitiveValue<int>(SynxType.Int, key);
    public float GetFloat(string key) => getPrimitiveValue<float>(SynxType.Float, key);
    public double GetDouble(string key) => getPrimitiveValue<double>(SynxType.Double, key);
    public long GetLong(string key) => getPrimitiveValue<long>(SynxType.Long, key);
    public bool GetBoolean(string key) => getPrimitiveValue<bool>(SynxType.Boolean, key);

    public void Add(string key, ISynxElement value) => map[key] = value;

    public SynxList GetList(string key)
    {
        if (!ContainsKey(key)) throw new KeyNotFoundException($"Key {key} not found in object");
        var element = this[key];
        return element is not SynxList list ? throw new SynxDecodingException($"Value with key {key} is not a list but is {element.Type}") : list;
    }

    public SynxObject GetObject(string key)
    {
        if (!ContainsKey(key)) throw new KeyNotFoundException($"Key {key} not found in object");
        var element = this[key];
        return element is not SynxObject obj ? throw new SynxDecodingException($"Value with key {key} is not an object but is {element.Type}") : obj;
    }

    private T getPrimitiveValue<T>(SynxType type, string key)
    {
        if (!ContainsKey(key)) throw new KeyNotFoundException($"Key {key} not found in object");
        var element = this[key];
        if (element is not SynxPrimitive primitive) throw new SynxDecodingException($"Value with key {key} is not a primitive but is {element.Type}");
        if (element.Type != type) throw new SynxDecodingException($"Value with key {key} is not of type {type} but is {element.Type}");

        return (T)primitive.Value!;
    }

    public override string ToString()
    {
        var builder = new StringBuilder();
        builder.Append("{");
        foreach (var (index, (key, value)) in map.Index())
        {
            builder.Append($"{key}={value}");
            if (index != map.Count - 1) builder.Append(", ");
        }

        return builder.Append("}").ToString();
    }

    public string EncodeToString() => SynxEncoder.Encode(this);
}
