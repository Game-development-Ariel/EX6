using UnityEngine;

/// <summary>
/// The guard's eyes. He sees the hero when the hero is close enough, inside the cone of the flashlight,
/// and no wall is between them. Seeing the hero catches him: it raises PlayerCaught.
/// The rule of the game is "light is being seen", so the cone is the same as the flashlight's light.
/// </summary>
public class GuardVision : MonoBehaviour
{
    [Tooltip("The hero's head (the camera). The guard looks for it")]
    [SerializeField] private Transform target;

    [Tooltip("The flashlight. The eyes take their range and their angle from it, so what is lit is what is seen")]
    [SerializeField] private Light flashlight;

    [Tooltip("The layers that hide the hero: walls and the door")]
    [SerializeField] private LayerMask walls;

    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent heroAwake;

    [Tooltip("Seconds after a catch in which the guard sees nothing, so the hero is taken to his cell and is not caught twice")]
    [SerializeField] private float secondsBlindAfterCatch = 3f;

    private float secondsLeftBlind;

    // Until the hero wakes up the guard sees nothing: the opening film is still playing.
    private bool heroIsAwake;

    private void OnEnable()
    {
        heroAwake.Subscribe(StartLooking);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(StartLooking);
    }

    private void StartLooking()
    {
        heroIsAwake = true;
    }

    private void Update()
    {
        if (secondsLeftBlind > 0f)
        {
            secondsLeftBlind -= Time.deltaTime;
            return;
        }
        if (heroIsAwake && CanSee(target.position))
        {
            secondsLeftBlind = secondsBlindAfterCatch;
            playerCaught.Raise();
        }
    }

    private bool CanSee(Vector3 position)
    {
        Vector3 eyes = flashlight.transform.position;
        Vector3 toTarget = position - eyes;
        if (toTarget.magnitude > flashlight.range)
        {
            return false; // Too far.
        }
        // spotAngle is the full angle of the cone, so half of it is allowed to each side.
        if (Vector3.Angle(flashlight.transform.forward, toTarget) > flashlight.spotAngle / 2f)
        {
            return false; // Outside the cone.
        }
        // Linecast is true when something on the wall layers is on the straight line between the two points.
        return !Physics.Linecast(eyes, position, walls);
    }
}
