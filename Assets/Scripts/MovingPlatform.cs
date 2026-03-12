using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float distancia = 3f;   // Distancia que se moverá a cada lado
    public float velocidad = 2f;   // Velocidad de movimiento

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float movimiento = Mathf.Sin(Time.time * velocidad) * distancia;
        transform.position = posicionInicial + new Vector3(movimiento, 0, 0);
    }
}