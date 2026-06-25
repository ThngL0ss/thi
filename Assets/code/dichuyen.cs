using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Move")]
    public float speed = 5f;
    public float jumpForce = 8f;

    private Rigidbody2D rb;
    private Animator anim;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool isGrounded;

    [Header("Dash Settings")]
    public float dashSpeed = 15f;
    public float dashTime = 0.15f;
    public float dashCooldown = 1f;

    private bool isDashing = false;
    private bool canDash = true;
    private float originalGravity;

    [Header("Ladder")]
    public float climbSpeed = 4f;

    private bool isNearLadder = false;
    private bool isClimbing = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        originalGravity = rb.gravityScale;
    }

    void Update()
    {
        CheckGrounded();
        UpdateAnimations();

        if (isDashing) return;

        // ===== Leo thang =====
        if (isNearLadder && Input.GetKeyDown(KeyCode.E))
        {
            isClimbing = !isClimbing;

            if (!isClimbing)
            {
                rb.gravityScale = originalGravity;
            }
        }

        if (isClimbing)
        {
            float vertical = Input.GetAxisRaw("Vertical");

            rb.gravityScale = 0;

            rb.linearVelocity = new Vector2(
                0,
                vertical * climbSpeed
            );

            anim.SetFloat("Speed", Mathf.Abs(vertical));

            return;
        }
        else
        {
            rb.gravityScale = originalGravity;
        }

        // ===== Di chuyển =====
        float move = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity =
            new Vector2(move * speed, rb.linearVelocity.y);

        anim.SetFloat("Speed", Mathf.Abs(move));

        // Lật nhân vật
        if (move > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (move < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        // ===== Nhảy =====
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity =
                new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // ===== Dash =====
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;

        anim.SetTrigger("Dash");

        float dashDirection = transform.localScale.x;

        rb.gravityScale = 0f;

        rb.linearVelocity =
            new Vector2(dashDirection * dashSpeed, 0f);

        yield return new WaitForSeconds(dashTime);

        rb.gravityScale = originalGravity;

        rb.linearVelocity =
            new Vector2(0f, rb.linearVelocity.y);

        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);

        canDash = true;
    }

    private void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    private void UpdateAnimations()
    {
        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("isClimbing", isClimbing);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            isNearLadder = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            isNearLadder = false;
            isClimbing = false;

            rb.gravityScale = originalGravity;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
   
}