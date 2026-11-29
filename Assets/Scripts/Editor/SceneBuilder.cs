using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds the whole tutorial scene from code: the tunnel (from the level layout), the hero, the mattress, the journal,
/// the door, the bottle, the guard, the tutorial steps with their arrow, the sounds and the HUD.
/// Run it from Tools > Tunnel > Build Tutorial Scene after changing the layout or this tool.
/// </summary>
public static class SceneBuilder
{
    // The tunnel is almost dark, and far things fade into black.
    private static readonly Color AmbientColor = new Color(0.06f, 0.06f, 0.085f);
    private const float FogDensity = 0.045f;

    // The hero: 1.7 meters tall, with his eyes a little below the top of his head.
    private const float HeroHeight = 1.7f;
    private const float HeroRadius = 0.3f;
    private const float EyeHeight = 1.55f;
    private const float FieldOfView = 65f;
    private const float NearClip = 0.05f;
    // A weak light around the hero, so he sees his hands' reach even far from a bulb.
    private static readonly Color HeroLightColor = new Color(1f, 0.92f, 0.8f);
    private const float HeroLightRange = 5f;
    private const float HeroLightIntensity = 3f;

    private static readonly Vector3 MattressSize = new Vector3(0.9f, 0.16f, 1.9f);
    private static readonly Vector3 MattressTriggerSize = new Vector3(1.5f, 1.5f, 2.3f);
    private static readonly Color MattressColor = new Color(0.35f, 0.33f, 0.3f);

    private static readonly Vector3 JournalSize = new Vector3(0.25f, 0.03f, 0.35f);
    private static readonly Color JournalColor = new Color(0.85f, 0.8f, 0.65f);
    private const float JournalGlowRange = 2f;
    private const float JournalGlowIntensity = 1.5f;

    private const float DoorThickness = 0.12f;
    private const string ArrowSpotName = "Arrow Spot";
    // The arrow floats 1.2 meters above its target, so this puts it at about head height in the doorway.
    private const float DoorArrowHeight = 0.4f;
    private static readonly Color DoorColor = new Color(0.3f, 0.28f, 0.27f);

    private static readonly Vector3 BottleSize = new Vector3(0.14f, 0.16f, 0.14f);
    private static readonly Color BottleColor = new Color(0.6f, 0.85f, 1f);
    private const float BottleTriggerRadius = 0.7f;
    private const float BottleGlowRange = 3f;
    private const float BottleGlowIntensity = 2.5f;

    private static readonly Color GuardColor = new Color(0.22f, 0.25f, 0.18f);
    private static readonly Vector3 GuardBodyScale = new Vector3(0.7f, 0.9f, 0.7f);
    private const float GuardBodyHeight = 0.9f;
    // The flashlight is held at chest height, a little ahead of the body, and points a little down.
    private static readonly Vector3 FlashlightPosition = new Vector3(0f, 1.4f, 0.4f);
    private const float FlashlightTiltDown = 8f;
    private static readonly Color FlashlightColor = new Color(1f, 0.93f, 0.75f);
    private const float FlashlightRange = 9f;
    private const float FlashlightAngle = 60f;
    private const float FlashlightIntensity = 60f;
    private const float GuardStepsMaxDistance = 20f;

    private static readonly Color ArrowColor = new Color(1f, 0.8f, 0.4f);
    private const string ArrowMeshPath = "Assets/Meshes/Arrow.asset";
    private const float ArrowHalfWidth = 0.18f;
    private const float ArrowHeight = 0.45f;

    private const float AmbienceVolume = 0.4f;

