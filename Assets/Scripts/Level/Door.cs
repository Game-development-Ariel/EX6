using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The cell door. When the hero stands close and presses the action key, it swings open on its hinge and stays open.
/// The object with this script is the hinge: it sits at the edge of the door, and the door's shape is its child.
/// </summary>
public class Door : MonoBehaviour
{
    [Tooltip("The hero. The door opens only when he is close")]
    [SerializeField] private Transform hero;

    [SerializeField] private GameEvent doorOpened;

    [Tooltip("How close the hero must stand, in meters")]
    [SerializeField] private float reach = 2.2f;

    [Tooltip("How far the door swings, in degrees")]
    [SerializeField] private float openAngle = 100f;

    [Tooltip("How fast it swings, in degrees per second. A heavy door opens slowly")]
    [SerializeField] private float swingSpeed = 70f;

    [Tooltip("The key that opens the door. E by default")]
    [SerializeField] private InputAction openAction = new InputAction(type: InputActionType.Button);

    private bool isOpen;
    private Quaternion openRotation;

    private void Awake()
    {
        if (openAction.bindings.Count == 0)
        {
            openAction.AddBinding("<Keyboard>/e");
            openAction.AddBinding("<Gamepad>/buttonWest");
        }
        openRotation = transform.rotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    private void OnEnable()
    {
        openAction.Enable();
    }

    private void OnDisable()
    {
        openAction.Disable();
    }

    private void Update()
    {
        if (!isOpen && openAction.WasPressedThisFrame() && Vector3.Distance(hero.position, transform.position) <= reach)
        {
            isOpen = true;
            doorOpened.Raise();
        }
        if (isOpen)
        {
            // RotateTowards never passes the goal, so the door stops exactly at the open angle.
            transform.rotation = Quaternion.RotateTowards(transform.rotation, openRotation, swingSpeed * Time.deltaTime);
        }
    }
}
