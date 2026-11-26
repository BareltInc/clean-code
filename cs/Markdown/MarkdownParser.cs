using Markdown.Models;
using Markdown.Models.Nodes;

namespace Markdown;

public class MarkdownParser
{
    public DocumentNode Parse(List<Token> tokens, string input)
    {
        var markerPairs = FindMarkerPairs(tokens, input);
        var document = new DocumentNode();
        document.Children.AddRange(BuildNodes(tokens, markerPairs, 0, tokens.Count));
        return document;
    }

    private static Dictionary<int, int> FindMarkerPairs(List<Token> tokens, string input)
    {
        var markerPairs = new Dictionary<int, int>();
        var openMarkers = new Stack<OpenMarker>();
        for (var tokenIndex = 0; tokenIndex < tokens.Count; tokenIndex++)
        {
            if (tokens[tokenIndex].Type != TokenType.Text)
                ProcessMarker(tokens, tokenIndex, input, openMarkers, markerPairs);
        }
        return markerPairs;
    }

    private static void ProcessMarker(List<Token> tokens, int tokenIndex, string input,
        Stack<OpenMarker> openMarkers, Dictionary<int, int> markerPairs)
    {
        var token = tokens[tokenIndex];
        if (openMarkers.TryPeek(out var openingMarker))
        {
            if (openingMarker.Token.Type == token.Type)
            {
                if (CanCloseEmphasis(token, input))
                {
                    openMarkers.Pop();
                    RecordMarkerPair(openingMarker, token, tokenIndex, input, markerPairs);
                }
                return;
            }

            if (token.Type == TokenType.DoubleUnderscore)
            {
                if (openMarkers.Count == 2 && CanCloseEmphasis(token, input))
                    CancelCrossing(openMarkers);
                return;
            }
        }

        if (CanOpenEmphasis(token, input))
            openMarkers.Push(new OpenMarker(token, tokenIndex));
    }

    private static void RecordMarkerPair(OpenMarker openingMarker, Token closingMarker, int closingTokenIndex,
        string input, Dictionary<int, int> markerPairs)
    {
        if (!openingMarker.HasCrossing && !CrossesWords(openingMarker.Token, closingMarker, input))
            markerPairs.Add(openingMarker.TokenIndex, closingTokenIndex);
    }

    private static void CancelCrossing(Stack<OpenMarker> openMarkers)
    {
        var cursiveMarker = openMarkers.Pop();
        openMarkers.Pop();
        cursiveMarker.HasCrossing = true;
        openMarkers.Push(cursiveMarker);
    }

    private static List<Node> BuildNodes(List<Token> tokens, Dictionary<int, int> markerPairs,
        int startTokenIndex, int endTokenIndex)
    {
        var parsedNodes = new List<Node>();
        for (var tokenIndex = startTokenIndex; tokenIndex < endTokenIndex; tokenIndex++)
        {
            if (markerPairs.TryGetValue(tokenIndex, out var closingTokenIndex))
            {
                ContainerNode emphasisNode = tokens[tokenIndex].Type == TokenType.Underscore
                    ? new CursiveNode()
                    : new BoldNode();
                emphasisNode.Children.AddRange(BuildNodes(tokens, markerPairs, tokenIndex + 1, closingTokenIndex));
                parsedNodes.Add(emphasisNode);
                tokenIndex = closingTokenIndex;
            }
            else
                parsedNodes.Add(new TextNode(tokens[tokenIndex].Value));
        }
        return parsedNodes;
    }

    private static bool CanOpenEmphasis(Token token, string input)
    {
        var afterMarkerPosition = token.Position + token.Value.Length;
        if (afterMarkerPosition >= input.Length || char.IsWhiteSpace(input[afterMarkerPosition]) || IsInsideWordWithDigit(token, input))
            return false;
        if (input[afterMarkerPosition] != '_')
            return true;

        return token.Type == TokenType.DoubleUnderscore
            && afterMarkerPosition + 1 < input.Length && input[afterMarkerPosition + 1] != '_'
            && !char.IsWhiteSpace(input[afterMarkerPosition + 1]);
    }

    private static bool CanCloseEmphasis(Token token, string input)
    {
        var beforeMarkerPosition = token.Position - 1;
        if (beforeMarkerPosition < 0 || char.IsWhiteSpace(input[beforeMarkerPosition]) || IsInsideWordWithDigit(token, input))
            return false;

        return token.Type == TokenType.DoubleUnderscore
            || input[beforeMarkerPosition] != '_' || IsEscaped(input, beforeMarkerPosition);
    }

    private static bool IsEscaped(string input, int sourcePosition)
    {
        var backslashCount = 0;
        for (var characterPosition = sourcePosition - 1; characterPosition >= 0 && input[characterPosition] == '\\'; characterPosition--)
            backslashCount++;
        return backslashCount % 2 != 0;
    }

    private static bool IsInsideWordWithDigit(Token token, string input)
    {
        var beforeMarkerPosition = token.Position - 1;
        var afterMarkerPosition = token.Position + token.Value.Length;
        if (beforeMarkerPosition < 0 || afterMarkerPosition >= input.Length)
            return false;

        return char.IsLetterOrDigit(input[beforeMarkerPosition]) && char.IsLetterOrDigit(input[afterMarkerPosition])
            && (char.IsDigit(input[beforeMarkerPosition]) || char.IsDigit(input[afterMarkerPosition]));
    }

    private static bool CrossesWords(Token openingMarker, Token closingMarker, string input)
    {
        var beforeMarkerPosition = openingMarker.Position - 1;
        var afterMarkerPosition = closingMarker.Position + closingMarker.Value.Length;
        if (beforeMarkerPosition < 0 || afterMarkerPosition >= input.Length
            || !char.IsLetterOrDigit(input[beforeMarkerPosition]) || !char.IsLetterOrDigit(input[afterMarkerPosition]))
            return false;

        for (var sourcePosition = openingMarker.Position; sourcePosition < closingMarker.Position; sourcePosition++)
        {
            if (char.IsWhiteSpace(input[sourcePosition]))
                return true;
        }
        return false;
    }
}
