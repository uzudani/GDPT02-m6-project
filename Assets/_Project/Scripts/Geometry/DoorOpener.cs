using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerStats _playerStats;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip _doorOpenSound;

    private void OnEnable()
    {
        if (_playerStats != null)
        {
            _playerStats.OnMaxCoinsReached += OpenDoor;
        }
    }

    private void OnDisable()
    {
        if (_playerStats != null)
        {
            _playerStats.OnMaxCoinsReached -= OpenDoor;
        }
    }

    private void OpenDoor()
    {
        if (AudioManager.Instance != null && _doorOpenSound != null)
        {
            AudioManager.Instance.PlaySFX(_doorOpenSound);
        }
        gameObject.SetActive(false);
    }
}
