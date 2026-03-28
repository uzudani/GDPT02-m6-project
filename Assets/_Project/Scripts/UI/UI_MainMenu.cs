using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_MainMenu : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Scene Management")]
    [SerializeField] private int _gameSceneIndex = 1;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip _backgroundMusic;

    private void Start()
    {
        if (AudioManager.Instance != null && _backgroundMusic != null)
        {
            AudioManager.Instance.PlayMusic(_backgroundMusic);
        }
    }

    public void OnNewGameClick()
    {
        Debug.Log("Hai premuto NEW GAME");
        SceneManager.LoadScene(_gameSceneIndex);
    }

    public void OnSaveOptionsClick()
    {
        Debug.Log("Le opzioni sono state salvate");
    }

    public void OnOptionsClick()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void OnReturnClick()
    {
        optionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void OnCreditsClick()
    {
        creditsPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
    }

    public void OnCreditsReturnClick()
    {
        creditsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void OnExitClick()
    {
        Debug.Log("Sei uscito dal gioco");
        Application.Quit();
    }
}
