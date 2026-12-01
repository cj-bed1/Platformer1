using UnityEngine;
using UnityEngine.InputSystem;

public class hook_script : MonoBehaviour
{
    //tunables
    public float hookSpeed = 50f;
    public float maxRange = 9f;
    public float retractSpeed = 70f;

    public LayerMask grappleLayer;

    public Rigidbody2D rb;
    public DistanceJoint2D joint;
    public LineRenderer rope;
    public GameObject hookObject;
    public Camera cam;
    public tool_selector tool;

    public enum State //intialize to IDLE
    {
        IDLE,
        FIRING,
        ATTACHED,
        RETRACTING
    }

    public State CurrentState = State.IDLE;

    //private
    private Vector2 hookPos;
    private Vector2 hookDir;
    private float distanceTraveled;
    private Vector2 anchorPoint;


    void Start()
    {
        joint.enabled = false;
        joint.autoConfigureDistance = false;

        rope.enabled = false;
        hookObject.SetActive(false);

        CurrentState = State.IDLE;
    }

    void Update()
    {
        //Vector2 mouseWorld = GetMouseWorldPos(Mouse.current.position.ReadValue());
        //Debug.DrawLine(transform.position, mouseWorld);

        switch(CurrentState)
        {
            case State.IDLE:
                if (Mouse.current.leftButton.wasPressedThisFrame && tool.CurrentTool == tool_selector.Tool.Grapple)
                {
                    FireHook();
                }
                break;
            
            case State.FIRING:
                if (Mouse.current.leftButton.wasReleasedThisFrame)
                {
                    StartRetract();
                } else
                {
                    UpdateFiring();
                }
                break;

            case State.ATTACHED:
                if (Mouse.current.leftButton.wasReleasedThisFrame)
                {
                    Detach();
                }
                break;
            
            case State.RETRACTING:
                UpdateRetracting();
                break;
        }
    }

    void LateUpdate()
    {
        if (CurrentState == State.IDLE)
        {
            return;
        }

        hookObject.transform.position = hookPos;
    }

    void FireHook()
    {
        Vector2 mouseWorld = aim_utils.GetMouseWorldPos(Mouse.current.position.ReadValue(), cam);
        hookPos = new Vector2(transform.position.x, transform.position.y);
        hookDir = (mouseWorld - hookPos).normalized;
        distanceTraveled = 0;

        rope.enabled = true;
        hookObject.SetActive(true);

        CurrentState = State.FIRING;
    }

    void Attach(Vector2 point)
    {
        anchorPoint = point;
        hookPos = point;

        joint.connectedAnchor = anchorPoint;
        joint.distance = Vector2.Distance(transform.position, anchorPoint);
        joint.enabled = true;

        CurrentState = State.ATTACHED;
    }

    void Detach()
    {
        joint.enabled = false;
        StartRetract();
    }

    void StartRetract()
    {
       CurrentState = State.RETRACTING; 
    }

    void ResetHook()
    {
        hookObject.SetActive(false);
        rope.enabled = false;
        CurrentState = State.IDLE;
    }

    void UpdateFiring()
    {
        float step = hookSpeed * Time.deltaTime;
        Vector2 nextPos = hookPos + hookDir * step;

        RaycastHit2D hit = Physics2D.Linecast(hookPos, nextPos, grappleLayer);

        if (hit.collider != null)
        {
            Attach(hit.point);
            return;
        }

        hookPos = nextPos;
        distanceTraveled += step;

        if (distanceTraveled >= maxRange)
        {
            StartRetract();
        }
    }

    void UpdateRetracting()
    {
        Vector2 playerPos = new Vector2(transform.position.x, transform.position.y);
        hookPos = Vector2.MoveTowards(hookPos, playerPos, retractSpeed * Time.deltaTime);

        if (Vector2.Distance(hookPos, playerPos) < 0.2f)
        {
            ResetHook();
        }
    }

    public void ForceRelease()
    {
        if (CurrentState == State.IDLE)
        {
            return;
        }


        if (CurrentState == State.ATTACHED)
        {
            joint.enabled = false;
        }

        ResetHook();
    }

    public bool isAttached => CurrentState == State.ATTACHED;
    public Vector2 HookPos => hookPos;
}