using Markdown.Models;

namespace Markdown;

public class TokenCreator
{
    public List<Token> CreateTokens(string input)
    {
        var tokens = new List<Token>();
        var textFragmentStart = 0;
        for (var sourcePosition = 0; sourcePosition < input.Length; sourcePosition++)
        {
            if (StartsEscapeSequence(input, sourcePosition))
            {
                AddText(tokens, input, textFragmentStart, sourcePosition);
                tokens.Add(new Token(TokenType.Text, input[sourcePosition + 1].ToString(), sourcePosition));
                sourcePosition++;
                textFragmentStart = sourcePosition + 1;
            }
            else if (input[sourcePosition] == '_')
            {
                AddText(tokens, input, textFragmentStart, sourcePosition);
                var consumedLength = ReadUnderscores(tokens, input, sourcePosition);
                // Последний шаг выполнит sourcePosition++ в цикле for.
                sourcePosition += consumedLength - 1;
                textFragmentStart = sourcePosition + 1;
            }
        }

        AddText(tokens, input, textFragmentStart, input.Length);
        return tokens;
    }

    private static void AddText(List<Token> tokens, string input, int startPosition, int endPosition)
    {
        if (endPosition > startPosition)
            tokens.Add(new Token(TokenType.Text, input[startPosition..endPosition], startPosition));
    }

    private static bool StartsEscapeSequence(string input, int sourcePosition)
    {
        return input[sourcePosition] == '\\' && sourcePosition + 1 < input.Length
            && input[sourcePosition + 1] is '_' or '\\' or '#' or '-';
    }

    private static int ReadUnderscores(List<Token> tokens, string input, int sourcePosition)
    {
        if (StartsTripleClosing(input, sourcePosition))
        {
            tokens.Add(new Token(TokenType.Underscore, "_", sourcePosition));
            tokens.Add(new Token(TokenType.DoubleUnderscore, "__", sourcePosition + 1));
            return 3;
        }

        var isDoubleUnderscore = sourcePosition + 1 < input.Length && input[sourcePosition + 1] == '_';
        var tokenType = isDoubleUnderscore ? TokenType.DoubleUnderscore : TokenType.Underscore;
        var markerText = isDoubleUnderscore ? "__" : "_";
        tokens.Add(new Token(tokenType, markerText, sourcePosition));
        return markerText.Length;
    }

    private static bool StartsTripleClosing(string input, int sourcePosition)
    {
        if (sourcePosition == 0 || char.IsWhiteSpace(input[sourcePosition - 1]) || input[sourcePosition - 1] == '_')
            return false;
        if (sourcePosition + 2 >= input.Length)
            return false;
        if (input[sourcePosition + 1] != '_' || input[sourcePosition + 2] != '_')
            return false;

        return sourcePosition + 3 == input.Length || input[sourcePosition + 3] != '_';
    }
}
