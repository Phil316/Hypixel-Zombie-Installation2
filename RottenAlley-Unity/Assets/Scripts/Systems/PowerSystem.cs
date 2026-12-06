using UnityEngine;
using System;

public class PowerSystem : MonoBehaviour
{
    public static PowerSystem Instance { get; private set; }
    private bool isPowerOn;
    public bool IsPowerOn => isPowerOn;
    public event Action OnPowerActivated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ActivatePower()
    {
        if (isPowerOn) return;
        isPowerOn = true;
        OnPowerActivated?.Invoke();
    }
}
