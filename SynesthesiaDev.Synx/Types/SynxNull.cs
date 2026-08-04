// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynesthesiaDev.Synx.Types;

public class SynxNull : ISynxElement
{
    public static readonly SynxNull NULL = new SynxNull();
    public SynxType Type => SynxType.Null;

    public bool IsNull => true;

    public override string ToString() => "SynxNull";
}
