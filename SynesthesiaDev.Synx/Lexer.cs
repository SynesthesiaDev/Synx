using System.Text;

namespace SynesthesiaDev.Synx;

public class Lexer(string source, string file)
{
    private int pos;
    private int line = 1;
    private int col = 1;


    public static List<SynxToken> From(string source, string file)
    {
        var lexer = new Lexer(source, file);
        return lexer.Tokenize();
    }

    private bool atEnd => pos >= source.Length;

    public char Current => pos < source.Length ? source[pos] : '\0';

    public char Peek(int offset = 1) =>
        pos + offset < source.Length
            ? source[pos + offset]
            : '\0';

    public char Advance()
    {
        char c = Current;
        pos++;
        if (c == '\n')
        {
            line++;
            col = 1;
        }
        else col++;

        return c;
    }

    public List<SynxToken> Tokenize()
    {
        var tokens = new List<SynxToken>();

        while (true)
        {
            skipWhitespaceAndComments();
            int startLine = line, startCol = col;
            char c = Current;

            if (atEnd)
            {
                tokens.Add(new SynxToken(SynxTokenType.EOF, string.Empty, line, col));
                break;
            }

            SynxToken synxToken = c switch
            {
                '{' => singleCharToken(SynxTokenType.LeftBrace),
                '}' => singleCharToken(SynxTokenType.RightBrace),
                '[' => singleCharToken(SynxTokenType.LeftBracket),
                ']' => singleCharToken(SynxTokenType.RightBracket),
                ',' => singleCharToken(SynxTokenType.Comma),
                '=' => singleCharToken(SynxTokenType.Equals),
                '\'' => readLiteralString(),
                '\"' when Peek() == '\"' && Peek(2) == '\"' => readLongString(),
                '\"' => readBasicString(),
                _ when char.IsLetter(c) || c == '_' => readIdentifierOrKeyword(),
                _ when char.IsDigit(c) => readNumber(),
                _ => badCharacter(c)
            };

            tokens.Add(synxToken with { Column = startCol, Line = startLine });
        }

        return tokens;
    }

    private SynxToken badCharacter(char c)
    {
        Advance();
        return new SynxToken(SynxTokenType.BadCharacter, c.ToString(), line, col);
    }

    private void skipWhitespaceAndComments()
    {
        while (!atEnd)
        {
            if (char.IsWhiteSpace(Current))
            {
                Advance();
            }
            else if (Current == '/' && Peek() == '/')
            {
                while (!atEnd && Current != '\n') Advance();
            }
            else
            {
                break;
            }
        }
    }


    private SynxToken readLongString()
    {
        var startLine = line;
        var startColumn = col;
        Advance();
        Advance();
        Advance();
        var sb = new StringBuilder();

        while (true)
        {
            if (atEnd) throw new Exceptions.SynxDecodingException($"Unterminated long string starting at line {startLine}, col {startColumn}");
            if (Current == '"' && Peek() == '"' && Peek(2) == '"')
            {
                Advance();
                Advance();
                Advance();
                break;
            }

            sb.Append(Advance());
        }

        return new SynxToken(SynxTokenType.LongString, sb.ToString(), line, col);
    }

    private static bool isHexDigit(char c) => char.IsDigit(c) || c is >= 'a' and <= 'f' || c is >= 'A' and <= 'F';


    private SynxToken readNumber()
    {
        var start = pos;
        var hasDecimal = false;

        if (Current == '0' && (Peek() == 'x' || Peek() == 'X'))
        {
            Advance(); Advance();
            while (isHexDigit(Current) || Current == '_') Advance();
            return new SynxToken(SynxTokenType.Hex, source[start..pos].Replace("_", ""), line, col);
        }

        if (Current == '0' && (Peek() == 'b' || Peek() == 'B'))
        {
            Advance(); Advance();
            while (Current is '0' or '1' or '_') Advance();
            return new SynxToken(SynxTokenType.Binary, source[start..pos].Replace("_", ""), line, col);
        }

        advanceUntilNonDigitOrDelimiter();

        if (Current == '.' && char.IsDigit(Peek()))
        {
            Advance();
            hasDecimal = true;
            advanceUntilNonDigitOrDelimiter();
        }

        SynxTokenType type;
        if (Current is 'l' or 'L') { type = SynxTokenType.Long; Advance(); }
        else if (Current is 'f' or 'F') { type = SynxTokenType.Float; Advance(); }
        else if (Current is 'd' or 'D') { type = SynxTokenType.Double; Advance(); }
        else type = hasDecimal ? SynxTokenType.Double : SynxTokenType.Int;

        return new SynxToken(type, source[start..pos].Replace("_", ""), line, col);
    }

    private void advanceUntilNonDigitOrDelimiter()
    {
        while (char.IsDigit(Current) || Current == '_') Advance();
    }

    private SynxToken readLiteralString()
    {
        var startLine = line;
        var startColumn = col;
        Advance();
        var sb = new StringBuilder();

        while (true)
        {
            if (atEnd) throw new Exceptions.SynxDecodingException($"Unterminated literal string starting at line {startLine}, col {startColumn}");
            if (Current == '\'')
            {
                Advance();
                break;
            }

            sb.Append(Advance());
        }

        return new SynxToken(SynxTokenType.LiteralString, sb.ToString(), line, col);
    }


    private SynxToken readBasicString()
    {
        var startLine = line;
        var startColumn = col;
        Advance();
        var sb = new StringBuilder();

        while (true)
        {
            if (atEnd) throw new Exceptions.SynxDecodingException($"Unterminated string starting at line {startLine}, col {startColumn}");
            if (Current == '"')
            {
                Advance();
                break;
            }

            if (Current == '\\')
            {
                Advance();
                sb.Append(readEscapeSequence());
            }
            else
            {
                sb.Append(Advance());
            }
        }

        return new SynxToken(SynxTokenType.QuotedString, sb.ToString(), line, col);
    }



    private char readEscapeSequence()
    {
        char c = Advance();
        return c switch
        {
            'n' => '\n',
            't' => '\t',
            '"' => '"',
            '\\' => '\\',
            _ => throw new Exceptions.SynxDecodingException($"Unknown escape sequence '\\{c}' at line {line}, col {col}")
        };
    }

    private SynxToken readIdentifierOrKeyword()
    {
        int start = pos;
        while (!atEnd && (char.IsLetterOrDigit(Current) || Current == '_')) Advance();
        var text = source[start..pos];

        return text switch
        {
            "true" => new SynxToken(SynxTokenType.True, text, line, col),
            "false" => new SynxToken(SynxTokenType.False, text, line, col),
            "null" => new SynxToken(SynxTokenType.Null, text, line, col),
            _ => new SynxToken(SynxTokenType.Identifier, text, line, col)
        };
    }

    private SynxToken singleCharToken(SynxTokenType type)
    {
        var text = Advance().ToString();
        return new SynxToken(type, text, line, col);
    }
}
