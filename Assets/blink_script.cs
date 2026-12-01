using UnityEngine;
using UnityEngine.InputSystem;

public class blink_script : MonoBehaviour
{
    public float blinkSpeed = 40f;
    public float maxRange = 5f;
    public float cooldown = 0.5f;
    public float exitSpeedMultiplier = 0.3f;
    public LayerMask wallLayer;

    public Rigidbody2D rb;
    public BoxCollider2D col;
    public Camera cam;
    public tool_selector tool;

    public enum State
    {
        READY,
        BLINKING,
        COOLDOWN
    }

    public State CurrentState = State.READY;

    private Vector2 blinkDir;
    private float blinkDist; 
    private Vector2 startPos;
    private float blinkTimer;
    private float cooldownTimer;
    private float savedGravity;

    public bool isBlinking => CurrentState == State.BLINKING;

    void Update()
    {
        switch(CurrentState)
        {
            case State.READY:
                if (Mouse.current.leftButton.wasPressedThisFrame && tool.CurrentTool == tool_selector.Tool.Blink)
                {
                    StartBlink();
                }
                break;
            case State.BLINKING:
                break;
            case State.COOLDOWN:
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer <= 0)
                {
                    CurrentState = State.READY;
                }
                break;
        }
    }

    void StartBlink()
    {
        Vector2 mouseWorld = aim_utils.GetMouseWorldPos(Mouse.current.position.ReadValue(), cam);
        startPos = rb.position;
        blinkDir = (mouseWorld - startPos).normalized;

        Vector2 boxSize = (Vector2)col.bounds.size * 0.9f;
        RaycastHit2D hit = Physics2D.BoxCast(startPos, boxSize, 0f, blinkDir, maxRange, wallLayer);
        blinkDist = hit.collider ? hit.distance : maxRange;
        blinkTimer = blinkDist / blinkSpeed + 0.05f;

        savedGravity = rb.gravityScale;
        rb.gravityScale = 0;
        rb.linearVelocity = blinkDir * blinkSpeed;

        CurrentState = State.BLINKING;
    }

    void FixedUpdate()
    {
        if (CurrentState != State.BLINKING)
        {
            return;
        }

        float trav = Vector2.Distance(startPos, rb.position);
        float remaining = blinkDist - trav;
        blinkTimer -= Time.deltaTime;

        if (remaining <= 0.01 || blinkTimer <= 0)
        {
            EndBlink();
            return;
        }

        float speedThisStep = Mathf.Min(blinkSpeed, remaining / Time.deltaTime);
        rb.linearVelocity = blinkDir * speedThisStep;
    }

    void EndBlink()
    {
        rb.gravityScale = savedGravity;
        rb.linearVelocity = blinkDir * blinkSpeed * exitSpeedMultiplier;
        cooldownTimer = cooldown;
        CurrentState = State.COOLDOWN;
    }
}