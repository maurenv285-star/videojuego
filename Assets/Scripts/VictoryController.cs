using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryController : MonoBehaviour
{
    public void SiguienteNivel()
    {
        SceneManager.LoadScene("Level_2"); // siguiente nivel
    }

    public void VolverMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
