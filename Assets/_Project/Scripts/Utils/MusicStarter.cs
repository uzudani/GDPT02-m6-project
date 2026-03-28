using UnityEngine;

public class MusicStarter : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip _sceneMusic;

    private void Start()
    {
        if (AudioManager.Instance != null && _sceneMusic != null)
        {
            AudioManager.Instance.PlayMusic(_sceneMusic);
        }
    }
}
