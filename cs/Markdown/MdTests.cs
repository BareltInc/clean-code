using System.Diagnostics;
using NUnit.Framework;

namespace Markdown;

[TestFixture]
public class MdTests
{
    [TestCase("", "")]
    [TestCase("Hello World", "Hello World")]
    [TestCase("_Hello_", "<em>Hello</em>")]
    [TestCase("Say _Hello_!", "Say <em>Hello</em>!")]
    [TestCase("_Hello_ _World_", "<em>Hello</em> <em>World</em>")]
    [TestCase("Hello_", "Hello_")]
    [TestCase("_Hello", "_Hello")]
    [TestCase("__", "__")]
    [TestCase("____", "____")]
    [TestCase("_ Hello_", "_ Hello_")]
    [TestCase("_Hello _", "_Hello _")]
    [TestCase("_Hello world_", "<em>Hello world</em>")]
    [TestCase("_Hello _world_", "<em>Hello _world</em>")]
    [TestCase(@"\_Hello\_", "_Hello_")]
    [TestCase(@"Hello\_", "Hello_")]
    [TestCase(@"Hello\", @"Hello\")]
    [TestCase(@"сим\вол", @"сим\вол")]
    [TestCase(@"\\_Hello_", @"\<em>Hello</em>")]
    [TestCase(@"_a\__", "<em>a_</em>")]
    [TestCase("__Hello__", "<strong>Hello</strong>")]
    [TestCase("Say __Hello__!", "Say <strong>Hello</strong>!")]
    [TestCase("__Hello__ __World__", "<strong>Hello</strong> <strong>World</strong>")]
    [TestCase("__Hello", "__Hello")]
    [TestCase("__ Hello__", "__ Hello__")]
    [TestCase("__Hello __", "__Hello __")]
    [TestCase(@"__Hello \_world\___", "<strong>Hello _world_</strong>")]
    [TestCase("__Hello _world_!__", "<strong>Hello <em>world</em>!</strong>")]
    [TestCase("_Hello __world__!_", "<em>Hello __world__!</em>")]
    [TestCase("__Hello _world__", "__Hello _world__")]
    [TestCase("__Hello _world__!_", "__Hello _world__!_")]
    [TestCase("__Непарные_", "__Непарные_")]
    [TestCase("__пересечения _двойных__ и одинарных_", "__пересечения _двойных__ и одинарных_")]
    [TestCase("___Hello___", "<strong><em>Hello</em></strong>")]
    [TestCase("__Hello _world___", "<strong>Hello <em>world</em></strong>")]
    [TestCase("__a _b___ _next_", "<strong>a <em>b</em></strong> <em>next</em>")]
    [TestCase("__a _b__ c_ _next_", "__a _b__ c_ <em>next</em>")]
    [TestCase("цифрами_12_3", "цифрами_12_3")]
    [TestCase("_нач_ало", "<em>нач</em>ало")]
    [TestCase("сер_еди_на", "сер<em>еди</em>на")]
    [TestCase("кон_це._", "кон<em>це.</em>")]
    [TestCase("ра_зных сл_овах", "ра_зных сл_овах")]
    [TestCase("ра__зных сл__овах", "ра__зных сл__овах")]
    public void Render_FollowsEmphasisRules(string input, string expected)
    {
        Assert.That(new Md().Render(input), Is.EqualTo(expected));
    }

    [TestCase("- one", "<ul><li>one</li></ul>")]
    [TestCase("- one\n- two", "<ul><li>one</li><li>two</li></ul>")]
    [TestCase("- one\r\n- two", "<ul><li>one</li><li>two</li></ul>")]
    [TestCase("- one\r- two", "<ul><li>one</li><li>two</li></ul>")]
    [TestCase("- one\n", "<ul><li>one</li></ul>")]
    [TestCase("- ", "<ul><li></li></ul>")]
    [TestCase("- _one_\n- __two _three_!__", "<ul><li><em>one</em></li><li><strong>two <em>three</em>!</strong></li></ul>")]
    [TestCase("- _one\n- two_", "<ul><li>_one</li><li>two_</li></ul>")]
    [TestCase("- one\n\n- two", "<ul><li>one</li></ul>\n\n<ul><li>two</li></ul>")]
    [TestCase("text\n\n- one", "text\n\n<ul><li>one</li></ul>")]
    [TestCase("# Title\n\n- one", "<h1>Title</h1>\n\n<ul><li>one</li></ul>")]
    [TestCase("- one\nordinary text", "- one\nordinary text")]
    [TestCase(" - one", " - one")]
    [TestCase("-one", "-one")]
    [TestCase(@"\- one", "- one")]
    [TestCase(@"- \_one\_", "<ul><li>_one_</li></ul>")]
    [TestCase("- <a>&", "<ul><li>&lt;a&gt;&amp;</li></ul>")]
    [TestCase("[site](/home)", "[site](/home)")]
    public void Render_FollowsListRules(string input, string expected)
    {
        Assert.That(new Md().Render(input), Is.EqualTo(expected));
    }

    [TestCase("# Hello", "<h1>Hello</h1>")]
    [TestCase("# Заголовок __с _разными_ символами__", "<h1>Заголовок <strong>с <em>разными</em> символами</strong></h1>")]
    [TestCase("#Hello", "#Hello")]
    [TestCase(" ## Hello", " ## Hello")]
    [TestCase(@"\# Hello", "# Hello")]
    [TestCase("# ", "<h1></h1>")]
    [TestCase("text\n# title", "text\n# title")]
    [TestCase("_one\n\ntwo_", "_one\n\ntwo_")]
    [TestCase("__one\r\n \t\r\ntwo__", "__one\r\n \t\r\ntwo__")]
    [TestCase("first\n\n# _Second_", "first\n\n<h1><em>Second</em></h1>")]
    [TestCase("# One\n\n# Two", "<h1>One</h1>\n\n<h1>Two</h1>")]
    [TestCase("\n\n# One\n\n", "\n\n<h1>One</h1>\n\n")]
    [TestCase("_one\ntwo_", "<em>one\ntwo</em>")]
    [TestCase("<script>&", "&lt;script&gt;&amp;")]
    [TestCase(@"\\# Hello", @"\# Hello")]
    [TestCase("\r\n\r\n# Hello\r\n\r\n", "\r\n\r\n<h1>Hello</h1>\r\n\r\n")]
    public void Render_FollowsDocumentRules(string input, string expected)
    {
        Assert.That(new Md().Render(input), Is.EqualTo(expected));
    }

    [Test]
    public void Render_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new Md().Render(null!));
    }

