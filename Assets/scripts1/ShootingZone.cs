using UnityEngine;

public class ShootingZone : MonoBehaviour
{
  
    public static bool playerInsideZone = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInsideZone = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInsideZone = false;
    }
}