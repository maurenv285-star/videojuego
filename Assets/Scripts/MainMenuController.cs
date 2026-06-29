using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Level_1");
    }

    public void Salir()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // detiene el Play en el editor
        #else
            Application.Quit(); // cierra el juego en build
        #endif
    }
}
