using UnityEngine;

/// <summary>
/// One step of the tutorial: what the hero thinks, which keys the player should use, where the arrow points,
/// and (in the scripts that inherit from it) when the step is done.
/// </summary>
public abstract class TutorialStep : MonoBehaviour
{
    [Tooltip("The hero's thought that is shown when the step starts")]
    [TextArea]
    [SerializeField] private string thought;

    [Tooltip("The keys to use in this step, for example: W A S D  walk")]
    [SerializeField] private string keys;

    [Tooltip("The place the moving arrow points at. Empty for no arrow")]
    [SerializeField] private Transform arrowTarget;

    public string Thought => thought;
    public string Keys => keys;
    public Transform ArrowTarget => arrowTarget;

    /// <summary>True when the player did what the step asks. The director then moves to the next step.</summary>
    public abstract bool IsDone { get; }

    /// <summary>Called once when the step becomes the current one.</summary>
    public virtual void Begin()
    {
    }
}
