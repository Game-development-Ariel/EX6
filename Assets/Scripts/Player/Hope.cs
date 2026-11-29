using System;
using UnityEngine;

/// <summary>
/// The hero's hope, from 0 to the maximum. It is the "life" of the game: being caught lowers it, and water raises it.
/// In stage 1 it never goes below a floor (25 in the design), so the first stage can't be lost.
/// </summary>
public class Hope : MonoBehaviour
{
    [SerializeField] private int maximum = 100;

    [Tooltip("The hope when the stage starts. Stage 1 starts at 30, after the frozen days")]
    [SerializeField] private int atStart = 30;

    [Tooltip("The hope never goes below this number in this stage")]
    [SerializeField] private int floor = 25;

    public int Current { get; private set; }
    public int Maximum => maximum;

    /// <summary>The hope as a part of the maximum, from 0 to 1.</summary>
    public float Part => (float)Current / maximum;

    /// <summary>Raised after every change, so the hope bar can follow.</summary>
    public event Action Changed;

    private void Awake()
    {
        Current = atStart;
    }

    public void Add(int amount)
    {
        Set(Current + amount);
    }

    public void Lose(int amount)
    {
        Set(Current - amount);
    }

    private void Set(int value)
    {
        Current = Mathf.Clamp(value, floor, maximum);
        Changed?.Invoke();
    }
}
