using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform player; 
    public float detectionRadius = 5.0f; 
    public float speed = 2.0f;
    public float fuerzaRebote = 6f;
    public float fuerzaReboteJugador = 6f; // 👈 rebote al saltar encima
    public int vida = 3;

    public bool usarMovimiento = true;

    private Rigidbody2D rb;
    private Vector2 movement;
    private bool enMovimiento;
    private bool muerto;
    private bool recibiendoDanio;
    private bool playerVivo;

    private Animator animator;

    void Start()
    {
        playerVivo = true;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (playerVivo && !muerto)
        {
            if (usarMovimiento)
            {
                Movimiento();
            }
        }

        animator.SetBool("enMovimiento", enMovimiento);
        animator.SetBool("muerto", muerto);
    }

    private void Movimiento()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < detectionRadius)
        {
            Vector2 direction = (player.position - transform.position).normalized;

            if (direction.x < 0)
                transform.localScale = new Vector3(-1, 1, 1);
            if (direction.x > 0)
                transform.localScale = new Vector3(1, 1, 1);

            movement = new Vector2(direction.x, 0);
            enMovimiento = true;
        }
        else
        {
            movement = Vector2.zero;
            enMovimiento = false;
        }

        if (!recibiendoDanio)
            rb.MovePosition(rb.position + movement * speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController playerScript = collision.gameObject.GetComponent<PlayerController>();

            if (playerScript == null) return;

            // 👇 DETECTAR SI VIENE DESDE ARRIBA
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y <= -0.5f)
                {
                    // 💀 enemigo muere
                    RecibeDanio(transform.position, vida);

                    // 🚀 rebote del jugador
                    Rigidbody2D rbPlayer = collision.gameObject.GetComponent<Rigidbody2D>();
                    rbPlayer.velocity = new Vector2(rbPlayer.velocity.x, 0);
                    rbPlayer.AddForce(Vector2.up * fuerzaReboteJugador, ForceMode2D.Impulse);

                    // 🔊 sonido (opcional)
                    if (AudioManager.instance != null)
                        AudioManager.instance.PlaySound(AudioManager.instance.enemigo);

                    // ⭐ puntos (opcional)
                    GameManager.instance.puntaje += 20;

                    return;
                }
            }

            // ❌ si NO viene desde arriba → daño al jugador
            Vector2 direccionDanio = new Vector2(transform.position.x, 0);
            playerScript.RecibeDanio(direccionDanio, 1);

            playerVivo = !playerScript.muerto;

            if (!playerVivo)
                enMovimiento = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Espada"))
        {
            Vector2 direccionDanio = new Vector2(collision.transform.position.x, 0);
            RecibeDanio(direccionDanio, 1);
        }
    }

    public void RecibeDanio(Vector2 direccion, int cantDanio)
    {
        if (!recibiendoDanio && !muerto)
        {
            recibiendoDanio = true;
            vida -= cantDanio;

            if (vida <= 0)
            {
                muerto = true;
                enMovimiento = false;
                animator.SetBool("muerto", true);

                Invoke(nameof(EliminarCuerpo), 0.5f);
            }
            else
            {
                Vector2 rebote = new Vector2(transform.position.x - direccion.x, 0.2f).normalized;
                rb.AddForce(rebote * fuerzaRebote, ForceMode2D.Impulse);
                StartCoroutine(DesactivaDanio());
            }
        }
    }

    IEnumerator DesactivaDanio()
    {
        yield return new WaitForSeconds(0.4f);
        recibiendoDanio = false;
        rb.velocity = Vector2.zero;
    }

    public void EliminarCuerpo()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}