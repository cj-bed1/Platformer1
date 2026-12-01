using UnityEngine;
using UnityEngine.InputSystem;

public static class aim_utils
{
    public static Vector2 GetMouseWorldPos(Vector2 point, Camera cam)
    {
        float distance = 10;
        Vector3 v3 = new Vector3(point.x, point.y, distance);
        Vector3 worldPos = cam.ScreenToWorldPoint(v3);

        Vector2 worldPoint = new Vector2(worldPos.x, worldPos.y);
        return worldPoint;
    }
}