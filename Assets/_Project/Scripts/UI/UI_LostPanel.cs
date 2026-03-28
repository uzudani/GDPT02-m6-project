using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_LostPanel : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject _panel;
    [SerializeField] private int _gameSceneIndex = 1;
    [SerializeField] private int _mainMenuSceneIndex = 0;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip _loseSound;

    private void Start()
    {
        _panel.SetActive(false);
    }

    public void ShowLost()
    {
        if (_panel.activeSelf) return; // Evito di richiamare inutilmente

        _panel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (AudioManager.Instance != null && _loseSound != null)
        {
            AudioManager.Instance.PlaySFX(_loseSound);
        }
    }

    public void OnRetry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_gameSceneIndex);
    }

    public void OnExitButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneIndex);
    }
}
