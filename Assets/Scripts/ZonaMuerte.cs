using UnityEngine;

public class ZonaMuerte : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.PerderVida();
        }
    }
}