using UnityEngine;

public class ExpOrb : MonoBehaviour
{
    public float expValue = 5f;
    public float moveSpeed = 8f;
    public float pickupRadius = 0.6f;
    public float magnetRadius = 4f;

    private Transform player;

    void Awake()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= magnetRadius)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
        }

        if (dist <= pickupRadius)
        {
            PlayerLevel level = player.GetComponent<PlayerLevel>();
            if (level != null)
            {
                level.AddExp(expValue);
            }
            Destroy(gameObject);
        }
    }
}
