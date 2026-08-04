// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynesthesiaDev.Synx;

public enum SynxTokenType
{
    Identifier,
    QuotedString,
    LongString,
    LiteralString,
    Double,
    Float,
    Int,
    Long,
    Equals,
    LeftBrace,
    RightBrace,
    LeftBracket,
    RightBracket,
    Comma,
    True,
    False,
    Null,
    Hex,
    Binary,
    EOF,
    BadCharacter
}
