using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;   // referencia única

    public int vidas = 3;
    public int puntaje = 0;
    public int monedas = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RestarVida()
    {
        vidas--;
        if (vidas <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    public void SumarMoneda()
    {
        monedas++;
        puntaje += 10;
    }
}
