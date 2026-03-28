using System;
using TMPro;
using UnityEngine;

public class UI_Manager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerStats _playerStats;

    [Header("UI References")]
    [SerializeField] private TMP_Text _coinText;
    [SerializeField] private TMP_Text _timeText;

    [Header("Panels")]
    [SerializeField] private UI_LostPanel _lostPanelScript;

    private void OnEnable()
    {
        if (_playerStats != null)
        {
            _playerStats.OnCoinsUpdated += UpdateCoinText;
            _playerStats.OnTimeUpdated += UpdateTimeText;
        }
    }

    private void OnDisable()
    {
        if (_playerStats != null)
        {
            _playerStats.OnCoinsUpdated -= UpdateCoinText;
            _playerStats.OnTimeUpdated -= UpdateTimeText;
        }
    }

    private void UpdateCoinText(int currentCoins, int maxCoins)
    {
        if (_coinText != null)
        {
            _coinText.SetText("{0} / {1}", currentCoins, maxCoins);
        }
    }

    private void UpdateTimeText(float currentTime)
    {
        if (_timeText == null) return;

        float displayTime = Mathf.Max(currentTime, 0f);

        TimeSpan time = TimeSpan.FromSeconds(displayTime);
        _timeText.SetText("{0:00}:{1:00}", time.Minutes, time.Seconds);

        if (currentTime <= 0)
        {
            if (_lostPanelScript != null)
            {
                _lostPanelScript.ShowLost();
            }
        }
    }
}
