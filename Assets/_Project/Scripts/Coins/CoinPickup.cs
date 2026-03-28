using UnityEngine;

public class CoinPickup : PickupBase
{
    [Header("Coin Settings")]
    [SerializeField] private int _amount = 1;

    protected override void ApplyEffect(PlayerStats playerStats)
    {
        playerStats.AddCoins(_amount);
    }
}
