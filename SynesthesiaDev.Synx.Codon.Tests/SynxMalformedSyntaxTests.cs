using SynesthesiaDev.Synx.Exceptions;

namespace SynesthesiaDev.Synx.Codon.Tests;

public class SynxMalformedSyntaxTests
{
    [TestCase("answer 42", "Expected Equals")]
    [TestCase("answer = [1 2]", "Expected Comma")]
    [TestCase("answer = {", "Expected Identifier")]
    [TestCase("answer = [1,", "Unknown token EOF")]
    [TestCase("answer = @", "Unknown token BadCharacter")]
    public void Decoder_RejectsMalformedDocument(string source, string expectedMessage)
    {
        var exception = Assert.Throws<SynxDecodingException>(() => source.ToSynxObject());

        Assert.That(exception!.Message, Does.Contain(expectedMessage));
    }

    [TestCase("answer = \"unterminated", "Unterminated string")]
    [TestCase("answer = 'unterminated", "Unterminated literal string")]
    [TestCase("answer = \"\"\"unterminated", "Unterminated long string")]
    [TestCase("answer = \"bad\\q\"", "Unknown escape sequence")]
    public void Lexer_RejectsMalformedStrings(string source, string expectedMessage)
    {
        var exception = Assert.Throws<SynxDecodingException>(() => Lexer.From(source, "test.synx"));

        Assert.That(exception!.Message, Does.Contain(expectedMessage));
    }
}
