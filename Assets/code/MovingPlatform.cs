using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 target;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        target = pointB.position;
    }

    void FixedUpdate()
    {
        rb.MovePosition(
            Vector2.MoveTowards(
                rb.position,
                target,
                speed * Time.fixedDeltaTime
            )
        );

        if (Vector2.Distance(rb.position, target) < 0.05f)
        {
            target = target == (Vector2)pointA.position
                ? (Vector2)pointB.position
                : (Vector2)pointA.position;
        }
    }
}