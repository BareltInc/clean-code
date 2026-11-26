namespace Markdown.Models;

internal sealed class OpenMarker
{
    public Token Token { get; }
    public int TokenIndex { get; }
    public bool HasCrossing { get; set; }

    public OpenMarker(Token token, int tokenIndex)
    {
        Token = token;
        TokenIndex = tokenIndex;
    }
}