    [MenuItem("Tools/Tunnel/Build Tutorial Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        LevelLayout layout = GameAssets.TutorialLayout;
        SetDarkness();
        LevelBuilder.Build(layout);

        GameObject hero = BuildHero(layout, out Transform head);
        GameObject mattress = BuildMattress(layout);
        GameObject journal = BuildJournal(layout);
        GameObject door = BuildDoor(layout, hero.transform);
        GameObject bottle = BuildBottle(layout);
        BuildGuard(layout, head);

        var game = new GameObject("Game");
        TutorialRound round = game.AddComponent<TutorialRound>();
        SetupTools.SetField(round, "hope", hero.GetComponent<Hope>());
        SetupTools.SetField(round, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(round, "bottleDelivered", GameAssets.BottleDelivered);
        SetupTools.SetField(round, "levelWon", GameAssets.LevelWon);
        OpeningFilm film = game.AddComponent<OpeningFilm>();
        SetupTools.SetField(film, "timeline", GameAssets.Opening);
        SetupTools.SetField(film, "openingFinished", GameAssets.OpeningFinished);

        TutorialDirector director = BuildTutorial(hero.transform, journal.transform, door.transform, bottle.transform, mattress.transform);
        BuildSounds(film);
        HudBuilder.Build(hero.GetComponent<Hope>(), director, film);

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, GameAssets.ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(GameAssets.ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Scene built and saved: " + GameAssets.ScenePath);
    }

    private static void SetDarkness()
    {
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = AmbientColor;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = Color.black;
        RenderSettings.fogDensity = FogDensity;
    }

    /// <summary>The world position of the first tile with this symbol.</summary>
    private static Vector3 PlaceOf(LevelLayout layout, char symbol)
    {
        List<Vector2Int> places = layout.FindAll(symbol);
        if (places.Count == 0)
        {
            Debug.LogError($"The layout has no '{symbol}'.");
            return Vector3.zero;
        }
        return layout.TileCenter(places[0].x, places[0].y);
    }

    private static GameObject BuildHero(LevelLayout layout, out Transform head)
    {
        var hero = new GameObject("Hero");
        hero.transform.position = PlaceOf(layout, LevelLayout.HeroStart);
        CharacterController controller = hero.AddComponent<CharacterController>();
        controller.height = HeroHeight;
        controller.radius = HeroRadius;
        // The object's position is at his feet, so the middle of the capsule is half his height up.
        controller.center = new Vector3(0f, HeroHeight / 2f, 0f);
        // The default (0.001) ignores any move shorter than a millimeter. On a very fast computer one frame's step
        // is shorter than that, and the hero would not move at all.
        controller.minMoveDistance = 0f;

        GameObject cameraObject = SetupTools.Child(hero.transform, "Head");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.localPosition = new Vector3(0f, EyeHeight, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.fieldOfView = FieldOfView;
        camera.nearClipPlane = NearClip;
        cameraObject.AddComponent<AudioListener>();
        head = cameraObject.transform;

        Light light = SetupTools.Child(head, "Light Around Hero").AddComponent<Light>();
        light.type = LightType.Point;
        light.color = HeroLightColor;
        light.range = HeroLightRange;
        light.intensity = HeroLightIntensity;

        FirstPersonMovement movement = hero.AddComponent<FirstPersonMovement>();
        MouseLook look = hero.AddComponent<MouseLook>();
        SetupTools.SetField(look, "head", head);
        hero.AddComponent<Hope>();

        BottleCarrier carrier = hero.AddComponent<BottleCarrier>();
        SetupTools.SetField(carrier, "bottlePicked", GameAssets.BottlePicked);
        SetupTools.SetField(carrier, "bottleDropped", GameAssets.BottleDropped);
        SetupTools.SetField(carrier, "bottleDelivered", GameAssets.BottleDelivered);
        SetupTools.SetField(carrier, "playerCaught", GameAssets.PlayerCaught);

        SetupTools.SetField(hero.AddComponent<PlayerRespawn>(), "playerCaught", GameAssets.PlayerCaught);

        PlayerFreeze freeze = hero.AddComponent<PlayerFreeze>();
        SetupTools.SetField(freeze, "movement", movement);
        SetupTools.SetField(freeze, "look", look);
        SetupTools.SetField(freeze, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(freeze, "levelWon", GameAssets.LevelWon);
        return hero;
    }

    private static GameObject BuildMattress(LevelLayout layout)
    {
        var mattress = new GameObject("Mattress");
        mattress.transform.position = PlaceOf(layout, LevelLayout.Mattress);
        BoxCollider trigger = mattress.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = MattressTriggerSize;
        trigger.center = new Vector3(0f, MattressTriggerSize.y / 2f, 0f);
        mattress.AddComponent<MattressGoal>();
        AddShape(mattress.transform, "Shape", PrimitiveType.Cube, MattressSize, MattressSize.y / 2f, GameAssets.Plain("Mattress", MattressColor));
        return mattress;
    }

    private static GameObject BuildJournal(LevelLayout layout)
    {
        var journal = new GameObject("Journal");
        journal.transform.position = PlaceOf(layout, LevelLayout.Journal);
        AddShape(journal.transform, "Shape", PrimitiveType.Cube, JournalSize, JournalSize.y / 2f, GameAssets.Plain("Journal", JournalColor));
        AddGlow(journal.transform, JournalColor, JournalGlowRange, JournalGlowIntensity);
        return journal;
    }

    /// <summary>
    /// The door fills its tile from wall to wall. The returned object is the hinge, at one edge of the doorway.
    /// If there are walls north and south of the door, people pass east-west and the door's panel lies along Z.
    /// </summary>
    private static GameObject BuildDoor(LevelLayout layout, Transform hero)
    {
        Vector2Int place = layout.FindAll(LevelLayout.Door)[0];
        bool passEastWest = layout.IsWall(place.x, place.y - 1) && layout.IsWall(place.x, place.y + 1);
        float half = layout.tileSize / 2f;

        var hinge = new GameObject("Cell Door");
        // The panel is built along the hinge's own Z. For a north-south passage the hinge is turned a quarter circle.
        hinge.transform.rotation = Quaternion.Euler(0f, passEastWest ? 0f : 90f, 0f);
        hinge.transform.position = layout.TileCenter(place.x, place.y) + hinge.transform.forward * half;

        GameObject panel = AddShape(hinge.transform, "Panel", PrimitiveType.Cube,
            new Vector3(DoorThickness, layout.wallHeight, layout.tileSize), layout.wallHeight / 2f, GameAssets.Plain("Door", DoorColor), keepCollider: true);
        panel.transform.localPosition += Vector3.back * half;
        // On the walls layer, so a closed door hides the hero from the guard.
        panel.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);

        // The tutorial's arrow floats above this point: the middle of the doorway, so it is seen from both sides of the wall.
        Transform arrowSpot = SetupTools.Child(hinge.transform, ArrowSpotName).transform;
        arrowSpot.localPosition = new Vector3(0f, DoorArrowHeight, -half);

        Door door = hinge.AddComponent<Door>();
        SetupTools.SetField(door, "hero", hero);
        SetupTools.SetField(door, "doorOpened", GameAssets.DoorOpened);
        return hinge;
    }

    private static GameObject BuildBottle(LevelLayout layout)
    {
        var bottle = new GameObject("Water Bottle");
        bottle.transform.position = PlaceOf(layout, LevelLayout.Water);
        SphereCollider trigger = bottle.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = BottleTriggerRadius;

        // A cylinder primitive is 2 units tall, so a Y scale of 0.16 makes it 0.32 meters tall, standing on the floor.
        GameObject visible = AddShape(bottle.transform, "Visible Bottle", PrimitiveType.Cylinder, BottleSize, BottleSize.y, GameAssets.Glowing("Bottle", BottleColor));
        AddGlow(visible.transform, BottleColor, BottleGlowRange, BottleGlowIntensity);

        WaterBottle waterBottle = bottle.AddComponent<WaterBottle>();
        SetupTools.SetField(waterBottle, "bottleDropped", GameAssets.BottleDropped);
        SetupTools.SetField(waterBottle, "visibleBottle", visible);
        return bottle;
    }

    private static void BuildGuard(LevelLayout layout, Transform heroHead)
    {
        List<Vector2Int> routeTiles = layout.GuardRoute();
        Transform routeParent = new GameObject("Guard Route").transform;
        var points = new Object[routeTiles.Count];
        for (int i = 0; i < routeTiles.Count; i++)
        {
            Transform point = SetupTools.Child(routeParent, "Point " + (i + 1)).transform;
            point.position = layout.TileCenter(routeTiles[i].x, routeTiles[i].y);
            points[i] = point;
        }

        var guard = new GameObject("Guard");
        // He starts at the first point of his route and walks to the second.
        guard.transform.position = layout.TileCenter(routeTiles[0].x, routeTiles[0].y);
        AddShape(guard.transform, "Body", PrimitiveType.Capsule, GuardBodyScale, GuardBodyHeight, GameAssets.Plain("Guard", GuardColor), keepCollider: true);
        SetupTools.SetArray(guard.AddComponent<GuardWalk>(), "route", points);

        Light flashlight = SetupTools.Child(guard.transform, "Flashlight").AddComponent<Light>();
        flashlight.transform.localPosition = FlashlightPosition;
        flashlight.transform.localRotation = Quaternion.Euler(FlashlightTiltDown, 0f, 0f);
        flashlight.type = LightType.Spot;
        flashlight.color = FlashlightColor;
        flashlight.range = FlashlightRange;
        flashlight.spotAngle = FlashlightAngle;
        flashlight.intensity = FlashlightIntensity;
        flashlight.shadows = LightShadows.Soft;

        GuardVision vision = guard.AddComponent<GuardVision>();
        SetupTools.SetField(vision, "target", heroHead);
        SetupTools.SetField(vision, "flashlight", flashlight);
        SetupTools.SetField(vision, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(vision, "heroAwake", GameAssets.HeroAwake);
        var visionFields = new SerializedObject(vision);
        visionFields.FindProperty("walls").intValue = LayerMask.GetMask(GameAssets.WallsLayer);
        visionFields.ApplyModifiedPropertiesWithoutUndo();

        // A 3D sound: it gets weaker with distance and comes from the guard's direction.
        AudioSource stepsSource = guard.AddComponent<AudioSource>();
        stepsSource.playOnAwake = false;
        stepsSource.spatialBlend = 1f;
        stepsSource.rolloffMode = AudioRolloffMode.Linear;
        stepsSource.maxDistance = GuardStepsMaxDistance;
        SetupTools.SetArray(guard.AddComponent<WalkingSteps>(), "steps", new Object[]
        {
            GameAssets.Sound("Step1"), GameAssets.Sound("Step2"), GameAssets.Sound("Step3"), GameAssets.Sound("Step4"),
        });
    }

    private static TutorialDirector BuildTutorial(Transform hero, Transform journal, Transform door, Transform bottle, Transform mattress)
    {
        var tutorial = new GameObject("Tutorial");
        TutorialDirector director = tutorial.AddComponent<TutorialDirector>();
        SetupTools.SetField(director, "heroAwake", GameAssets.HeroAwake);

        LookAroundStep look = AddStep<LookAroundStep>(tutorial, "1 Look Around",
            "Dark. Water dripping somewhere. Where am I?", "MOUSE  look around  (click first)", null);
        SetupTools.SetField(look, "hero", hero);

        ReachStep reach = AddStep<ReachStep>(tutorial, "2 Walk to the Journal",
            "Something lies there, by the wall.", "W A S D  walk", journal);
        SetupTools.SetField(reach, "hero", hero);
        SetupTools.SetField(reach, "place", journal);

        EventStep open = AddStep<EventStep>(tutorial, "3 Open the Door",
            "\"If you found this, you are not the first.\"\nMy throat is dry. There must be water out there.", "E  open the door", door.Find(ArrowSpotName));
        SetupTools.SetField(open, "doneWhenRaised", GameAssets.DoorOpened);

        EventStep take = AddStep<EventStep>(tutorial, "4 Take the Water",
            "Steps. A flashlight. I must not be in its light.", "Find the water, out of the light", bottle);
        SetupTools.SetField(take, "doneWhenRaised", GameAssets.BottlePicked);

        // The thought of this step is shown by the HUD on BottlePicked, so the step itself has none.
        EventStep bringBack = AddStep<EventStep>(tutorial, "5 Back to the Mattress", "", "Go back to the mattress", mattress);
        SetupTools.SetField(bringBack, "doneWhenRaised", GameAssets.BottleDelivered);

        SetupTools.SetArray(director, "steps", new Object[] { look, reach, open, take, bringBack });
        BuildArrow(director);
        return director;
    }

    private static T AddStep<T>(GameObject tutorial, string name, string thought, string keys, Transform arrowTarget) where T : TutorialStep
    {
        T step = SetupTools.Child(tutorial.transform, name).AddComponent<T>();
        var fields = new SerializedObject(step);
        fields.FindProperty("thought").stringValue = thought;
        fields.FindProperty("keys").stringValue = keys;
        fields.FindProperty("arrowTarget").objectReferenceValue = arrowTarget;
        fields.ApplyModifiedPropertiesWithoutUndo();
        return step;
    }

    private static void BuildArrow(TutorialDirector director)
    {
        var arrow = new GameObject("Guide Arrow");
        GameObject shape = SetupTools.Child(arrow.transform, "Shape");
        shape.AddComponent<MeshFilter>().sharedMesh = ArrowMesh();
        Material material = GameAssets.Glowing("Arrow", ArrowColor);
        material.SetFloat("_Cull", 0f); // Draw both sides of every triangle, so the arrow is seen from any direction.
        shape.AddComponent<MeshRenderer>().sharedMaterial = material;

        GuideArrow guide = arrow.AddComponent<GuideArrow>();
        SetupTools.SetField(guide, "director", director);
        SetupTools.SetField(guide, "shape", shape);
    }

    /// <summary>An arrow head that points down: a pyramid with its tip at the bottom. Saved as an asset so the scene can keep it.</summary>
    private static Mesh ArrowMesh()
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(ArrowMeshPath);
        if (mesh != null)
        {
            return mesh;
        }
        mesh = new Mesh { name = "Arrow" };
        mesh.vertices = new[]
        {
            Vector3.zero, // 0: the tip
            new Vector3(-ArrowHalfWidth, ArrowHeight, -ArrowHalfWidth),
            new Vector3(ArrowHalfWidth, ArrowHeight, -ArrowHalfWidth),
            new Vector3(ArrowHalfWidth, ArrowHeight, ArrowHalfWidth),
            new Vector3(-ArrowHalfWidth, ArrowHeight, ArrowHalfWidth),
        };
        // Four sides that meet at the tip, and two triangles that close the top.
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 3, 4, 0, 4, 1, 1, 3, 2, 1, 4, 3 };
        mesh.RecalculateNormals();
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ArrowMeshPath));
        AssetDatabase.CreateAsset(mesh, ArrowMeshPath);
        return mesh;
    }

    private static void BuildSounds(OpeningFilm film)
    {
        var sounds = new GameObject("Sounds");

        AudioSource music = AddSource(sounds.transform, "Opening Music", GameAssets.Sound("Music"), 0f);
        AudioSource loop = AddSource(sounds.transform, "Opening Loop", null, 1f);
        OpeningAudio openingAudio = sounds.AddComponent<OpeningAudio>();
        SetupTools.SetField(openingAudio, "film", film);
        SetupTools.SetField(openingAudio, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(openingAudio, "music", music);
        SetupTools.SetField(openingAudio, "loop", loop);

        AudioSource ambience = AddSource(sounds.transform, "Ambience", GameAssets.Sound("Ambience"), AmbienceVolume);
        SetupTools.SetField(ambience.gameObject.AddComponent<LoopOnEvent>(), "gameEvent", GameAssets.OpeningFinished);

        // The short sounds get their own source, so they don't stop the loops.
        GameObject effects = AddSource(sounds.transform, "Effects", null, 1f).gameObject;
        AddSound(effects, GameAssets.OpeningFinished, "Wake");
        AddSound(effects, GameAssets.PlayerCaught, "Caught");
        AddSound(effects, GameAssets.BottlePicked, "Water");
        AddSound(effects, GameAssets.LevelWon, "Win");
    }

    private static AudioSource AddSource(Transform parent, string name, AudioClip clip, float volume)
    {
        AudioSource source = SetupTools.Child(parent, name).AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = volume;
        source.playOnAwake = false;
        return source;
    }

    private static void AddSound(GameObject effects, GameEvent gameEvent, string clipName)
    {
        SoundOnEvent sound = effects.AddComponent<SoundOnEvent>();
        SetupTools.SetField(sound, "gameEvent", gameEvent);
        SetupTools.SetField(sound, "clip", GameAssets.Sound(clipName));
    }

    /// <summary>A child with a primitive shape. Its middle is put at the given height above the parent.</summary>
    private static GameObject AddShape(Transform parent, string name, PrimitiveType type, Vector3 scale, float centerHeight, Material material, bool keepCollider = false)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        shape.name = name;
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = new Vector3(0f, centerHeight, 0f);
        shape.transform.localScale = scale;
        shape.GetComponent<MeshRenderer>().sharedMaterial = material;
        if (!keepCollider)
        {
            Object.DestroyImmediate(shape.GetComponent<Collider>());
        }
        return shape;
    }

    private static void AddGlow(Transform parent, Color color, float range, float intensity)
    {
        Light glow = SetupTools.Child(parent, "Glow").AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = color;
        glow.range = range;
        glow.intensity = intensity;
    }
}
