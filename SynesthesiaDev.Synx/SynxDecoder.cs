// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Utils.Extensions;
using SynesthesiaDev.Synx.Exceptions;
using SynesthesiaDev.Synx.Types;

namespace SynesthesiaDev.Synx;

public class SynxDecoder(List<SynxToken> tokens)
{
    private int pos;

    public SynxToken Current => pos < tokens.Count ? tokens[pos] : SynxToken.EOF;

    public SynxToken Peek(int offset = 1) =>
        pos + offset < tokens.Count
            ? tokens[pos + offset]
            : SynxToken.EOF;


    public SynxToken Advance()
    {
        var curr = Current;
        pos++;
        return curr;
    }

    public SynxToken Expect(SynxTokenType type)
    {
        if (Current.Type != type)
            throw new SynxDecodingException($"Expected {type} but got {Current.Type} at line {Current.Line}, col {Current.Column}");
        return Advance();
    }

    public static SynxObject DecodeFrom(List<SynxToken> tokens)
    {
        var decoder = new SynxDecoder(tokens);
        return decoder.Decode();
    }

    public SynxObject Decode()
    {
        var root = new List<KeyValuePair<string, ISynxElement>>();

        while (true)
        {
            if (Current.Type == SynxTokenType.EOF)
            {
                break;
            }

            var pair = DecodeKeyValuePair();
            root.Add(pair);
        }

        return new SynxObject(root.ToDictionary());
    }

    public ISynxElement ReturnAndAdvance(ISynxElement val)
    {
        Advance();
        return val;
    }

    public KeyValuePair<string, ISynxElement> DecodeKeyValuePair()
    {
        var key = Expect(SynxTokenType.Identifier).Text;
        Expect(SynxTokenType.Equals);
        ISynxElement value = DecodeValue();

        return value.WithKey(key);
    }

    public ISynxElement DecodeValue()
    {
        return Current.Type switch
        {
            SynxTokenType.QuotedString or SynxTokenType.LiteralString or SynxTokenType.LongString => DecodeString(),
            SynxTokenType.Int or SynxTokenType.Float or SynxTokenType.Double or SynxTokenType.Long or SynxTokenType.Hex or SynxTokenType.Binary => DecodeNumber(),
            SynxTokenType.Null => ReturnAndAdvance(SynxNull.NULL),
            SynxTokenType.True or SynxTokenType.False => ReturnAndAdvance(new SynxPrimitive(SynxType.Boolean, Current.Text.ToBoolean())),
            SynxTokenType.LeftBracket => DecodeList(),
            SynxTokenType.LeftBrace => DecodeObject(),

            _ => throw new SynxDecodingException($"Unknown token {Current.Type} ({Current.Text}) at line {Current.Line}, col {Current.Column}")
        };
    }

    public ISynxElement DecodeObject()
    {
        Expect(SynxTokenType.LeftBrace);
        var fields = new List<KeyValuePair<string, ISynxElement>>();

        while (Current.Type != SynxTokenType.RightBrace)
        {
            fields.Add(DecodeKeyValuePair());
        }

        // Consume }
        Advance();

        return new SynxObject(fields.ToDictionary());
    }

    public ISynxElement DecodeList()
    {
        var list = new List<ISynxElement>();

        // Consume [
        Advance();

        while (true)
        {
            var isClosing = Current.Type == SynxTokenType.RightBracket;
            var isFirst = list.IsEmpty();

            if (isClosing)
            {
                // Consume ]
                Advance();
                break;
            }

            if (!isFirst)
            {
                Expect(SynxTokenType.Comma);
            }

            var read = DecodeValue();
            list.Add(read);
        }

        return new SynxList(list);
    }

    public ISynxElement DecodeString()
    {
        var token = Advance();
        return new SynxPrimitive(SynxType.String, token.Text);
    }

    public ISynxElement DecodeNumber()
    {
        var token = Advance();

        var text = token.Text.ToLowerInvariant();

        if (token.Type == SynxTokenType.Double && !text.Contains('.'))
        {
            if (text.Contains('d')) text = text.RemoveSuffix("d");
            text = $"{text}.0d";
        }

        return token.Type switch
        {
            SynxTokenType.Int => new SynxPrimitive(SynxType.Int, int.Parse(text)),
            SynxTokenType.Double => new SynxPrimitive(SynxType.Double, double.Parse(text.RemoveSuffix("d"))),
            SynxTokenType.Float => new SynxPrimitive(SynxType.Float, float.Parse(text.RemoveSuffix("f"))),
            SynxTokenType.Long => new SynxPrimitive(SynxType.Long, long.Parse(text.RemoveSuffix("l"))),
            _ => throw new SynxDecodingException("token not a number")
        };
    }
}
