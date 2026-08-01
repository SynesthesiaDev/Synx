// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SYML;

public enum TokenType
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
    Datetime,
    EOF
}
