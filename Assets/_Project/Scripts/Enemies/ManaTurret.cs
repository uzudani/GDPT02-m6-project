using UnityEngine;

public class ManaTurret : MonoBehaviour
{
    [Header("References Settings")]
    [SerializeField] private Transform _firePoint;
    [SerializeField] private Transform _target;
    [SerializeField] private GameObject _bulletPrefab;

    [Header("Main Settings")]
    [SerializeField] private float _detectionRange = 15f;
    [SerializeField] private float _fireRate = 0.5f;
    [SerializeField] private float _rotationSpeed = 15f;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _audioFire;

    private float nextFireTime;

    private void Update()
    {
        if (!_target) return;
        float distance = Vector3.Distance(transform.position, _target.position);
        if (distance < _detectionRange)
        {
            AimTarget();
            ShootLogic();
        }
    }

    private void AimTarget()
    {
        Vector3 direction = (_target.position - _firePoint.position).normalized;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }

    private void ShootLogic()
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + _fireRate;

        Instantiate(_bulletPrefab, _firePoint.position, _firePoint.rotation);

        if (_audioSource != null && _audioFire != null)
        {
            _audioSource.PlayOneShot(_audioFire);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
    }
}