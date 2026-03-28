using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GroundCheck : MonoBehaviour
{
    [Header("Ground-Check Settings")]
    [SerializeField] private float _radious = 0.035f;
    [SerializeField] private LayerMask _groundMask;

    public bool _groundCheck;

    private void Update()
    {
        _groundCheck = GroundChecker();
    }

    private bool GroundChecker()
    {
        return Physics.CheckSphere(transform.position, _radious, _groundMask);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _radious);
    }
}
