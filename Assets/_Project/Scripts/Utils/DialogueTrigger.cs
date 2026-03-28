using UnityEngine;
using System;

public class DialogueTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextAsset _inkJsonAsset;

    private bool _playerInRange;

    public static Action OnPlayerEnterRange;
    public static Action OnPlayerExitRange;

    private void Update()
    {
        DialogueLogic();
    }

    private void DialogueLogic()
    {
        if (_playerInRange && Input.GetKeyDown(KeyCode.E) && !DialogueManager.Instance.IsDialoguePlaying)
        {
            OnPlayerExitRange?.Invoke();
            DialogueManager.Instance.EnterDialogueMode(_inkJsonAsset);
        }

        else if (_playerInRange && !DialogueManager.Instance.IsDialoguePlaying)
        {
            OnPlayerEnterRange?.Invoke();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = true;
            if (!DialogueManager.Instance.IsDialoguePlaying)
            {
                OnPlayerEnterRange?.Invoke();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = false;
            OnPlayerExitRange?.Invoke();
        }
    }
}
