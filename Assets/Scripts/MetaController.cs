using UnityEngine;
using UnityEngine.SceneManagement;

public class MetaController : MonoBehaviour
{
    [SerializeField] private string siguienteNivel; // Nombre de la escena a cargar

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Cargar la siguiente escena
            SceneManager.LoadScene(siguienteNivel);
        }
    }
}
