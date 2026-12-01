using UnityEngine;

public class rope_script : MonoBehaviour
{
    public int segmentCount = 20;
    public float damping = 0.98f;
    public int constraintIterations = 30;
    public Vector2 gravity = new Vector2(0, -20);
    public float slack = 1.1f;

    public GameObject player;
    public hook_script hook;

    private LineRenderer line;
    private Vector2[] points;
    private Vector2[] oldPoints;
    private bool wasEnabled;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        points = new Vector2[segmentCount];
        oldPoints = new Vector2[segmentCount];
        line.positionCount = segmentCount;
    }

    void LateUpdate()
    {
        if (!line.enabled)
        {
            wasEnabled = false;
            return;
        }

        if (!wasEnabled)
        {
            ResetPoints();
        }

        Simulate(Time.deltaTime);
        ApplyConstraints();
        DrawRope();

        wasEnabled = true;
    }

    void ResetPoints()
    {
        Vector2 playerPos = new Vector2(player.transform.position.x, player.transform.position.y);
        for (int i = 0; i < segmentCount; i++)
        {
            points[i] = playerPos;
            oldPoints[i] = playerPos;
        }
    }

    void Simulate(float dt)
    {
        for (int i = 1; i < segmentCount - 1; i++)
        {
            Vector2 velocity = points[i] - oldPoints[i];
            oldPoints[i] = points[i];
            points[i] += velocity * damping + gravity * dt * dt;
        }
    }

    void ApplyConstraints()
    {
        float segmentLength = GetRopeLength() / (segmentCount - 1);
        int last = segmentCount - 1;

        Vector2 playerPos = new Vector2(player.transform.position.x, player.transform.position.y);

        for (int i = 0; i < constraintIterations; i++)
        {
            points[0] = playerPos;
            points[last] = hook.HookPos;

            for (int j = 0; j < segmentCount - 1; j++)
            {
                Vector2 delta = points[j + 1] - points[j];
                float dist = delta.magnitude;
                if (dist == 0)
                {
                    continue;
                }
                float error = dist - segmentLength;
                Vector2 correction = delta.normalized * error;

                if (j == 0)
                {
                    points[j+1] -= correction;
                } else if (j+1 == last)
                {
                    points[j] += correction;
                } else
                {
                    points[j] += correction * 0.5f;
                    points[j+1] -= correction * 0.5f;
                }
            }
        }
    }

    void DrawRope()
    {
        for (int i = 0; i < segmentCount; i++)
        {
            line.SetPosition(i, points[i]);
        }
    }

    float GetRopeLength()
    {
        Vector2 playerPos = new Vector2(player.transform.position.x, player.transform.position.y);
        if (hook.isAttached)
        {
            return hook.joint.distance * slack;
        } else
        {
            return Vector2.Distance(playerPos, hook.HookPos) * slack;
        }
    }
}