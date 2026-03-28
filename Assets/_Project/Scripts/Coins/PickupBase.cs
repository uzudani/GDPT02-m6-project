using UnityEngine;

public abstract class PickupBase : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip _audioPickup;

    private void OnTriggerEnter(Collider other)
    {
        PlayerStats playerStats = other.GetComponent<PlayerStats>();
        if (playerStats == null) return;

        ApplyEffect(playerStats);

        if (AudioManager.Instance != null && _audioPickup != null)
        {
            AudioManager.Instance.PlaySFX(_audioPickup);
        }

        gameObject.SetActive(false); // Per salvataggio
    }

    protected abstract void ApplyEffect(PlayerStats playerStats);
}
