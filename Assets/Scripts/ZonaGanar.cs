using UnityEngine;

public class ZonaGanar : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.Ganar();
        }
    }
}