    [Test]
    public void Render_HandlesLargeAndMalformedInputsQuickly()
    {
        var md = new Md();
        md.Render("_warmup_");
        var input = string.Concat(Enumerable.Repeat("# __Hello _world_!__\n\n- _one_\n- two\n\n", 20000));
        var expected = string.Concat(Enumerable.Repeat("<h1><strong>Hello <em>world</em>!</strong></h1>\n\n<ul><li><em>one</em></li><li>two</li></ul>\n\n", 20000));
        var malformed = new string('_', 200000);

        var watch = Stopwatch.StartNew();
        var rendered = md.Render(input);
        var unchanged = md.Render(malformed);
        watch.Stop();

        Assert.That(rendered, Is.EqualTo(expected));
        Assert.That(unchanged, Is.EqualTo(malformed));
        Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(10)));
    }

    [Test]
    public void Render_TimeGrowsApproximatelyLinearly()
    {
        const string fragment = "ра_зных сл_овах __a _b_ c__ ";
        var smaller = string.Concat(Enumerable.Repeat(fragment, 10000));
        var larger = smaller + smaller;
        var md = new Md();
        md.Render(fragment);

        var smallTime = Measure(md, smaller);
        var largeTime = Measure(md, larger);

        Assert.That(largeTime, Is.LessThan(smallTime * 3.5 + 100));
    }

    private static double Measure(Md md, string input)
    {
        var best = double.MaxValue;
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var watch = Stopwatch.StartNew();
            md.Render(input);
            best = Math.Min(best, watch.Elapsed.TotalMilliseconds);
        }
        return best;
    }
}
