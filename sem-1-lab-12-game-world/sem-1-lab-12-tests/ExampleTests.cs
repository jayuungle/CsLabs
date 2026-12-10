using NUnit.Framework;
using GameReplay;

public class GameWorldTests
{
    [Test]
    public void WorldLoad_FindsMonsterAtExpectedCoordinates()
    {
        var world = World.Load("world.txt");
        var obj = world.FindAt(5, 1);

        Assert.That(obj, Is.Not.Null);
        Assert.That(obj, Is.InstanceOf<Monster>());
        Assert.That(world.Player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Interact_PolymorphicBehavior_WorksCorrectly()
    {
        var player = new Player(0, 0);
        GameObject monster = new Monster(1, 0);
        GameObject campfire = new Campfire(2, 0);
        GameObject chest = new Chest(3, 0);

        monster.Interact(player);
        Assert.That(player.Health, Is.EqualTo(20));

        campfire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(25));

        chest.Interact(player);
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(chest.Interact(player), Is.EqualTo("Сундук уже открыт."));
    }

    [Test]
    public void GameSession_Step_UpdatesFrameAndLogsEvents()
    {
        var world = World.Load("world.txt");
        var targets = new[] { new ReplayCell(7, 3), new ReplayCell(5, 1) };
        var session = new GameSession(world, targets);

        session.Step();
        var firstFrame = session.GetFrame();
        Assert.That(firstFrame.CompletedSteps, Is.EqualTo(1));
        Assert.That(firstFrame.MapRows[3][7], Is.EqualTo('c'));

        session.Step();
        var secondFrame = session.GetFrame();
        Assert.That(secondFrame.Health, Is.EqualTo(20));
        Assert.That(secondFrame.LogText, Does.Contain("Итоговое здоровье: 20."));
    }
}