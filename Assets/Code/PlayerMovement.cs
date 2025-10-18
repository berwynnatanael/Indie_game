using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        // 1. INPUT
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();

        // 2. ANIMATION
        // If the player is moving at all, set isMoving to true. Otherwise, false.
        if (movement.sqrMagnitude > 0)
        {
            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving", false);
        }

        // 3. SPRITE FLIPPING
        // Flip the sprite based on horizontal direction.
        // The character will keep facing the last direction when moving up or down.
        if (movement.x > 0) // Moving Right
        {
            spriteRenderer.flipX = false;
        }
        else if (movement.x < 0) // Moving Left
        {
            spriteRenderer.flipX = true;
        }
    }

    void FixedUpdate()
    {
        // 4. MOVEMENT
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}