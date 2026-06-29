using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 2f;

    private Vector3 objetivo;

    void Start()
    {
        objetivo = puntoB.position;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);

        if (Vector2.Distance(transform.position, objetivo) < 0.1f)
        {
            if (objetivo == puntoA.position)
                objetivo = puntoB.position;
            else
                objetivo = puntoA.position;

            Flip();
        }
    }

    void Flip()
    {
        transform.localScale = new Vector3(-transform.localScale.x, 1, 1);
    }
}