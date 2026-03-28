using UnityEngine;

public class FakePlatform : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        gameObject.SetActive(false);
        return;
    }
}
