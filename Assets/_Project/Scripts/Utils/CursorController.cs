using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorController : MonoBehaviour
{
    private bool _cursorUnlocked = false;


    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _cursorUnlocked = false;
    }

    private void Update()
    {
        CursorLogic();
    }

    // Se il menu e' aperto, il cursore e' libero
    private void CursorLogic()
    {
        if (UI_PauseMenu.IsMenuOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        // Gestisco TAB

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            _cursorUnlocked = !_cursorUnlocked;

            if (_cursorUnlocked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}
