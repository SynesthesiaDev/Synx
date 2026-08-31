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
            return obj as SynxPrimitive ?? throw new InvalidOperationException("Object is not primitive");
        }

        public SynxList List()
        {
            return obj as SynxList ?? throw new InvalidOperationException("Object is not primitive");
        }

        public SynxObject Object()
        {
            return obj as SynxObject ?? throw new InvalidOperationException("Object is not object");
        }
    }

    public static SynxObject ToSynxObject(this string text)
    {
        return SynxDecoder.DecodeFrom(Lexer.From(text, "<inline>"));
    }
}
