using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private bool movingToB = true;

    void Update()
    {
        if (movingToB)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                pointB.position,
                speed * Time.deltaTime);

            if (Vector2.Distance(transform.position, pointB.position) < 0.1f)
            {
                movingToB = false;
                Flip();
            }
        }
        else
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                pointA.position,
                speed * Time.deltaTime);

            if (Vector2.Distance(transform.position, pointA.position) < 0.1f)
            {
                movingToB = true;
                Flip();
            }
        }
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}