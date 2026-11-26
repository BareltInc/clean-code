using System.Net;
using System.Text;
using Markdown.Models.Nodes;

namespace Markdown;

public class HtmlRenderer
{
    public string Render(DocumentNode document)
    {
        var htmlOutput = new StringBuilder();
        RenderNodes(document.Children, htmlOutput);
        return htmlOutput.ToString();
    }

    private static void RenderNodes(IEnumerable<Node> nodes, StringBuilder htmlOutput)
    {
        foreach (var node in nodes)
            RenderNode(node, htmlOutput);
    }

    private static void RenderNode(Node node, StringBuilder htmlOutput)
    {
        switch (node)
        {
            case TextNode textNode:
                htmlOutput.Append(WebUtility.HtmlEncode(textNode.Content));
                break;
            case ParagraphNode paragraphNode:
                RenderNodes(paragraphNode.Children, htmlOutput);
                break;
            case HeadingNode headingNode:
                RenderContainer(headingNode, "h1", htmlOutput);
                break;
            case CursiveNode cursiveNode:
                RenderContainer(cursiveNode, "em", htmlOutput);
                break;
            case BoldNode boldNode:
                RenderContainer(boldNode, "strong", htmlOutput);
                break;
            case ListNode listNode:
                RenderContainer(listNode, "ul", htmlOutput);
                break;
            case ListItemNode listItemNode:
                RenderContainer(listItemNode, "li", htmlOutput);
                break;
        }
    }

    private static void RenderContainer(ContainerNode containerNode, string tagName, StringBuilder htmlOutput)
    {
        htmlOutput.Append('<').Append(tagName).Append('>');
        RenderNodes(containerNode.Children, htmlOutput);
        htmlOutput.Append("</").Append(tagName).Append('>');
    }
}
