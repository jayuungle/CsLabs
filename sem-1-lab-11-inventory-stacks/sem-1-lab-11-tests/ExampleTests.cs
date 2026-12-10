using System;
using System.Linq;
using NUnit.Framework;

public class ItemStackTests
{
    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        var result = new ItemStack("Камень", 10).Split(3);
        Assert.That(result.Select(x => x.Count), Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void Split_DistributesRemainderEvenly()
    {
        var result = new ItemStack("Камень", 11).Split(3);
        Assert.That(result.Select(x => x.Count), Is.EqualTo(new[] { 4, 4, 3 }));
    }

    [Test]
    public void Split_LessThanTwoParts_ThrowsArgumentOutOfRangeException()
    {
        var stack = new ItemStack("Камень", 10);
        Assert.Throws<ArgumentOutOfRangeException>(() => stack.Split(1));
    }

    [Test]
    public void OperatorPlus_SameItems_CombinesCounts()
    {
        var first = new ItemStack("Камень", 25);
        var second = new ItemStack("Камень", 40);
        var combined = first + second;

        Assert.That(combined.Item, Is.EqualTo("Камень"));
        Assert.That(combined.Count, Is.EqualTo(65));
    }

    [Test]
    public void OperatorPlus_DifferentItems_ThrowsInvalidOperationException()
    {
        var stone = new ItemStack("Камень", 10);
        var torch = new ItemStack("Факел", 10);

        Assert.Throws<InvalidOperationException>(() =>
        {
            var result = stone + torch;
        });
    }

    [Test]
    public void OperatorsEquality_CompareItemAndCount()
    {
        var a = new ItemStack("Факел", 40);
        var b = new ItemStack("Факел", 40);
        var c = new ItemStack("Факел", 20);

        Assert.That(a == b, Is.True);
        Assert.That(a != c, Is.True);
    }

    [Test]
    public void ToString_ReturnsExpectedFormat()
    {
        var stack = new ItemStack("Железный слиток", 8);
        Assert.That(stack.ToString(), Is.EqualTo("Железный слиток x8"));
    }
}