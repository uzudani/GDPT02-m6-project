using System;
using UnityEngine;

public class VictoryTrigger : MonoBehaviour
{
    public event Action OnPlatformReached;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnPlatformReached?.Invoke();
        }
    }
}
