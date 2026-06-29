using UnityEngine;

public class Moneda1 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.instance.PlaySound(AudioManager.instance.moneda);

            GameManager.instance.SumarMoneda();
            Destroy(gameObject);
        }
    }

}
