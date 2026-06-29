using UnityEngine;
using TMPro; // 👈 Importa TextMeshPro

public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI vidasText;
    public TextMeshProUGUI puntajeText;
    public TextMeshProUGUI monedasText;
    public TextMeshProUGUI powerUpText; // 👉 arrastra aquí tu TMP Text

    void Update()
    {
        vidasText.text = "Vidas: " + GameManager.instance.vidas;
        puntajeText.text = "Puntaje: " + GameManager.instance.puntaje;
        monedasText.text = "Monedas: " + GameManager.instance.monedas;
    }

    // --- Métodos para Power-Ups ---
    public void MostrarPowerUp(string nombre)
    {
        powerUpText.text = nombre;
        powerUpText.gameObject.SetActive(true);
    }

    public void OcultarPowerUp()
    {
        powerUpText.gameObject.SetActive(false);
    }
}
