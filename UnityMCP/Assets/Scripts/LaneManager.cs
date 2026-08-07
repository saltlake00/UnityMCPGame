using System.Collections.Generic;
using UnityEngine;

public enum LaneType { Grass, Road, River }

public class Lane
{
    public int Z;
    public LaneType Type;
    public float Speed;
    public float SpawnInterval;
    public float SpawnTimer;
    public int MaxObstacles = 4;
    public Transform Root;
    public List<Obstacle> Obstacles = new List<Obstacle>();
}

public class LaneManager : MonoBehaviour
{
    public static LaneManager Instance { get; private set; }

    public int laneWidth = 11;
    public int visibleBehind = 4;
    public int visibleAhead = 10;

    public GameObject grassTilePrefab;
    public GameObject roadTilePrefab;
    public GameObject riverTilePrefab;
    public GameObject carPrefab;
    public GameObject logPrefab;

    readonly Dictionary<int, Lane> lanes = new Dictionary<int, Lane>();
    int minZ, maxZ;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        for (int z = 0; z <= 3; z++) EnsureLane(z, LaneType.Grass, 0f, 0f);
        minZ = 0;
        maxZ = 3;
    }

    void Update()
    {
        int playerZ = 0;
        if (GameManager.Instance != null && GameManager.Instance.Player != null)
            playerZ = GameManager.Instance.Player.GridPos.y;

        int targetMin = playerZ - visibleBehind;
        int targetMax = playerZ + visibleAhead;

        // 앞쪽에 새 레인 생성
        for (int z = maxZ + 1; z <= targetMax; z++) GenerateLane(z);
        maxZ = Mathf.Max(maxZ, targetMax);

        // 뒤쪽 레인 제거
        for (int z = minZ; z < targetMin; z++) RemoveLane(z);
        minZ = Mathf.Max(minZ, targetMin);

        // 도로/강 레인에 장애물 지속 스폰
        foreach (var lane in lanes.Values)
        {
            if (lane.Type == LaneType.Grass) continue;
            lane.SpawnTimer -= Time.deltaTime;
            if (lane.SpawnTimer <= 0f)
            {
                lane.SpawnTimer = lane.SpawnInterval;
                if (lane.Obstacles.Count < lane.MaxObstacles)
                    SpawnObstacle(lane, -Mathf.Sign(lane.Speed) * 6f);
            }
        }
    }

    void GenerateLane(int z)
    {
        LaneType type;
        if (z <= 3) type = LaneType.Grass;
        else
        {
            float r = Random.value;
            if (r < 0.35f) type = LaneType.Grass;
            else if (r < 0.7f) type = LaneType.Road;
            else type = LaneType.River;
        }

        float speed = 0f, interval = 0f;
        if (type == LaneType.Road)
        {
            speed = Random.Range(1.5f, 3.5f) * (Random.value < 0.5f ? 1f : -1f);
            interval = Random.Range(1.2f, 2.2f);
        }
        else if (type == LaneType.River)
        {
            speed = Random.Range(1.0f, 2.5f) * (Random.value < 0.5f ? 1f : -1f);
            interval = Random.Range(1.5f, 2.5f);
        }

        EnsureLane(z, type, speed, interval);
    }

    void EnsureLane(int z, LaneType type, float speed, float interval)
    {
        if (lanes.ContainsKey(z)) return;

        var root = new GameObject($"Lane_{z}").transform;
        root.SetParent(transform);

        GameObject prefab = type == LaneType.Grass ? grassTilePrefab
            : type == LaneType.Road ? roadTilePrefab : riverTilePrefab;
        var tile = Instantiate(prefab, new Vector3(0f, -0.1f, z), Quaternion.identity, root);
        tile.transform.localScale = new Vector3(laneWidth, 0.2f, 1f);

        var lane = new Lane
        {
            Z = z,
            Type = type,
            Speed = speed,
            SpawnInterval = interval,
            SpawnTimer = interval,
            Root = root
        };
        lanes[z] = lane;

        if (type == LaneType.Road || type == LaneType.River)
        {
            int count = Random.Range(2, 4);
            for (int i = 0; i < count; i++)
                SpawnObstacle(lane, Random.Range(-5f, 5f));
        }
    }

    void SpawnObstacle(Lane lane, float x)
    {
        GameObject prefab = lane.Type == LaneType.Road ? carPrefab : logPrefab;
        var go = Instantiate(prefab, new Vector3(x, 0f, lane.Z), Quaternion.identity, lane.Root);
        var obs = go.GetComponent<Obstacle>();
        obs.Speed = lane.Speed;
        obs.IsLog = lane.Type == LaneType.River;
        obs.HalfWidth = lane.Type == LaneType.Road ? 0.6f : 1.1f;
        obs.Lane = lane;
        lane.Obstacles.Add(obs);
    }

    void RemoveLane(int z)
    {
        if (lanes.TryGetValue(z, out var lane))
        {
            Destroy(lane.Root.gameObject);
            lanes.Remove(z);
        }
    }

    public Lane GetLane(int z)
    {
        lanes.TryGetValue(z, out var lane);
        return lane;
    }
}
