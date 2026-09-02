using Codon.Codec.Transcoder;
using Synesthesia.Utils.Extensions;
using SynesthesiaDev.Synx.Exceptions;
using SynesthesiaDev.Synx.Types;

namespace SynesthesiaDev.Synx.Codon;

public class SynxTranscoder : ITranscoder<ISynxElement>
{
    public static readonly SynxTranscoder INSTANCE = new SynxTranscoder();

    private class SynxListBuilder(List<ISynxElement> list) : IListBuilder<ISynxElement>
    {
        public IListBuilder<ISynxElement> Add(ISynxElement value)
        {
            list.Add(value);
            return this;
        }

        public ISynxElement Build()
        {
            return new SynxList(list);
        }
    }

    private class SynxVirtualMapBuilder(Dictionary<string, ISynxElement> map) : IVirtualMapBuilder<ISynxElement>
    {
        public IVirtualMapBuilder<ISynxElement> Put(ISynxElement key, ISynxElement value)
        {
            map[key.Primitive().AsString()] = value;
            return this;
        }

        public IVirtualMapBuilder<ISynxElement> Put(string key, ISynxElement value)
        {
            map[key] = value;
            return this;
        }

        public ISynxElement Build() => new SynxObject(map);
    }

    private class SynxVirtualMap(SynxObject synxObject) : IVirtualMap<ISynxElement>
    {
        public List<string> GetKeys() => [.. synxObject.Keys];

        public bool HasValue(string key) => synxObject.ContainsKey(key);

        public ISynxElement GetValue(string key) => synxObject[key];
    }

    public ISynxElement EncodeNull() => SynxNull.NULL;

    public ISynxElement EncodeBool(bool value) => SynxPrimitive.From(value);

    public bool DecodeBool(ISynxElement value) => value.Primitive().AsBool();

    public ISynxElement EncodeByte(byte value) => SynxPrimitive.From((int)value);

    public byte DecodeByte(ISynxElement value) => value.Primitive().AsInt().ToByte();

    public ISynxElement EncodeShort(short value) => SynxPrimitive.From((int)value);

    public short DecodeShort(ISynxElement value) => value.Primitive().AsInt().ToShort();

    public ISynxElement EncodeInt(int value) => SynxPrimitive.From(value);

    public int DecodeInt(ISynxElement value) => value.Primitive().AsInt();

    public ISynxElement EncodeLong(long value) => SynxPrimitive.From(value);

    public long DecodeLong(ISynxElement value) => value.Primitive().AsLong();

    public ISynxElement EncodeFloat(float value) => SynxPrimitive.From(value);

    public float DecodeFloat(ISynxElement value) => value.Primitive().AsFloat();

    public ISynxElement EncodeDouble(double value) => SynxPrimitive.From(value);

    public double DecodeDouble(ISynxElement value) => value.Primitive().AsDouble();

    public ISynxElement EncodeString(string value) => SynxPrimitive.From(value);

    public string DecodeString(ISynxElement value) => value.Primitive().AsString();

    public IListBuilder<ISynxElement> EncodeList(int size) => new SynxListBuilder(new List<ISynxElement>(size));

    public List<ISynxElement> DecodeList(ISynxElement value) => value.List().List.ToList();

    public IVirtualMapBuilder<ISynxElement> EncodeMap() => new SynxVirtualMapBuilder(new Dictionary<string, ISynxElement>());

    public IVirtualMap<ISynxElement> DecodeMap(ISynxElement value) => new SynxVirtualMap(value.Object());

    public ISynxElement DecodeObjectFromString(string body)
    {
        return body.ToSynxObject();
    }

    public string EncodeObjectToString(ISynxElement value)
    {
        return value is not SynxObject ? throw new SynxEncodingException("Can only encode Synx Objects") : value.Object().EncodeToString();
    }
}
