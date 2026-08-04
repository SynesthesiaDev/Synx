// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynesthesiaDev.Synx;

public record SynxToken(SynxTokenType Type, string Text, int Line, int Column)
{
    public static readonly SynxToken EOF = new SynxToken(SynxTokenType.EOF, string.Empty, 0, 0);
}
