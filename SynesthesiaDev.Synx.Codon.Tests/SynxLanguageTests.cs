using SynesthesiaDev.Synx.Types;

namespace SynesthesiaDev.Synx.Codon.Tests;

public class SynxLanguageTests
{
    [Test]
    public void SampleDocument_DecodesEverySupportedPrimitiveType()
    {
        var document = decodeSample();

        Assert.Multiple(() =>
        {
            Assert.That(document.GetString("Test"), Is.EqualTo("testing testing"));
            Assert.That(document.GetDouble("Double"), Is.EqualTo(5.4d));
            Assert.That(document.GetInt("Int"), Is.EqualTo(727));
            Assert.That(document.GetLong("Long"), Is.EqualTo(long.MaxValue));
            Assert.That(document.GetFloat("Float"), Is.EqualTo(6.7f));
            Assert.That(document.GetBoolean("Booleaning"), Is.True);
        });
    }

    [Test]
    public void SampleDocument_DecodesListsIncludingNestedAndHeterogeneousValues()
    {
        var document = decodeSample();

        Assert.Multiple(() =>
        {
            Assert.That(document.GetList("EmptyList"), Is.Empty);
            Assert.That(document.GetList("Homogeneous").AsStringList(), Is.EqualTo(new[] { "im", "so", "very", "gay" }));
        });

        var values = document.GetList("Heterogeneous");
        Assert.Multiple(() =>
        {
            Assert.That(values.Count, Is.EqualTo(5));
            Assert.That(((SynxPrimitive)values[0]).AsFloat(), Is.EqualTo(6.7f));
            Assert.That(((SynxObject)values[1]).GetString("Yeah"), Is.EqualTo("very strong type yep.."));
            Assert.That(((SynxPrimitive)values[2]).AsInt(), Is.EqualTo(727));
            Assert.That(((SynxPrimitive)((SynxList)values[3])[0]).AsString(), Is.EqualTo("When would you even use this"));
            Assert.That(((SynxPrimitive)((SynxList)values[3])[1]).AsBool(), Is.False);
            Assert.That(values[4], Is.TypeOf<SynxNull>());
        });
    }

    [Test]
    public void SampleDocument_DecodesNestedObjectsAndIgnoresComments()
    {
        var document = decodeSample();

        var nested = document.GetObject("Object")
            .GetObject("Bravo")
            .GetObject("ObjectInObject");

        Assert.Multiple(() =>
        {
            Assert.That(document.GetObject("Object").GetBoolean("Objecting"), Is.True);
            Assert.That(document.GetObject("Object").GetObject("Alpha")["NullableMuch"], Is.TypeOf<SynxNull>());
            Assert.That(nested.GetString("Woah"), Is.EqualTo("yes"));
        });
    }

    [Test]
    public void EncodeThenDecode_PreservesDocumentValues()
    {
        var original = decodeSample();

        var decoded = SynxEncoder.Encode(original).ToSynxObject();

        Assert.Multiple(() =>
        {
            Assert.That(decoded.GetString("Test"), Is.EqualTo(original.GetString("Test")));
            Assert.That(decoded.GetLong("Long"), Is.EqualTo(long.MaxValue));
            Assert.That(decoded.GetList("Homogeneous").AsStringList(), Is.EqualTo(original.GetList("Homogeneous").AsStringList()));
            Assert.That(decoded.GetObject("Object").GetObject("Bravo").GetObject("ObjectInObject").GetString("Woah"), Is.EqualTo("yes"));
        });
    }

    private static SynxObject decodeSample()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "test.synx");
        return File.ReadAllText(path).ToSynxObject();
    }


    [Test]
    public void ParsesDoubleCorrectly()
    {
        var obj = "Double = 0d".ToSynxObject();
        Assert.That(obj.GetDouble("Double"), Is.EqualTo(0.0));
    }
}
