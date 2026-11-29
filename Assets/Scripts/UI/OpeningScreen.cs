using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Draws the opening film: a background color, blurred party lights that pulse with the music, a caption, and a shake.
/// Everything is blurred and without faces, as the design asks. Each part of the film sets how strong every piece is.
/// </summary>
public class OpeningScreen : MonoBehaviour
{
    // A full circle in radians, for the sine wave of the pulse.
    private const float FullCircle = 2f * Mathf.PI;

    [SerializeField] private OpeningFilm film;
    [SerializeField] private GameEvent openingFinished;

    [Tooltip("The object with everything the film draws. It is hidden when the film ends")]
    [SerializeField] private GameObject screen;

    [SerializeField] private Image background;
    [SerializeField] private Text caption;
    [SerializeField] private Text skipHint;

    [Tooltip("The blurred colored lights of the party")]
    [SerializeField] private Image[] partyLights;

    [Tooltip("The part of the screen that shakes: the lights")]
    [SerializeField] private RectTransform shaken;

    [Tooltip("The beat of the party music, in beats per minute. The lights pulse with it")]
    [SerializeField] private float beatsPerMinute = 140f;

    [Tooltip("How fast the screen moves from one part's look to the next, in units per second")]
    [SerializeField] private float changeSpeed = 1.5f;

    [Tooltip("The farthest the picture moves at full shake, in pixels of the reference screen")]
    [SerializeField] private float shakePixels = 40f;

    private OpeningBeat beat;
    private float lightStrength;

    private void OnEnable()
    {
        film.BeatStarted += ShowBeat;
        openingFinished.Subscribe(Hide);
    }

    private void OnDisable()
    {
        film.BeatStarted -= ShowBeat;
        openingFinished.Unsubscribe(Hide);
    }

    private void Start()
    {
        skipHint.enabled = film.CanSkip;
    }

    private void ShowBeat(OpeningBeat newBeat)
    {
        beat = newBeat;
        caption.text = newBeat.caption;
    }

    private void Hide()
    {
        screen.SetActive(false);
    }

    private void Update()
    {
        if (beat == null)
        {
            return;
        }

        float step = changeSpeed * Time.deltaTime;
        background.color = Vector4.MoveTowards(background.color, beat.background, step);
        lightStrength = Mathf.MoveTowards(lightStrength, beat.partyLights, step);

        // The pulse goes between 0.5 and 1, once every beat of the music.
        float beatsPerSecond = beatsPerMinute / 60f;
        float pulse = 0.75f + 0.25f * Mathf.Sin(film.Second * beatsPerSecond * FullCircle);
        for (int i = 0; i < partyLights.Length; i++)
        {
            Color color = partyLights[i].color;
            // Every second light pulses on the off-beat, so the lights look like they dance.
            color.a = lightStrength * (i % 2 == 0 ? pulse : 1.5f - pulse);
            partyLights[i].color = color;
        }

        shaken.anchoredPosition = Random.insideUnitCircle * (beat.shake * shakePixels);
    }
}
