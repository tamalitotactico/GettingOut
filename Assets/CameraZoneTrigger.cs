using UnityEngine;
using Unity.Cinemachine;

public class CameraZoneTrigger : MonoBehaviour
{
    public CinemachineCamera zoneCamera; // Nueva clase en Cinemachine 3.x
    public int zonePriority = 20; 
    public bool revertOnExit = true;

    private int originalPriority;

    void Start()
    {
        if (zoneCamera != null)
            originalPriority = zoneCamera.Priority;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && zoneCamera != null)
        {
            zoneCamera.Priority = zonePriority;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && zoneCamera != null && revertOnExit)
        {
            zoneCamera.Priority = originalPriority;
        }
    }
}
