using UnityEngine;

public class camera_script : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.15f;
    public float offsetX = 0f;
    public float offsetY = 1f;

    Vector3 velocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void LateUpdate()
    {
        Vector3 targetPos = new Vector3(target.position.x + offsetX, target.position.y + offsetY, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smoothTime);
    }
}
