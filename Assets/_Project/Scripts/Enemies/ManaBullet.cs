using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManaBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _speed = 20f;
    [SerializeField] private float _bulletLifeTime = 2.5f;

    private Rigidbody _rb;

    private void Awake()
    {
        CheckComponents();
    }

    private void Start()
    {
        BulletLogic();
    }

    private void CheckComponents()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void BulletLogic()
    {
        _rb.velocity = transform.forward * _speed;
        Destroy (gameObject, _bulletLifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        LifeController target = other.GetComponent<LifeController>();
        if (target) target.TakeDamage(_damage);

        Destroy(gameObject);
    }
}
