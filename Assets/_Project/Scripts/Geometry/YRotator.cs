using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class YRotator : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] protected float _rotationSpeed = 30f;

    protected virtual void FixedUpdate()
    {
        RotateY();
    }

    protected void RotateY()
    {
        transform.Rotate(0f, _rotationSpeed * Time.deltaTime, 0f);
    }
}