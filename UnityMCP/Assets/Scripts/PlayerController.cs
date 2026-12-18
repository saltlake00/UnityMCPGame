using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveDuration = 0.15f;
    public float jumpHeight = 0.5f;
    public int minX = -4;
    public int maxX = 4;

    public Vector2Int GridPos { get; private set; }
    public bool IsMoving { get; private set; }

    Vector3 startPos, targetPos;
    float moveTimer;
    Obstacle ridingLog;

    void Start()
    {
        GridPos = Vector2Int.zero;
        transform.position = new Vector3(0f, 0.5f, 0f);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if (IsMoving)
        {
            moveTimer += Time.deltaTime;
            float t = Mathf.Clamp01(moveTimer / moveDuration);
            float eased = t * t * (3f - 2f * t); // smoothstep
            Vector3 pos = Vector3.Lerp(startPos, targetPos, eased);
            pos.y = Mathf.Lerp(startPos.y, targetPos.y, eased) + Mathf.Sin(eased * Mathf.PI) * jumpHeight;
            transform.position = pos;
            if (t >= 1f)
            {
                transform.position = targetPos;
                IsMoving = false;
                OnArrive();
            }
        }
        else
        {
            // 도로 위에 가만히 서 있어도 다가온 차에 치여야 한다 — 도착 순간(OnArrive)에만 검사하면
            // 차가 플레이어를 그냥 통과해 버린다.
            if (CheckCarHit()) return;
            Vector2Int dir = ReadInput();
            if (dir != Vector2Int.zero) TryMove(dir);
        }

        // Riding a log: carried along X
        if (ridingLog != null)
        {
            float newX = transform.position.x + ridingLog.Speed * Time.deltaTime;
            newX = Mathf.Clamp(newX, minX, maxX);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            GridPos = new Vector2Int(Mathf.RoundToInt(newX), GridPos.y);
            if (!ridingLog.OverlapsX(newX)) CheckDeath();
        }
    }

    Vector2Int ReadInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return Vector2Int.zero;
        if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) return Vector2Int.up;
        if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) return Vector2Int.down;
        if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) return Vector2Int.left;
        if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) return Vector2Int.right;
        return Vector2Int.zero;
    }

    void TryMove(Vector2Int dir)
    {
        Vector2Int newPos = GridPos + dir;
        if (newPos.x < minX || newPos.x > maxX) return; // 맵 경계
        if (newPos.y < 0) return; // 시작 지점 뒤로는 이동 불가

        if (ridingLog != null && dir.x != 0) ridingLog = null;

        GridPos = newPos;
        startPos = transform.position;
        targetPos = new Vector3(newPos.x, 0.5f, newPos.y);
        moveTimer = 0f;
        IsMoving = true;
    }

    void OnArrive()
    {
        ridingLog = null;

        if (GameManager.Instance != null && GridPos.y > GameManager.Instance.Score)
            GameManager.Instance.AddScore(GridPos.y);

        Lane lane = LaneManager.Instance != null ? LaneManager.Instance.GetLane(GridPos.y) : null;
        if (lane == null) return;

        if (lane.Type == LaneType.Road)
        {
            CheckCarHit();
        }
        else if (lane.Type == LaneType.River)
        {
            Obstacle log = FindLogUnderPlayer(lane);
            if (log != null) ridingLog = log;
            else GameManager.Instance.GameOver();
        }
    }

    // 지금 서 있는 칸이 도로이고 차와 겹치면 게임오버. 게임오버가 되면 true.
    bool CheckCarHit()
    {
        Lane lane = LaneManager.Instance != null ? LaneManager.Instance.GetLane(GridPos.y) : null;
        if (lane == null || lane.Type != LaneType.Road) return false;
        foreach (var obs in lane.Obstacles)
        {
            if (obs.OverlapsX(transform.position.x))
            {
                if (GameManager.Instance != null) GameManager.Instance.GameOver();
                return true;
            }
        }
        return false;
    }

    void CheckDeath()
    {
        Lane lane = LaneManager.Instance != null ? LaneManager.Instance.GetLane(GridPos.y) : null;
        if (lane == null || lane.Type != LaneType.River) return;
        Obstacle log = FindLogUnderPlayer(lane);
        if (log != null) ridingLog = log;
        else GameManager.Instance.GameOver();
    }

    Obstacle FindLogUnderPlayer(Lane lane)
    {
        foreach (var obs in lane.Obstacles)
        {
            if (obs.IsLog && obs.OverlapsX(transform.position.x)) return obs;
        }
        return null;
    }

    public void Die()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, 90f);
    }
}
