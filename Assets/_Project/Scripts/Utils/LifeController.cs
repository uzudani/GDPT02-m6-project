using UnityEngine;
using UnityEngine.Events;

public class LifeController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _hp;
    [SerializeField] private float _maxHp = 200f;
    [SerializeField] private UnityEvent<float, float> _onHealthChanged;
    [SerializeField] private UnityEvent _onDeath;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip _audioDamage;
    [SerializeField] private AudioClip _audioPain;

    private void Start()
    {
        _hp = _maxHp;
        _onHealthChanged.Invoke(_hp, _maxHp);
    }

    public void TakeDamage(float damage)
    {
        _hp -= damage;

        if (AudioManager.Instance != null)
        {
            if (_audioDamage != null) AudioManager.Instance.PlaySFX(_audioDamage);
            if (_audioPain != null) AudioManager.Instance.PlaySFX(_audioPain);
        }

        if (_hp <= 0)
        {
            _onDeath.Invoke();
            Destroy(gameObject);
        }

        _onHealthChanged?.Invoke(_hp, _maxHp);
    }
}
