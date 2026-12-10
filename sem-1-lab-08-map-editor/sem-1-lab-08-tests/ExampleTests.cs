using System;
using NUnit.Framework;

public class MapTests
{
    [Test]
    public void Restore_ReturnsSavedPlayerPosition()
    {
        var map = Map.Load("map.txt");
        var snapshot = map.CreateSnapshot();
        map.MovePlayer(new Position(2, 2));
        map.Restore(snapshot);
        Assert.That(map.Player.Position, Is.EqualTo(snapshot.PlayerPosition));
    }

    [Test]
    public void Restore_ReturnsSavedCells_AfterModification()
    {
        var map = Map.Load("map.txt");
        var position = new Position(1, 1);
        var originalType = map.GetCell(position).Type;

        var snapshot = map.CreateSnapshot();
        map.SetCell(position, CellType.Lava);
        map.Restore(snapshot);

        Assert.That(map.GetCell(position).Type, Is.EqualTo(originalType));
    }

    [Test]
    public void MultipleSnapshots_AreIndependent()
    {
        var map = Map.Load("map.txt");
        var position = new Position(1, 1);

        map.SetCell(position, CellType.Ground);
        var firstSnapshot = map.CreateSnapshot();

        map.SetCell(position, CellType.Water);
        var secondSnapshot = map.CreateSnapshot();

        map.SetCell(position, CellType.Lava);

        map.Restore(firstSnapshot);
        Assert.That(map.GetCell(position).Type, Is.EqualTo(CellType.Ground));

        map.Restore(secondSnapshot);
        Assert.That(map.GetCell(position).Type, Is.EqualTo(CellType.Water));
    }

    [Test]
    public void MovePlayer_InsideBounds_UpdatesPositionAndReturnsTrue()
    {
        var map = new Map(5, 5);
        var newPosition = new Position(3, 4);

        bool isMoved = map.MovePlayer(newPosition);

        Assert.That(isMoved, Is.True);
        Assert.That(map.Player.Position, Is.EqualTo(newPosition));
    }

    [Test]
    public void MovePlayer_OutOfBounds_ReturnsFalseAndKeepsOldPosition()
    {
        var map = new Map(5, 5);
        var startPosition = new Position(1, 1);
        map.PlacePlayer(startPosition);

        bool isMoved = map.MovePlayer(new Position(10, 10));

        Assert.That(isMoved, Is.False);
        Assert.That(map.Player.Position, Is.EqualTo(startPosition));
    }
}