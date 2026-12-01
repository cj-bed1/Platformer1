using UnityEngine;
using UnityEngine.InputSystem;

public class player_script : MonoBehaviour
{
    
    public hook_script hook;
    public blink_script blink;
    public Rigidbody2D rb;
    public Transform groundCheck;
    public LayerMask groundLayer;
    
    public float movementSpeed = 8f;
    public float acceleration = 60f;
    public float deceleration = 70f;
    public float airControl = 0.4f;
    public float jumpForce = 14f;
    public float jumpCutMultiplier = 0.5f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.1f;
    public float fallGravityMultiplier = 2f;
    public float fastFallGravityMultiplier = 3f;
    public float maxFallSpeed = 20f;
    public float groundCheckRadius = 0.2f;
    public bool wAlsoJumps = true;
    public float sprintMultiplier = 1.5f;

    float baseGravity;
    float moveInput;
    bool holdingDown;
    bool isGrounded;
    float coyoteCounter;
    float jumpBufferCounter;
    bool facingRight = true;
    public int maxAirJumps = 1;
    int airJumpsUsed;
    bool isSprinting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baseGravity = rb.gravityScale;
    }

    // Update is called once per frame
    void Update()
    {
        var kb = Keyboard.current;

        moveInput = 0f;
        if (kb.aKey.isPressed)
        {
            moveInput = -1f;
        }
        if (kb.dKey.isPressed)
        {
            moveInput = 1f;
        }

        holdingDown = kb.sKey.isPressed;

        isSprinting = kb.leftShiftKey.isPressed;

        if (isSprinting)
        {
            moveInput *= sprintMultiplier;
        }

        bool jumpPressed = kb.spaceKey.wasPressedThisFrame;
        bool jumpReleased = kb.spaceKey.wasReleasedThisFrame;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) && rb.linearVelocity.y <= 0.01f;

        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
        } else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (jumpPressed)
        {
            jumpBufferCounter = jumpBufferTime;
        } else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (isGrounded)
        {
            airJumpsUsed = 0;
        }

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        } else if (jumpPressed && airJumpsUsed < maxAirJumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            airJumpsUsed++;
        }

        if (jumpReleased && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }

        if (moveInput > 0f && !facingRight)
        {
            Flip();
        } else if (moveInput < 0f && facingRight)
        {
            Flip();
        }
    }

    void FixedUpdate()
    {
        if (blink.isBlinking)
        {
            return;
        }
        float targetSpeed = moveInput * movementSpeed;
        float rate = moveInput != 0f ? acceleration : deceleration;
        if (!isGrounded)
        {
            rate *= airControl;
        }
        
        float newX = rb.linearVelocity.x;
        if (!hook.isAttached)
        {
            newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
        }
        
        if (rb.linearVelocity.y < 0f && !hook.isAttached)
        {
            rb.gravityScale = baseGravity * (holdingDown ? fastFallGravityMultiplier : fallGravityMultiplier);
        } else
        {
            rb.gravityScale = baseGravity;
        }

        float newY = Mathf.Max(rb.linearVelocity.y, -maxFallSpeed);
        rb.linearVelocity = new Vector2(newX, newY);
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 s = transform.localScale;
        s.x *= -1f;
        transform.localScale = s;
    }
}
