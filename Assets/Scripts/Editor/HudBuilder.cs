using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the HUD: the hope bar, the tutorial's keys box, the black of the closed eyes, the opening film's screen
/// and the hero's thoughts. The HUD only listens to the game's events. The game doesn't know it exists.
/// </summary>
public static class HudBuilder
{
    // The HUD is laid out for this screen size and scales with the real screen.
    private static readonly Vector2 ReferenceScreen = new Vector2(1920f, 1080f);

    private static readonly Color TextColor = new Color(0.86f, 0.84f, 0.78f);
    private static readonly Color QuietTextColor = new Color(0.86f, 0.84f, 0.78f, 0.6f);
    private static readonly Color HopeColor = new Color(0.95f, 0.78f, 0.45f);
    private static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.6f);

    // Anchors: (0,0) is the bottom left of the screen and (1,1) the top right.
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
    private static readonly Vector2 BottomRight = new Vector2(1f, 0f);
    private static readonly Vector2 MiddleLeft = new Vector2(0f, 0.5f);

    // The party lights of the opening: the color, the place (from the middle of the screen) and the size of each, in pixels.
    private static readonly (Color Color, Vector2 Position, float Size)[] PartyLights =
    {
        (new Color(1f, 0.2f, 0.75f), new Vector2(-520f, 160f), 900f),
        (new Color(0.55f, 0.3f, 1f), new Vector2(380f, 260f), 1000f),
        (new Color(0.2f, 0.9f, 0.9f), new Vector2(-80f, -240f), 850f),
        (new Color(1f, 0.45f, 0.2f), new Vector2(620f, -200f), 700f),
        (new Color(0.75f, 0.25f, 1f), new Vector2(-700f, -320f), 650f),
    };

    private const string SkipText = "Enter  skip";

    public static void Build(Hope hope, TutorialDirector director, OpeningFilm film)
    {
        var hud = new GameObject("HUD");
        Canvas canvas = hud.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = hud.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceScreen;
        scaler.matchWidthOrHeight = 0.5f;

        Font thoughtFont = Resources.Load<Font>("Fonts/CourierPrime");
        Font titleFont = Resources.Load<Font>("Fonts/CrimsonText");

        // The order here is the drawing order: what is created later is drawn on top.
        // The eyes' black and the opening cover the game's HUD, and the thoughts are above everything.
        BuildHopeBar(hud.transform, hope);
        GameObject keysBox = BuildKeysBox(hud.transform, thoughtFont, out Text keysText, out RectTransform movingArrow);
        BuildEyes(hud);
        BuildOpeningScreen(hud, film, titleFont, thoughtFont);

        Text thoughtText = AddText(hud.transform, "Thought", BottomCenter, new Vector2(0f, 150f), new Vector2(1400f, 130f), thoughtFont, 30, TextAnchor.MiddleCenter);
        ThoughtLine thoughts = hud.AddComponent<ThoughtLine>();
        SetupTools.SetField(thoughts, "text", thoughtText);
        AddThought(hud, thoughts, GameAssets.BottlePicked, "Water. Back to the mattress.", 5f);
        AddThought(hud, thoughts, GameAssets.PlayerCaught, "Back in the cell. Whatever I carried is gone.", 5f);
        AddThought(hud, thoughts, GameAssets.LevelWon, "Water. Day 5 is over, and I am still here.", 8f);

        TutorialHint hint = hud.AddComponent<TutorialHint>();
        SetupTools.SetField(hint, "director", director);
        SetupTools.SetField(hint, "thoughts", thoughts);
        SetupTools.SetField(hint, "keysBox", keysBox);
        SetupTools.SetField(hint, "keysText", keysText);
        SetupTools.SetField(hint, "movingArrow", movingArrow);

        // Everything on the HUD goes on the UI layer, as Unity does for a canvas made from the menu.
        foreach (Transform part in hud.GetComponentsInChildren<Transform>(true))
        {
            part.gameObject.layer = LayerMask.NameToLayer("UI");
        }
    }

    private static void BuildHopeBar(Transform hud, Hope hope)
    {
        Image back = AddImage(hud, "Hope Bar", Color.white);
        back.sprite = Resources.Load<Sprite>("UI/BarBack");
        Place(back.rectTransform, TopLeft, new Vector2(40f, -40f), new Vector2(360f, 22f));

        Image fill = AddImage(back.transform, "Fill", HopeColor);
        fill.sprite = Resources.Load<Sprite>("UI/BarFill");
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        Stretch(fill.rectTransform);

        HopeBar bar = back.gameObject.AddComponent<HopeBar>();
        SetupTools.SetField(bar, "hope", hope);
        SetupTools.SetField(bar, "fill", fill);
    }

    /// <summary>The box at the bottom left with the keys of the current tutorial step, and a small arrow that moves.</summary>
    private static GameObject BuildKeysBox(Transform hud, Font font, out Text keysText, out RectTransform movingArrow)
    {
        Image box = AddImage(hud, "Keys Box", PanelColor);
        Place(box.rectTransform, BottomLeft, new Vector2(40f, 40f), new Vector2(620f, 64f));

        Image arrow = AddImage(box.transform, "Moving Arrow", HopeColor);
        arrow.sprite = Resources.Load<Sprite>("UI/Chevron");
        Place(arrow.rectTransform, MiddleLeft, new Vector2(18f, 0f), new Vector2(28f, 28f));
        movingArrow = arrow.rectTransform;

        keysText = AddText(box.transform, "Keys", MiddleLeft, new Vector2(70f, 0f), new Vector2(540f, 50f), font, 26, TextAnchor.MiddleLeft);
        return box.gameObject;
    }

    private static void BuildEyes(GameObject hud)
    {
        // The eyes start shut: the black is fully there until the opening film ends.
        Image black = AddImage(hud.transform, "Eyes", Color.black);
        Stretch(black.rectTransform);
        EyesOpening eyes = hud.AddComponent<EyesOpening>();
        SetupTools.SetField(eyes, "black", black);
        SetupTools.SetField(eyes, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(eyes, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(eyes, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(eyes, "levelWon", GameAssets.LevelWon);
    }

    private static void BuildOpeningScreen(GameObject hud, OpeningFilm film, Font titleFont, Font smallFont)
    {
        Image background = AddImage(hud.transform, "Opening Screen", Color.black);
        Stretch(background.rectTransform);

        RectTransform shaken = SetupTools.Child(background.transform, "Party Lights").AddComponent<RectTransform>();
        Place(shaken, Center, Vector2.zero, Vector2.zero);
        var lights = new Object[PartyLights.Length];
        Sprite glow = Resources.Load<Sprite>("UI/Glow");
        for (int i = 0; i < PartyLights.Length; i++)
        {
            // The lights start invisible. OpeningScreen sets their alpha from the film.
            Color color = PartyLights[i].Color;
            color.a = 0f;
            Image light = AddImage(shaken, "Light " + i, color);
            light.sprite = glow;
            Place(light.rectTransform, Center, PartyLights[i].Position, Vector2.one * PartyLights[i].Size);
            lights[i] = light;
        }

        Text caption = AddText(background.transform, "Caption", Center, Vector2.zero, new Vector2(1500f, 200f), titleFont, 54, TextAnchor.MiddleCenter);
        Text skip = AddText(background.transform, "Skip Hint", BottomRight, new Vector2(-40f, 30f), new Vector2(400f, 40f), smallFont, 22, TextAnchor.LowerRight);
        skip.text = SkipText;
        skip.color = QuietTextColor;

        OpeningScreen screen = hud.AddComponent<OpeningScreen>();
        SetupTools.SetField(screen, "film", film);
        SetupTools.SetField(screen, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(screen, "screen", background.gameObject);
        SetupTools.SetField(screen, "background", background);
        SetupTools.SetField(screen, "caption", caption);
        SetupTools.SetField(screen, "skipHint", skip);
        SetupTools.SetField(screen, "shaken", shaken);
        SetupTools.SetArray(screen, "partyLights", lights);
    }

    private static void AddThought(GameObject hud, ThoughtLine line, GameEvent gameEvent, string thought, float seconds)
    {
        ThoughtOnEvent onEvent = hud.AddComponent<ThoughtOnEvent>();
        SetupTools.SetField(onEvent, "gameEvent", gameEvent);
        SetupTools.SetField(onEvent, "line", line);
        var fields = new SerializedObject(onEvent);
        fields.FindProperty("thought").stringValue = thought;
        fields.FindProperty("seconds").floatValue = seconds;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Image AddImage(Transform parent, string name, Color color)
    {
        Image image = SetupTools.Child(parent, name).AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false; // Nothing on the HUD is clicked.
        return image;
    }

    private static Text AddText(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Font font, int fontSize, TextAnchor alignment)
    {
        Text text = SetupTools.Child(parent, name).AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = TextColor;
        text.raycastTarget = false;
        Place(text.rectTransform, anchor, position, size);
        return text;
    }

    /// <summary>Puts a UI rectangle at a distance from an anchor point of its parent. The pivot is the same point of the rectangle.</summary>
    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    /// <summary>Makes a UI rectangle cover its whole parent.</summary>
    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
