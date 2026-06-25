using UnityEngine;

public class EnemyKill : MonoBehaviour
{
    public GameObject enemy;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb =
                other.GetComponent<Rigidbody2D>();

            rb.linearVelocity =
                new Vector2(rb.linearVelocity.x, 8f);

            Destroy(enemy);
        }
    }

}