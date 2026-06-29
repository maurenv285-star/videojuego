using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float velocidad = 5f;
    public int vida = 3;

    public float fuerzaSalto = 10f; 
    public float fuerzaDobleSalto = 6f;
    public float fuerzaRebote = 6f; 
    public float longitudRaycast = 0.1f; 
    public LayerMask capaSuelo; 

    private bool enSuelo; 
    private bool recibiendoDanio;
    private bool atacando;
    public bool muerto;

    private Rigidbody2D rb; 
    private Vector3 respawnPoint;

    public Animator animator;

    // --- Power-Ups ---
    private bool dobleSaltoActivo = false;
    private bool invulnerable = false;
    private int saltosDisponibles = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        respawnPoint = transform.position;
    }

    void Update()
    {
        if (!muerto)
        {
            if (!atacando)
            {
                Movimiento();

                RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);
                enSuelo = hit.collider != null;

                // --- SALTO ---
                if (Input.GetKeyDown(KeyCode.Space) && !recibiendoDanio)
                {
                    if (enSuelo)
                    {
                        rb.velocity = new Vector2(rb.velocity.x, 0);
                        rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);

                        // 🔊 SONIDO SALTO
                        AudioManager.instance.PlaySound(AudioManager.instance.salto);

                        saltosDisponibles = dobleSaltoActivo ? 1 : 0;
                    }
                    else if (dobleSaltoActivo && saltosDisponibles > 0)
                    {
                        rb.velocity = new Vector2(rb.velocity.x, 0);
                        rb.AddForce(Vector2.up * fuerzaDobleSalto, ForceMode2D.Impulse);

                        // 🔊 SONIDO DOBLE SALTO
                        AudioManager.instance.PlaySound(AudioManager.instance.salto);

                        saltosDisponibles--;
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Z) && !atacando && enSuelo)
            {
                Atacando();
            }
        }
        
        animator.SetBool("ensuelo", enSuelo);
        animator.SetBool("recibeDanio", recibiendoDanio);
        animator.SetBool("Atacando", atacando);
        animator.SetBool("muerto", muerto);
    }

    public void Movimiento()
    {
        float velocidadX = Input.GetAxis("Horizontal") * Time.deltaTime * velocidad;

        animator.SetFloat("movement", velocidadX * velocidad);

        if (velocidadX < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        if (velocidadX > 0)
            transform.localScale = new Vector3(1, 1, 1);

        Vector3 posicion = transform.position;

        if (!recibiendoDanio)
            transform.position = new Vector3(velocidadX + posicion.x, posicion.y, posicion.z);
    }

    public void RecibeDanio(Vector2 direccion, int cantDanio)
    {
        if (!recibiendoDanio && !invulnerable)
        {
            recibiendoDanio = true;
            vida -= cantDanio;

            // 🔊 SONIDO DAÑO
            AudioManager.instance.PlaySound(AudioManager.instance.danio);

            GameManager.instance.RestarVida();

            if (GameManager.instance.vidas <= 0)
            {
                muerto = true;
                SceneManager.LoadScene("GameOver");
            }
            else
            {
                Respawn();
            }
        }
    }

    public void Respawn()
    {
        transform.position = respawnPoint;
        muerto = false;
        recibiendoDanio = false;
        rb.velocity = Vector2.zero;
    }

    public void SetRespawnPoint(Vector3 newPoint)
    {
        respawnPoint = newPoint;
    }

    public void DesactivaDanio()
    {
        recibiendoDanio = false;
        rb.velocity = Vector2.zero;
    }

    public void Atacando()
    {
        atacando = true;
    }

    public void DesactivaAtaque()
    {
        atacando = false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * longitudRaycast);
    }

    public void ActivarDobleSalto()
    {
        dobleSaltoActivo = true;
        saltosDisponibles = 1;
    }

    public IEnumerator InvulnerableCoroutine(float duracion)
    {
        invulnerable = true;
        yield return new WaitForSeconds(duracion);
        invulnerable = false;

        HUDController hud = FindObjectOfType<HUDController>();
        if (hud != null) hud.OcultarPowerUp();
    }
}