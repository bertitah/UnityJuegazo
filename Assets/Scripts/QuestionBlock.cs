using UnityEngine;

public class QuestionBlock : MonoBehaviour
{
    public GameObject itemPrefab; // moneda, power-up, etc
    private bool used = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (used) return;

        // Comprobamos que el jugador golpea desde abajo
        if (collision.contacts[0].normal.y > 0.5f)
        {
            used = true;

            // Pequeña animación de salto
            transform.Translate(Vector3.up * 0.2f);

            if (itemPrefab != null)
            {
                Instantiate(itemPrefab, transform.position + Vector3.up, Quaternion.identity);
            }
        }
    }
}
