using System.Collections.Generic;
using UnityEngine;

// ШІ-ворог: шукає шлях алгоритмом A* і переслідує гравця, інакше блукає
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private int chaseDistance = 15;   // макс. довжина шляху для переслідування
    [SerializeField] private float repathInterval = 0.4f;

    private Rigidbody2D rb;
    private Transform target;
    private List<Vector2Int> path = new List<Vector2Int>();
    private int pathIndex;
    private float timer;
    private bool chasing;
    private bool hasWander;
    private Vector2Int wanderCell;

    public void Init(Transform player) => target = player;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        timer = Random.Range(0f, repathInterval);
    }

    private void FixedUpdate()
    {
        var gen = DungeonGenerator.Instance;
        if (gen == null || target == null) return;

        timer -= Time.fixedDeltaTime;
        if (timer <= 0f || pathIndex >= path.Count)
        {
            timer = repathInterval;
            Plan(gen);
        }
        Follow(gen);
    }

    // Вибір цілі: гравець (якщо він близько за шляхом) або випадкова точка
    private void Plan(DungeonGenerator gen)
    {
        Vector2Int me = gen.WorldToCell(rb.position);
        var toPlayer = Pathfinder.FindPath(gen.Floor, me, gen.WorldToCell(target.position));

        if (toPlayer.Count > 0 && toPlayer.Count <= chaseDistance)
        {
            path = toPlayer;
            chasing = true;
            hasWander = false;
        }
        else
        {
            chasing = false;
            if (!hasWander || me == wanderCell)
            {
                wanderCell = gen.RandomFloorCell();
                hasWander = true;
            }
            path = Pathfinder.FindPath(gen.Floor, me, wanderCell);
            if (path.Count == 0) hasWander = false;
        }
        pathIndex = 0;
    }

    // Рух до наступної точки шляху
    private void Follow(DungeonGenerator gen)
    {
        if (pathIndex >= path.Count)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 waypoint = gen.CellToWorld(path[pathIndex]);
        Vector2 toWaypoint = waypoint - rb.position;
        if (toWaypoint.magnitude < 0.12f)
        {
            pathIndex++;
            return;
        }
        rb.linearVelocity = toWaypoint.normalized * (chasing ? speed : speed * 0.6f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && DungeonGenerator.Instance != null)
            DungeonGenerator.Instance.PlayerCaught();
    }
}
