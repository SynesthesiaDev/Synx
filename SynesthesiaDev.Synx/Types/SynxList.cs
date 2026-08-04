// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections;
using Synesthesia.Utils.Extensions;
using SynesthesiaDev.Synx.Exceptions;

namespace SynesthesiaDev.Synx.Types;

public record SynxList(IList<ISynxElement> List) : ISynxElement, IReadOnlyList<ISynxElement>
{
    public bool IsNull => false;
    public SynxType Type => SynxType.List;

    public IEnumerator<ISynxElement> GetEnumerator() => List.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => List.ToListString();
    public int Count => List.Count;

    public ISynxElement this[int index] => List[index];

    public bool IsEmpty => List.Count == 0;
    public bool IsNotEmpty => !IsEmpty;

    public List<string> AsStringList() => asListOfPrimitive<string>(SynxType.String);
    public List<int> AsIntList() => asListOfPrimitive<int>(SynxType.Int);
    public List<double> AsDoubleList() => asListOfPrimitive<double>(SynxType.Double);
    public List<float> AsFloatList() => asListOfPrimitive<float>(SynxType.Float);
    public List<long> AsLongList() => asListOfPrimitive<long>(SynxType.Long);
    public List<bool> AsBooleanList() => asListOfPrimitive<bool>(SynxType.Boolean);

    public List<SynxList> AsListList()
    {
        var list = new List<SynxList>();
        foreach (var element in List)
        {
            if (element is not SynxList synxList)
                throw new SynxDecodingException($"List contains element that is not a list but is {element.Type}");

            if (synxList.Type != SynxType.List)
                throw new SynxDecodingException($"List contains element that is not List but is {element.Type}");

            list.Add(synxList);
        }

        return list;
    }

    public List<SynxObject> AsObjectList()
    {
        var list = new List<SynxObject>();
        foreach (var element in List)
        {
            if (element is not SynxObject synxObject)
                throw new SynxDecodingException($"List contains element that is not an object but is {element.Type}");

            if (synxObject.Type != SynxType.Object)
                throw new SynxDecodingException($"List contains element that is not Object but is {element.Type}");

            list.Add(synxObject);
        }

        return list;
    }

    private List<T> asListOfPrimitive<T>(SynxType type)
    {
        var list = new List<T>();
        foreach (var element in List)
        {
            if (element is not SynxPrimitive primitive)
                throw new SynxDecodingException($"List contains element that is not a primitive but is {element.Type}");

            if (primitive.Type != type)
                throw new SynxDecodingException($"List contains element that is not {type} but is {element.Type}");

            list.Add((T)primitive.Value!);
        }

        return list;
    }
}
