using System;
using NUnit.Framework;

public class CharacterTests
{
    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        var character = new Character("Mage", 100);
        character.TakeDamage(150);
        Assert.That(character.Health, Is.EqualTo(0));
    }

    [Test]
    public void Heal_DoesNotExceedMaxHealth()
    {
        var character = new Character("Aria", 100);
        character.TakeDamage(40);
        character.Heal(100);
        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void SpendGold_MoreThanAvailable_ThrowsInvalidOperationException()
    {
        var character = new Character("Aria", 100);
        character.GainGold(30);
        Assert.Throws<InvalidOperationException>(() => character.SpendGold(50));
    }

    [Test]
    public void GainExperience_NegativeValue_ThrowsArgumentOutOfRangeException()
    {
        var character = new Character("Aria", 100);
        Assert.Throws<ArgumentOutOfRangeException>(() => character.GainExperience(-10));
    }

    [Test]
    public void Constructor_EmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Character("  ", 100));
    }
}