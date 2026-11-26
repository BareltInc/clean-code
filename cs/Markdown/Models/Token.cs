namespace Markdown.Models;

public class Token
{
    public TokenType Type { get; }
    public string Value { get; }
    public int Position { get; }

    public Token(TokenType tokenType, string tokenValue, int sourcePosition)
    {
        Type = tokenType;
        Value = tokenValue;
        Position = sourcePosition;
    }
}
