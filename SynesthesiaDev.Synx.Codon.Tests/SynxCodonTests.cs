using Codon.Codec;
using SynesthesiaDev.Synx.Types;

namespace SynesthesiaDev.Synx.Codon.Tests;

public class SynxCodonTests
{
    [Test]
    public void EnumCodec_EncodesAndDecodesEnumName()
    {
        var codec = Codecs.Enum<LogLevel>();

        var encoded = codec.Encode(SynxTranscoder.INSTANCE, LogLevel.Warning);
        var decoded = codec.Decode(SynxTranscoder.INSTANCE, encoded);

        Assert.Multiple(() =>
        {
            Assert.That(encoded, Is.TypeOf<SynxPrimitive>());
            Assert.That(((SynxPrimitive)encoded).AsString(), Is.EqualTo("Warning"));
            Assert.That(decoded, Is.EqualTo(LogLevel.Warning));
        });
    }

    [Test]
    public void EnumCodec_RejectsUnknownEnumName()
    {
        var codec = Codecs.Enum<LogLevel>();
        var input = "level = \"Loud\"".ToSynxObject()["level"];

        var exception = Assert.Throws<ArgumentException>(
            () => codec.Decode(SynxTranscoder.INSTANCE, input));

        Assert.That(exception!.Message, Does.Contain("Loud"));
    }

    private enum LogLevel
    {
        Trace,
        Warning,
        Error
    }
}
