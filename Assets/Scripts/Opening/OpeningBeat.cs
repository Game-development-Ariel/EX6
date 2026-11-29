using System;
using UnityEngine;

/// <summary>
/// One part of the opening film: when it starts and what the screen and the sound do during it.
/// The film is a list of these, so the timing is changed in the Inspector and not in code.
/// </summary>
[Serializable]
public class OpeningBeat
{
    [Tooltip("A name for the Inspector only")]
    public string name;

    [Tooltip("When this part starts, in seconds from the start of the film. It lasts until the next part starts")]
    public float startSecond;

    [Tooltip("Words in the middle of the screen. Empty for none")]
    public string caption;

    [Tooltip("The color behind everything")]
    public Color background = Color.black;

    [Tooltip("How strong the blurred party lights are, from 0 (off) to 1")]
    [Range(0f, 1f)] public float partyLights;

    [Tooltip("How hard the picture shakes, from 0 (still) to 1")]
    [Range(0f, 1f)] public float shake;

    [Tooltip("How loud the party music is, from 0 (cut) to 1")]
    [Range(0f, 1f)] public float musicVolume;

    [Tooltip("A sound that loops during this part, like breathing. Empty for none")]
    public AudioClip loopingSound;
}
