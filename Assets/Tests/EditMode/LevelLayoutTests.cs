using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of reading a level's text map.</summary>
public class LevelLayoutTests
{
    private LevelLayout layout;

    [SetUp]
    public void CreateLayout()
    {
        layout = ScriptableObject.CreateInstance<LevelLayout>();
        layout.tileSize = 2f;
        layout.rows = new[]
        {
            "######",
            "#S.2##",
            "#@.1W#",
            "######",
        };
    }

    [TearDown]
    public void DestroyLayout()
    {
        Object.DestroyImmediate(layout);
    }

    [Test]
    public void TheSizeComesFromTheRows()
    {
        Assert.AreEqual(6, layout.ColumnCount);
        Assert.AreEqual(4, layout.RowCount);
    }

    [Test]
    public void EverythingOutsideTheMapIsWall()
    {
        Assert.IsTrue(layout.IsWall(-1, 0));
        Assert.IsTrue(layout.IsWall(0, 99));
        Assert.IsTrue(layout.IsWall(6, 1));
    }

    [Test]
    public void ThingsOnTheFloorAreNotWall()
    {
        Assert.IsFalse(layout.IsWall(1, 1)); // The mattress.
        Assert.IsFalse(layout.IsWall(2, 1)); // Plain floor.
        Assert.IsTrue(layout.IsWall(0, 0));
    }

    [Test]
    public void AWallNextToFloorTouchesFloorAndADeepWallDoesNot()
    {
        Assert.IsTrue(layout.TouchesFloor(0, 0));  // Diagonal to the mattress.
        Assert.IsFalse(layout.TouchesFloor(5, 0)); // Its neighbors are all wall.
    }

    [Test]
    public void ColumnsGoAlongXAndRowsGoDownAlongZ()
    {
        Assert.AreEqual(new Vector3(0f, 0f, 0f), layout.TileCenter(0, 0));
        Assert.AreEqual(new Vector3(6f, 0f, -4f), layout.TileCenter(3, 2));
    }

    [Test]
    public void FindAllGivesEveryPlaceOfASymbol()
    {
        List<Vector2Int> hero = layout.FindAll(LevelLayout.HeroStart);
        List<Vector2Int> walls = layout.FindAll(LevelLayout.Wall);

        Assert.AreEqual(new[] { new Vector2Int(1, 2) }, hero);
        Assert.AreEqual(17, walls.Count);
        Assert.IsEmpty(layout.FindAll(LevelLayout.Door));
    }

    [Test]
    public void TheGuardRouteFollowsTheDigitsInOrder()
    {
        List<Vector2Int> route = layout.GuardRoute();

        Assert.AreEqual(new[] { new Vector2Int(3, 2), new Vector2Int(3, 1) }, route);
    }

    [Test]
    public void TheGuardRouteStopsAtAMissingDigit()
    {
        layout.rows = new[] { "#1.3#" };

        Assert.AreEqual(1, layout.GuardRoute().Count);
    }
}
