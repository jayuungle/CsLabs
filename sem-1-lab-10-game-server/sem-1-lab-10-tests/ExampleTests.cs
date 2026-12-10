using System;
using NUnit.Framework;

public class GameServerTests
{
    [Test]
    public void FindByLogin_ReturnsExpectedPlayer()
    {
        var server = GameServer.Load("players.csv");
        Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(12));
    }

    [Test]
    public void AddPlayer_DuplicateLogin_ThrowsInvalidOperationException()
    {
        var server = GameServer.Load("players.csv");
        var duplicate = new Player("PixelMage", 1, 100, true);
        Assert.Throws<InvalidOperationException>(() => server.AddPlayer(duplicate));
    }

    [Test]
    public void DisconnectPlayer_SetsIsOnlineToFalse()
    {
        var server = GameServer.Load("players.csv");
        server.DisconnectPlayer("NorthernFox");
        Assert.That(server.FindByLogin("NorthernFox").IsOnline, Is.False);
    }

    [Test]
    public void FindInListByLogin_ReturnsSamePlayerAsDictionary()
    {
        var server = GameServer.Load("players.csv");
        var fromDict = server.FindByLogin("RiverPilot");
        var fromList = server.FindInListByLogin("RiverPilot");
        Assert.That(fromList, Is.SameAs(fromDict));
    }
}
