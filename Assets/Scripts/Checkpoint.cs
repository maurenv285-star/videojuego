using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Algo tocó el checkpoint");

        if (collision.CompareTag("Player"))
        {
            Debug.Log("Es el jugador");

            PlayerController player = collision.GetComponent<PlayerController>();
            player.SetRespawnPoint(transform.position);
        }
    }
}
