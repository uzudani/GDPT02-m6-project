using UnityEngine;

public class PlatformTriggerParent : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        MovingPlatform platform = transform.parent.GetComponent<MovingPlatform>();
        player.SetPlatform(platform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        player.SetPlatform(null);
    }
}
