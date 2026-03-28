using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int _maxCoins = 10;
    [SerializeField] private float _startingTime = 60f;

    public event Action<int, int> OnCoinsUpdated;
    public event Action<float> OnTimeUpdated;
    public event Action OnMaxCoinsReached;
    public event Action OnTimeRunOut;

    private int _currentCoins = 0;
    private float _currentTime = 0;
    private bool _isTimerRunning = true;

    // Getter per salvataggio
    public int CurrentCoins => _currentCoins;
    public float CurrentTime => _currentTime;

    private void Start()
    {
        _currentTime = _startingTime;
        OnCoinsUpdated?.Invoke(_currentCoins, _maxCoins);
        OnTimeUpdated?.Invoke(_currentTime);
    }

    private void Update()
    {
        if (_isTimerRunning && _currentTime > 0)
        {
            _currentTime -= Time.deltaTime;
            OnTimeUpdated?.Invoke(_currentTime);

            if (_currentTime <= 0)
            {
                _currentTime = 0;
                _isTimerRunning = false;
                OnTimeRunOut?.Invoke();
            }
        }
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        _currentCoins = Mathf.Clamp(_currentCoins + amount, 0, _maxCoins);

        OnCoinsUpdated?.Invoke(_currentCoins, _maxCoins);

        if (_currentCoins == _maxCoins)
        {
            OnMaxCoinsReached?.Invoke();
        }
    }

    public void AddTime(float timeToAdd)
    {
        if (timeToAdd <= 0) return;

        _currentTime += timeToAdd;

        OnTimeUpdated?.Invoke(_currentTime);
    }
    public void LoadStats(int savedCoins, float savedTime) // Caricamento
    {
        _currentCoins = savedCoins;
        _currentTime = savedTime;

        _isTimerRunning = _currentTime > 0;

        OnCoinsUpdated?.Invoke(_currentCoins, _maxCoins);
        OnTimeUpdated?.Invoke(_currentTime);

        if (_currentCoins >= _maxCoins)
        {
            OnMaxCoinsReached?.Invoke();
        }
    }
}
