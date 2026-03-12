using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int vidas = 3;
    public Image[] corazones;
    public Sprite corazonLleno;
    public Sprite corazonVacio;

    void UpdateHearts()
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (i < vidas)
            {
                corazones[i].sprite = corazonLleno;
            }
            else
            {
                corazones[i].sprite = corazonVacio;
            }
        }
    }

    void Start()
    {
        UpdateHearts();
    }

    public void PerderVida()
    {
        vidas--;
        UpdateHearts();

        if (vidas <= 0)
        {
            SceneManager.LoadScene("Perder");
        }
    }

    public void Ganar()
    {
        SceneManager.LoadScene("Ganar");
    }
}