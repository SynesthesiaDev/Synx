// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynesthesiaDev.Synx.Types;

namespace SynesthesiaDev.Synx;

public static class Extensions
{
    extension(ISynxElement obj)
    {
        public KeyValuePair<string, ISynxElement> WithKey(string identifier) => new KeyValuePair<string, ISynxElement>(identifier, obj);

        public SynxPrimitive Primitive()
        {
            return obj is not SynxPrimitive synx ? throw new InvalidOperationException("Object is not primitive") : synx;
        }

        public SynxList List()
        {
            return obj is not SynxList list ? throw new InvalidOperationException("Object is not primitive") : list;
        }

        public SynxObject Object()
        {
            return obj is not SynxObject synxObject ? throw new InvalidOperationException("Object is not object") : synxObject;
        }
    }

    public static SynxObject ToSynxObject(this string text)
    {
        return SynxDecoder.DecodeFrom(Lexer.From(text, "<inline>"));
    }
}
