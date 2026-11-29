using UnityEngine;

/// <summary>
/// Builds the 3D tunnel from a LevelLayout: a floor, a ceiling, a wall block for every wall tile, and a bulb for every 'L'.
/// It builds only the place. The things in it (hero, guard, door, bottle) are added by SceneBuilder.
/// </summary>
public static class LevelBuilder
{
    private static readonly Color WallTint = new Color(0.75f, 0.75f, 0.78f);
    private static readonly Color FloorTint = new Color(0.8f, 0.75f, 0.7f);
    private static readonly Color CeilingColor = new Color(0.08f, 0.08f, 0.09f);

    // The floor and the ceiling are slabs this thick, in meters.
    private const float SlabThickness = 0.2f;

    private static readonly Color BulbColor = new Color(1f, 0.74f, 0.48f);
    private const float BulbRange = 7f;
    private const float BulbIntensity = 14f;
    // The bulb hangs this far below the ceiling, in meters.
    private const float BulbDrop = 0.35f;
    private const float BulbSize = 0.12f;

    public static GameObject Build(LevelLayout layout)
    {
        var tunnel = new GameObject("Tunnel");
        BuildSlab(tunnel.transform, layout, "Floor", -SlabThickness / 2f, GameAssets.Textured("Floor", "Floor0", FloorTint), true);
        BuildSlab(tunnel.transform, layout, "Ceiling", layout.wallHeight + SlabThickness / 2f, GameAssets.Plain("Ceiling", CeilingColor), false);

        Material wallMaterial = GameAssets.Textured("Wall", "WallFace0", WallTint);
        Transform walls = SetupTools.Child(tunnel.transform, "Walls").transform;
        Transform bulbs = SetupTools.Child(tunnel.transform, "Bulbs").transform;
        for (int row = 0; row < layout.RowCount; row++)
        {
            for (int column = 0; column < layout.ColumnCount; column++)
            {
                if (layout.IsWall(column, row) && layout.TouchesFloor(column, row))
                {
                    BuildWall(walls, layout, column, row, wallMaterial);
                }
                else if (layout.SymbolAt(column, row) == LevelLayout.Bulb)
                {
                    BuildBulb(bulbs, layout, column, row);
                }
            }
        }
        return tunnel;
    }

    /// <summary>One flat block under (or over) the whole map. Its texture repeats once per tile.</summary>
    private static void BuildSlab(Transform parent, LevelLayout layout, string name, float y, Material material, bool repeatPerTile)
    {
        GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
        slab.name = name;
        slab.transform.SetParent(parent, false);
        float width = layout.ColumnCount * layout.tileSize;
        float depth = layout.RowCount * layout.tileSize;
        // TileCenter(0, 0) is the middle of the first tile, so the middle of the map is half a tile less than half the size.
        Vector3 first = layout.TileCenter(0, 0);
        Vector3 last = layout.TileCenter(layout.ColumnCount - 1, layout.RowCount - 1);
        slab.transform.position = new Vector3((first.x + last.x) / 2f, y, (first.z + last.z) / 2f);
        slab.transform.localScale = new Vector3(width, SlabThickness, depth);
        if (repeatPerTile)
        {
            material.mainTextureScale = new Vector2(layout.ColumnCount, layout.RowCount);
        }
        slab.GetComponent<MeshRenderer>().sharedMaterial = material;
        slab.isStatic = true;
    }

    private static void BuildWall(Transform parent, LevelLayout layout, int column, int row, Material material)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = $"Wall {column},{row}";
        wall.transform.SetParent(parent, false);
        wall.transform.position = layout.TileCenter(column, row) + Vector3.up * (layout.wallHeight / 2f);
        wall.transform.localScale = new Vector3(layout.tileSize, layout.wallHeight, layout.tileSize);
        wall.GetComponent<MeshRenderer>().sharedMaterial = material;
        wall.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
        wall.isStatic = true;
    }

    private static void BuildBulb(Transform parent, LevelLayout layout, int column, int row)
    {
        GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bulb.name = $"Bulb {column},{row}";
        Object.DestroyImmediate(bulb.GetComponent<Collider>());
        bulb.transform.SetParent(parent, false);
        bulb.transform.position = layout.TileCenter(column, row) + Vector3.up * (layout.wallHeight - BulbDrop);
        bulb.transform.localScale = Vector3.one * BulbSize;
        bulb.GetComponent<MeshRenderer>().sharedMaterial = GameAssets.Glowing("Bulb", BulbColor);

        Light light = bulb.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = BulbColor;
        light.range = BulbRange;
        light.intensity = BulbIntensity;
        light.shadows = LightShadows.Soft;
    }
}
