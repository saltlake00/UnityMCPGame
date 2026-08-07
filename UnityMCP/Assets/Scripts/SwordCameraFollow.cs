using UnityEngine;

public class SwordCameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2.2f, -3.5f);
    public float positionLerp = 10f;
    public float lookAheadDistance = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position
            + target.forward * offset.z
            + Vector3.up * offset.y
            + target.right * offset.x;

        transform.position = Vector3.Lerp(transform.position, desiredPos, positionLerp * Time.deltaTime);

        Vector3 lookTarget = target.position + target.forward * lookAheadDistance;
        transform.rotation = Quaternion.LookRotation((lookTarget - transform.position).normalized, Vector3.up);
    }
}
