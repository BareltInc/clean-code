namespace Markdown;

public class Md
{
    public string Render(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var document = new DocumentParser().Parse(input);
        return new HtmlRenderer().Render(document);
    }
}
