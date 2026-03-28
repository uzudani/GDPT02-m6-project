using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _damage = 20f;
    [SerializeField] private float _nextDamageTime = 1f;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource _audioSource;

    private bool _inside = false;
    private float _timer = 0f;
    private LifeController _target;

    private void Update()
    {
        DamageTime();
    }

    private void DamageTime()
    {
        if (!_inside || _target == null) return;

        _timer += Time.deltaTime;

        if (_timer >= _nextDamageTime)
        {
            _target.TakeDamage(_damage);
            _timer = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log($"Sei in DAMAGE ZONE!!");

        LifeController life = other.GetComponent<LifeController>();
        if (life)
        {
            _inside = true;
            _target = life;
            _target.TakeDamage(_damage);
            _timer = 0;

            if (_audioSource != null && !_audioSource.isPlaying)
            {
                _audioSource.Play();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log("Sei in safe zone.");

        if (_target != null)
        {
            _inside = false;
            _target = null;
        }

        if (_audioSource != null)
        {
            _audioSource.Stop();
        }
    }
}
