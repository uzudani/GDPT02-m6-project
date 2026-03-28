using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_VictoryPanel : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private VictoryTrigger _victoryPlatform;

    [Header("Settings")]
    [SerializeField] private GameObject _panel;
    [SerializeField] private int _gameSceneIndex = 1;
    [SerializeField] private int _mainMenuSceneIndex = 0;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip _victoryMusic;

    private void OnEnable()
    {
        if (_victoryPlatform != null)
        {
            _victoryPlatform.OnPlatformReached += ShowVictory;
        }
    }

    private void OnDisable()
    {
        if (_victoryPlatform != null)
        {
            _victoryPlatform.OnPlatformReached -= ShowVictory;
        }
    }
    private void ShowVictory()
    {
        _panel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (AudioManager.Instance != null && _victoryMusic != null)
        {
            AudioManager.Instance.PlaySFX(_victoryMusic);
        }
    }

    public void OnNewGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_gameSceneIndex);
    }

    public void OnExixButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneIndex);
    }
}
