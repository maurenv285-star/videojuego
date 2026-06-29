using UnityEngine;

public abstract class PowerUpBase : MonoBehaviour
{
    public float fallSpeed = 2f;

    void Update()
    {
        // Hace que el power-up caiga hacia abajo

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.instance.PlaySound(AudioManager.instance.powerup);
            ApplyEffect(other.GetComponent<PlayerController>());
            Destroy(gameObject); // se destruye al recogerlo
        }
    }

    // Cada power-up tendrá su propio efecto
    protected abstract void ApplyEffect(PlayerController player);
}
