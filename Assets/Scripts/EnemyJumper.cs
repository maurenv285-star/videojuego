using UnityEngine;

public class EnemyJumper : MonoBehaviour
{
    public float fuerzaSalto = 7f;
    public float fuerzaHorizontal = 3f;
    public float tiempoEntreSaltos = 2f;
    public float rangoDeteccion = 5f; // 👈 distancia para detectar al jugador

    public Transform player;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        InvokeRepeating(nameof(Saltar), 1f, tiempoEntreSaltos);
    }

    void Saltar()
    {
        if (rb == null) return;

        // Reinicia velocidad para evitar que se dispare
        rb.velocity = new Vector2(0, 0);

        float direccionX = 0;

        // 👇 AQUÍ ESTÁ LO QUE ME PREGUNTASTE
        if (player != null && Vector2.Distance(transform.position, player.position) < rangoDeteccion)
        {
            // Va hacia el jugador
            if (player.position.x > transform.position.x)
                direccionX = 1;
            else
                direccionX = -1;
        }
        else
        {
            // Se queda en su lugar (salta vertical)
            direccionX = 0;
        }

        Vector2 fuerza = new Vector2(direccionX * fuerzaHorizontal, fuerzaSalto);
        rb.AddForce(fuerza, ForceMode2D.Impulse);
    }
}