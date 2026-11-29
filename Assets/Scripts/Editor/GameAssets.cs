using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The paths of the assets the builders use, and the data assets (events, the level layout, the opening timeline, materials)
/// that are created if they are missing. An asset that already exists is kept, so changes made in the Inspector survive a rebuild.
/// </summary>
public static class GameAssets
{
    public const string ScenePath = "Assets/Scenes/Tutorial.unity";
    public const string WallsLayer = "Walls";

    private const string EventsFolder = "Assets/Data/Events/";
    private const string MaterialsFolder = "Assets/Materials/";
    private const string TexturesFolder = "Assets/Textures/";
    private const string AudioFolder = "Assets/Resources/Audio/";
    private const string LitShader = "Universal Render Pipeline/Lit";
    private const string UnlitShader = "Universal Render Pipeline/Unlit";

    public static GameEvent OpeningFinished => Event("OpeningFinished");
    public static GameEvent HeroAwake => Event("HeroAwake");
    public static GameEvent DoorOpened => Event("DoorOpened");
    public static GameEvent PlayerCaught => Event("PlayerCaught");
    public static GameEvent BottlePicked => Event("BottlePicked");
    public static GameEvent BottleDropped => Event("BottleDropped");
    public static GameEvent BottleDelivered => Event("BottleDelivered");
    public static GameEvent LevelWon => Event("LevelWon");

    private static GameEvent Event(string name)
    {
        return SetupTools.Asset<GameEvent>(EventsFolder + name + ".asset");
    }

    public static AudioClip Sound(string name)
    {
        return SetupTools.Load<AudioClip>(AudioFolder + name + ".wav");
    }

    /// <summary>The tutorial map: the cell, and a ring corridor that the guard walks around. The water is in a nook on the far side.</summary>
    public static LevelLayout TutorialLayout
    {
        get
        {
            const string path = "Assets/Data/TutorialLayout.asset";
            LevelLayout layout = AssetDatabase.LoadAssetAtPath<LevelLayout>(path);
            if (layout == null)
            {
                layout = SetupTools.Asset<LevelLayout>(path);
                layout.rows = new[]
                {
                    "####################",
                    "#S..L#1.......2#####",
                    "#....#.#######.#####",
                    "#N.@.D.#######L.W###",
                    "#....#.#######.#####",
                    "#....#4...L...3#####",
                    "####################",
                };
                EditorUtility.SetDirty(layout);
            }
            return layout;
        }
    }

    /// <summary>The opening film, part by part, as in the design document ("the opening, second by second").</summary>
    public static OpeningTimeline Opening
    {
        get
        {
            const string path = "Assets/Data/OpeningTimeline.asset";
            OpeningTimeline timeline = AssetDatabase.LoadAssetAtPath<OpeningTimeline>(path);
            if (timeline == null)
            {
                timeline = SetupTools.Asset<OpeningTimeline>(path);
                Color night = new Color(0.05f, 0.03f, 0.12f);
                Color sunrise = new Color(0.45f, 0.25f, 0.2f);
                Color smoke = new Color(0.12f, 0.1f, 0.1f);
                AudioClip heartbeat = Sound("Heartbeat");
                AudioClip breathing = Sound("Breathing");
                timeline.beats.Add(Beat("Headphones", 0f, "Play with headphones, in the dark.", Color.black, 0f, 0f, 0f, null));
                timeline.beats.Add(Beat("The party", 3f, "", night, 0.7f, 0f, 0.8f, null));
                timeline.beats.Add(Beat("Sunrise", 15f, "", sunrise, 1f, 0f, 1f, null));
                timeline.beats.Add(Beat("Everything stops", 18f, "", sunrise, 1f, 0f, 0f, null));
                timeline.beats.Add(Beat("The attack", 19f, "", smoke, 0.35f, 0.7f, 0f, heartbeat));
                timeline.beats.Add(Beat("He falls", 30f, "", Color.black, 0.1f, 0.3f, 0f, breathing));
                timeline.beats.Add(Beat("Taken", 40f, "", Color.black, 0f, 1f, 0f, breathing));
                timeline.beats.Add(Beat("Black", 45f, "", Color.black, 0f, 0f, 0f, breathing));
                timeline.beats.Add(Beat("The date", 50f, "The seventh of October.", Color.black, 0f, 0f, 0f, null));
                timeline.totalSeconds = 55f;
                EditorUtility.SetDirty(timeline);
            }
            return timeline;
        }
    }

    private static OpeningBeat Beat(string name, float start, string caption, Color background, float lights, float shake, float music, AudioClip loop)
    {
        return new OpeningBeat
        {
            name = name, startSecond = start, caption = caption, background = background,
            partyLights = lights, shake = shake, musicVolume = music, loopingSound = loop,
        };
    }

    /// <summary>A material that the lights light up, with one of the game's pixel textures repeated over it.</summary>
    public static Material Textured(string name, string textureName, Color tint)
    {
        Material material = Material(name, LitShader, tint);
        string texturePath = TexturesFolder + textureName + ".png";
        MakePixelTexture(texturePath);
        material.mainTexture = SetupTools.Load<Texture2D>(texturePath);
        return material;
    }

    /// <summary>A plain material of one color that the lights light up.</summary>
    public static Material Plain(string name, Color color)
    {
        return Material(name, LitShader, color);
    }

    /// <summary>A material that shines by itself and ignores the lights. For the arrow and the bottle.</summary>
    public static Material Glowing(string name, Color color)
    {
        return Material(name, UnlitShader, color);
    }

    private static Material Material(string name, string shader, Color color)
    {
        string path = MaterialsFolder + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Directory.CreateDirectory(MaterialsFolder);
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        // A rough surface: concrete and earth don't shine.
        if (material.HasProperty("_Smoothness"))
        {
            material.SetFloat("_Smoothness", 0.05f);
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    /// <summary>Pixel art must not be blurred, and it repeats across a big wall.</summary>
    private static void MakePixelTexture(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null && (importer.filterMode != FilterMode.Point || importer.wrapMode != TextureWrapMode.Repeat))
        {
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }
}
