using UnityEngine;

/// <summary>
/// A tutorial step that is done when an event is raised, for example DoorOpened or BottlePicked.
/// The event counts even if it was raised before the step started, so a player who runs ahead isn't stuck.
/// </summary>
public class EventStep : TutorialStep
{
    [SerializeField] private GameEvent doneWhenRaised;

    private bool wasRaised;

    public override bool IsDone => wasRaised;

    private void OnEnable()
    {
        doneWhenRaised.Subscribe(Remember);
    }

    private void OnDisable()
    {
        doneWhenRaised.Unsubscribe(Remember);
    }

    private void Remember()
    {
        wasRaised = true;
    }
}
