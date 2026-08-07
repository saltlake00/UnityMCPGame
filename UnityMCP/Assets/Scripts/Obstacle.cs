using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float Speed;
    public bool IsLog;
    public Lane Lane;
    public float HalfWidth = 0.6f;

    const float WrapLimit = 6f;

    void Update()
    {
        transform.position += Vector3.right * Speed * Time.deltaTime;
        if (transform.position.x > WrapLimit)
            transform.position = new Vector3(-WrapLimit, transform.position.y, transform.position.z);
        else if (transform.position.x < -WrapLimit)
            transform.position = new Vector3(WrapLimit, transform.position.y, transform.position.z);
    }

    public bool OverlapsX(float x)
    {
        return Mathf.Abs(transform.position.x - x) < HalfWidth;
    }
}
