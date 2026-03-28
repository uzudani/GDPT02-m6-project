using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingBase : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _offset = 0.15f;
    [SerializeField] private float _speed = 0.1f;

    private Vector3 startPosition;
    private bool floatingUp = true;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        FloatingLogic();
    }

    private void FloatingLogic()
    {
        float nextSpace = _speed * Time.deltaTime;

        if (floatingUp)
        {
            transform.position += Vector3.up * nextSpace;
            if (transform.position.y >= startPosition.y + _offset) floatingUp = false;
        }
        else
        {
            transform .position -= Vector3.up * nextSpace;
            if (transform.position.y <= startPosition.y - _offset) floatingUp = true;
        }
    }
}
