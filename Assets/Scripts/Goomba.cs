using UnityEngine;

public class Goomba : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 3f;

    private Vector3 startPos;
    private int dir = 1;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Translate(Vector3.forward * dir * speed * Time.deltaTime);

        if (Vector3.Distance(startPos, transform.position) > distance)
        {
            dir *= -1;
            transform.Rotate(0, 180, 0);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject); // muerte simple
        }
    }
}
