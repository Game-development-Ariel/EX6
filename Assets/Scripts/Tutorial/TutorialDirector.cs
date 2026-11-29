using System;
using UnityEngine;

/// <summary>
/// Runs the tutorial: one step at a time, in order. When the current step is done it starts the next.
/// It starts when the hero wakes up. The hint on the HUD and the arrow listen to StepStarted.
/// </summary>
public class TutorialDirector : MonoBehaviour
{
    [Tooltip("The steps in order. They are scripts on child objects")]
    [SerializeField] private TutorialStep[] steps;

    [SerializeField] private GameEvent heroAwake;

    // -1 until the hero wakes up.
    private int current = -1;

    /// <summary>Raised when a step starts. After the last step it is raised once with null: nothing left to teach.</summary>
    public event Action<TutorialStep> StepStarted;

    private void OnEnable()
    {
        heroAwake.Subscribe(StartFirstStep);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(StartFirstStep);
    }

    private void StartFirstStep()
    {
        StartStep(0);
    }

    private void Update()
    {
        bool isRunning = current >= 0 && current < steps.Length;
        if (isRunning && steps[current].IsDone)
        {
            StartStep(current + 1);
        }
    }

    private void StartStep(int index)
    {
        current = index;
        if (current < steps.Length)
        {
            steps[current].Begin();
            StepStarted?.Invoke(steps[current]);
        }
        else
        {
            StepStarted?.Invoke(null);
        }
    }
}
