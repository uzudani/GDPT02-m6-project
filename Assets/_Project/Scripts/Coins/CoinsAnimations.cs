using UnityEngine;

public class CoinsAnimations : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float _rotationSpeed = 50f;

    [Header("Floating")]
    [SerializeField] private float _floatingMove = 0.25f;
    [SerializeField] private float _floatSpeed = 1.5f;

    private float _fromY;

    private void Start()
    {
        _fromY = transform.position.y;
    }
    private void Update()
    {
        CoinsFloating();
        CoinsRotation();
    }
    private void CoinsRotation()
    {
        transform.Rotate(0f, 0f, _rotationSpeed * Time.deltaTime); // In scena ho un cilindro appiattito e ruotato, per questo cambia asse
    }

    private void CoinsFloating()
    {
        float floatingY = _fromY + Mathf.Sin(Time.time * _floatSpeed) * _floatingMove;

        Vector3 position = transform.position;
        position.y = floatingY;
        transform.position = position;
    }
}
