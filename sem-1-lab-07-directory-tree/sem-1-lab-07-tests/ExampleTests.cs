using System;
using System.IO;
using NUnit.Framework;

public class TreeBuilderTests
{
    [Test]
    public void BuildTree_PreservesNesting()
    {
        var tree = TreeBuilder.Build(File.ReadAllLines("tree.txt"));
        Assert.That(tree.Children[0].Children[0].Name, Is.EqualTo("C"));
    }

    [Test]
    public void FormatTree_ReturnsCorrectTreeWithIndents()
    {
        var tree = TreeBuilder.Build(File.ReadAllLines("tree.txt"));
        string result = TreeBuilder.FormatTree(tree);

        string expected = string.Join(
            Environment.NewLine,
            "A",
            "├─B",
            "│ ├─C",
            "│ └─D",
            "└─E");

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void FormatTree_WithShowCount_ReturnsChildCounts()
    {
        var tree = TreeBuilder.Build(File.ReadAllLines("tree.txt"));
        string result = TreeBuilder.FormatTree(tree, showCount: true);

        string expected = string.Join(
            Environment.NewLine,
            "A (2)",
            "├─B (2)",
            "│ ├─C (0)",
            "│ └─D (0)",
            "└─E (0)");

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Build_SkipsMultipleEmptyLines()
    {
        string[] lines =
        {
            "",
            "A",
            "",
            "",
            "BEGIN B",
            "END",
            ""
        };

        var tree = TreeBuilder.Build(lines);
        Assert.That(tree.Name, Is.EqualTo("A"));
        Assert.That(tree.Children.Count, Is.EqualTo(1));
        Assert.That(tree.Children[0].Name, Is.EqualTo("B"));
    }

    [Test]
    public void Build_UnclosedBegin_ThrowsFormatException()
    {
        string[] brokenLines = { "A", "BEGIN B" };
        Assert.Throws<FormatException>(() => TreeBuilder.Build(brokenLines));
    }
}