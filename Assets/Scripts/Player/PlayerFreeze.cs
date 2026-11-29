using UnityEngine;

/// <summary>
/// The hero can't walk or look around during the opening film, and again after the stage ends.
/// It turns his movement scripts on when he wakes up and off when the stage is won.
/// </summary>
public class PlayerFreeze : MonoBehaviour
{
    [SerializeField] private FirstPersonMovement movement;
    [SerializeField] private MouseLook look;

    [Tooltip("Raised when the eyes are open after the opening. From then the player controls the hero")]
    [SerializeField] private GameEvent heroAwake;

    [SerializeField] private GameEvent levelWon;

    private void Awake()
    {
        SetFrozen(true);
    }

    private void OnEnable()
    {
        heroAwake.Subscribe(Release);
        levelWon.Subscribe(Freeze);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(Release);
        levelWon.Unsubscribe(Freeze);
    }

    private void Release()
    {
        SetFrozen(false);
    }

    private void Freeze()
    {
        SetFrozen(true);
    }

    private void SetFrozen(bool frozen)
    {
        movement.enabled = !frozen;
        look.enabled = !frozen;
    }
}
