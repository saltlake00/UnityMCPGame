using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float height = 9f;
    public float distance = 5f;
    public float smoothTime = 0.2f;
    public float xFollow = 0.5f;

    Vector3 velocity;
    float maxZ;

    void LateUpdate()
    {
        if (target == null) return;

        float targetZ = target.position.z - distance;
        maxZ = Mathf.Max(maxZ, targetZ); // 뒤로는 안 감
        float targetX = target.position.x * xFollow;

        Vector3 desired = new Vector3(targetX, height, maxZ);
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}
