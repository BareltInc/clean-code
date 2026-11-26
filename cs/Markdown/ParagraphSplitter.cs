namespace Markdown;

public class ParagraphSplitter
{
    public List<(string Content, bool IsSeparator)> Split(string input)
    {
        var documentParts = new List<(string Content, bool IsSeparator)>();
        var paragraphStart = 0;
        var scanPosition = 0;
        while (scanPosition < input.Length)
        {
            var newlineLength = GetNewlineLength(input, scanPosition);
            if (newlineLength == 0)
            {
                scanPosition++;
                continue;
            }

            var firstNewlineEnd = scanPosition + newlineLength;
            var separatorEnd = SkipBlankLines(input, firstNewlineEnd);
            if (separatorEnd > firstNewlineEnd)
            {
                documentParts.Add((input[paragraphStart..scanPosition], false));
                documentParts.Add((input[scanPosition..separatorEnd], true));
                paragraphStart = separatorEnd;
            }

            scanPosition = separatorEnd;
        }

        documentParts.Add((input[paragraphStart..], false));
        return documentParts;
    }

    private static int SkipBlankLines(string input, int lineStart)
    {
        while (lineStart < input.Length)
        {
            var contentPosition = lineStart;
            while (contentPosition < input.Length && input[contentPosition] is ' ' or '\t')
                contentPosition++;

            var newlineLength = GetNewlineLength(input, contentPosition);
            if (newlineLength == 0)
                break;

            lineStart = contentPosition + newlineLength;
        }
        return lineStart;
    }

    private static int GetNewlineLength(string input, int sourcePosition)
    {
        if (sourcePosition >= input.Length)
            return 0;
        if (input[sourcePosition] == '\n')
            return 1;
        if (input[sourcePosition] != '\r')
            return 0;
        if (sourcePosition + 1 < input.Length && input[sourcePosition + 1] == '\n')
            return 2;

        return 1;
    }
}
