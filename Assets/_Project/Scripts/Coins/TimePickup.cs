using UnityEngine;

public class TimePickup : PickupBase
{
    [Header("Time Settings")]
    [SerializeField] private float _timeToAdd = 10f;

    protected override void ApplyEffect(PlayerStats playerStats)
    {
        playerStats.AddTime(_timeToAdd);
    }
}
