using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    public float fallDelay = 0.5f;     // Tiempo antes de caer
    public float destroyDelay = 2f;    // Tiempo antes de desaparecer

    private bool activated = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // No cae hasta que se active
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!activated && collision.gameObject.CompareTag("Player"))
        {
            activated = true;
            Invoke("DropPlatform", fallDelay);
        }
    }

    void DropPlatform()
    {
        rb.isKinematic = false; // Activa la gravedad
        Destroy(gameObject, destroyDelay);
    }
}