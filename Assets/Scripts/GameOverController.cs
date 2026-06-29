// GameOverController.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public void Reintentar()
    {
        GameManager.instance.vidas = 3;
        GameManager.instance.puntaje = 0;
        GameManager.instance.monedas = 0;

        SceneManager.LoadScene("Level_1");
    }

    public void VolverMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
