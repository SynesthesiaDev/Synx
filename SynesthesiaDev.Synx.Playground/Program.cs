// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Codon.Codec;
using SynesthesiaDev.Synx.Codon;

namespace SynesthesiaDev.Synx.Playground;

internal class Program
{
    public record Person(string Name, double Age, bool Gay, string? FavouriteThing, List<Pet> Pets)
    {
        public static readonly StructCodec<Person> CODEC = StructCodec.For<Person>()
            .Field("Name", Codecs.STRING, p => p.Name)
            .Field("Age", Codecs.DOUBLE, p => p.Age)
            .Field("Gay", Codecs.BOOLEAN, p => p.Gay)
            .Field("FavouriteThing", Codecs.STRING.Optional(), p => p.FavouriteThing.ToOptional())
            .Field("Pets", Pet.CODEC.List(), p => p.Pets)
            .Build((s, d, arg3, arg4, arg5) => new Person(s, d, arg3, arg4.Value, arg5));
    }

    public record Pet(string Name, int Age)
    {
        public static readonly StructCodec<Pet> CODEC = StructCodec.For<Pet>()
            .Field("Name", Codecs.STRING, p => p.Name)
            .Field("Age", Codecs.INT, p => p.Age)
            .Build((s, i) => new Pet(s, i));

    }

    private static void Main(string[] args)
    {
        // var text = File.ReadAllText("../../../../test.synx");
        // var lex = Lexer.From(text, "test.synx");
        // var rootObject = SynxDecoder.DecodeFrom(lex);

        var person = new Person("Maya", 2.5d, true, null, [new Pet("Big one", 1), new Pet("Small one", 0)]);

        var text = Person.CODEC.Encode(SynxTranscoder.INSTANCE, person).Object().EncodeToString();
        Console.WriteLine(text);

        var decoded = Person.CODEC.Decode(SynxTranscoder.INSTANCE, text.ToSynxObject());
        Console.WriteLine(decoded.ToString());
    }
}
