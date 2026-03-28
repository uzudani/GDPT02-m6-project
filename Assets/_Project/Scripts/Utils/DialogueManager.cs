using Ink.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private GameObject _uiCanvas;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Button[] _buttons;

    private Story _story;

    public bool IsDialoguePlaying { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        _uiCanvas.SetActive(false);
        IsDialoguePlaying = false;
    }

    private void Update()
    {
        if (!IsDialoguePlaying) return;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ExitDialogueMode();
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (_story != null && _story.currentChoices.Count == 0)
            {
                CheckStory();
            }
        }
    }

    public void EnterDialogueMode(TextAsset inkJson)
    {
        if (IsDialoguePlaying) return;

        _story = new Story(inkJson.text);
        IsDialoguePlaying = true;
        _uiCanvas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        CheckStory();
    }

    public void CheckStory()
    {
        if (_story == null) return;

        if (!_story.canContinue && _story.currentChoices.Count == 0)
        {
            ExitDialogueMode();
            return;
        }

        if (_story.canContinue)
        {
            _text.SetText(_story.Continue());
        }

        foreach (var button in _buttons)
        {
            button.gameObject.SetActive(false);
            button.onClick.RemoveAllListeners();
        }

        AssociateTextButton();
    }

    public void AssociateTextButton()
    {
        int choiceCount = _story.currentChoices.Count;

        for (int i = 0; i < _buttons.Length && i < choiceCount; i++)
        {
            _buttons[i].gameObject.SetActive(true);

            TMP_Text textButton = _buttons[i].GetComponentInChildren<TMP_Text>();

            if (textButton == null) continue;
            textButton.SetText(_story.currentChoices[i].text);

            int choiceIndex = _story.currentChoices[i].index;

            _buttons[i].onClick.AddListener(() =>
            {
                _story.ChooseChoiceIndex(choiceIndex);
                CheckStory();
            });
        }
    }
    private void ExitDialogueMode()
    {
        IsDialoguePlaying = false;
        _uiCanvas.SetActive(false);
        _text.SetText(string.Empty);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
