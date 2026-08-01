using System.Text;

namespace SYML;

public class Lexer(string source, string file)
{
    private int pos = 0;
    private int line = 1;
    private int col = 1;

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

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();

        int startLine = line, startCol = col;
        char c = Current;

        Token token = c switch
        {
            '{' => singleCharToken(TokenType.LeftBrace),
            '}' => singleCharToken(TokenType.RightBrace),
            '[' => singleCharToken(TokenType.LeftBracket),
            ']' => singleCharToken(TokenType.RightBracket),
            ',' => singleCharToken(TokenType.Comma),
            '=' => singleCharToken(TokenType.Equals),
            '\'' =>  readLiteralString(),
            _ when char.IsLetter(c) || c == '_' => readIdentifierOrKeyword()
        };

        tokens.Add(token with { Column = col, Line = line });

        return tokens;
    }

    private Token readNumber()
    {
        var start = pos;
        var hasDecimal = false;
        while (char.IsDigit(Current)) Advance();

        if (Current == '.')
        {
            Advance();
            hasDecimal = true;
            while (char.IsDigit(Current)) Advance();
        }

        var type = Current switch
        {
            'l' or 'L' => TokenType.Long,
            'f' or 'F' => TokenType.Float,
            'd' or 'D' => TokenType.Double,
            '\n' when hasDecimal => TokenType.Double,
            '\n' => TokenType.Int,
            _ => throw new ArgumentOutOfRangeException()
        };

        return new Token(type, source[start..pos], line, col);
    }

    private Token readLiteralString()
    {
        Advance();
        var sb = new StringBuilder();

        while (true)
        {
            if (atEnd) throw new Exception($"Unterminated literal string starting at line {line}");
            if (Current == '\'') { Advance(); break; }
            sb.Append(Advance());
        }

        return new Token(TokenType.LiteralString, sb.ToString(), line, col);
    }


    private Token readBasicString()
    {
        Advance();
        var sb = new StringBuilder();

        while (true)
        {
            if (atEnd) throw new Exception($"Unterminated string starting at line {line}");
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

        return new Token(TokenType.QuotedString, sb.ToString(), line, col);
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
            _ => throw new Exception($"Unknown escape sequence '\\{c}' at line {line}")
        };
    }


    private Token readIdentifierOrKeyword()
    {
        int start = pos;
        while (!atEnd && (char.IsLetterOrDigit(Current) || Current == '_')) Advance();
        var text = source[start..pos];

        return text switch
        {
            "true" => new Token(TokenType.True, text, line, col),
            "false" => new Token(TokenType.False, text, line, col),
            "null" => new Token(TokenType.Null, text, line, col),
            _ => new Token(TokenType.Identifier, text, line, col)
        };
    }


    private Token singleCharToken(TokenType type)
    {
        var text = Advance().ToString();
        return new Token(type, text, line, col);
    }
}
