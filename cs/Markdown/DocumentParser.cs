using Markdown.Models.Nodes;

namespace Markdown;

public class DocumentParser
{
    public DocumentNode Parse(string input)
    {
        var document = new DocumentNode();
        foreach (var documentPart in new ParagraphSplitter().Split(input))
        {
            if (documentPart.IsSeparator)
                document.Children.Add(new TextNode(documentPart.Content));
            else
                document.Children.Add(ParseParagraphBlock(documentPart.Content));
        }
        return document;
    }

    private static ContainerNode ParseParagraphBlock(string paragraphText)
    {
        if (paragraphText.StartsWith("# ", StringComparison.Ordinal))
        {
            var headingNode = new HeadingNode();
            headingNode.Children.AddRange(ParseInlineContent(paragraphText[2..]));
            return headingNode;
        }

        var paragraphLines = paragraphText.Split(
            new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
        if (paragraphLines.Length > 0
            && paragraphLines.All(lineText => lineText.StartsWith("- ", StringComparison.Ordinal)))
            return ParseBulletList(paragraphLines);

        var paragraphNode = new ParagraphNode();
        paragraphNode.Children.AddRange(ParseInlineContent(paragraphText));
        return paragraphNode;
    }

    private static ListNode ParseBulletList(string[] listLines)
    {
        var bulletList = new ListNode();
        foreach (var listLine in listLines)
        {
            var listItem = new ListItemNode();
            listItem.Children.AddRange(ParseInlineContent(listLine[2..]));
            bulletList.Children.Add(listItem);
        }
        return bulletList;
    }

    private static List<Node> ParseInlineContent(string inlineText)
    {
        var tokens = new TokenCreator().CreateTokens(inlineText);
        return new MarkdownParser().Parse(tokens, inlineText).Children;
    }
}
