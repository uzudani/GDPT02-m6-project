using UnityEngine;
using System;

public class UI_NPCDialogue : MonoBehaviour
{
    [SerializeField] private GameObject _interactionImage;

    private void Start()
    {
        _interactionImage.SetActive(false);
    }

    private void OnEnable()
    {
        DialogueTrigger.OnPlayerEnterRange += ShowUI;
        DialogueTrigger.OnPlayerExitRange += HideUI;
    }

    private void OnDisable()
    {
        DialogueTrigger.OnPlayerEnterRange -= ShowUI;
        DialogueTrigger.OnPlayerExitRange -= HideUI;
    }

    private void ShowUI()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialoguePlaying) return;

        if (!_interactionImage.activeSelf)
        {
            _interactionImage.SetActive(true);
        }
    }

    private void HideUI()
    {
        if (_interactionImage.activeSelf)
        {
            _interactionImage.SetActive(false);
        }
    }
}
