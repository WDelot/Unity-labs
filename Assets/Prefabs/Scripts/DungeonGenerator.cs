using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

// Лаба 6: процедурна генерація підземелля алгоритмом Random Walk (Tilemap)
public class DungeonGenerator : MonoBehaviour
{
    public static DungeonGenerator Instance { get; private set; }

    [Header("Tilemap")]
    [SerializeField] private Tilemap floorMap;
    [SerializeField] private Tilemap wallMap;
    [SerializeField] private TileBase floorTile;
    [SerializeField] private TileBase wallTile;

    [Header("Random Walk")]
    [SerializeField] private int iterations = 10;
    [SerializeField] private int walkLength = 60;
    [SerializeField] private int brushSize = 2;

    [Header("Об'єкти")]
    [SerializeField] private Transform player;
    [SerializeField] private Sprite circleSprite;
    [SerializeField] private TMP_Text hud;
    [SerializeField] private int coinCount = 10;
    [SerializeField] private int baseEnemies = 3;
    [SerializeField] private int maxEnemies = 7;

    public HashSet<Vector2Int> Floor { get; } = new HashSet<Vector2Int>();

    private readonly List<GameObject> spawned = new List<GameObject>();
    private int level;
    private int coinsLeft;
    private string message = "";
    private bool busy;

    private void Awake() => Instance = this;

    private void Start() => Generate();

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            level = Mathf.Max(0, level - 1);
            CancelInvoke();
            Generate();
        }
    }

    public Vector2Int WorldToCell(Vector2 world) =>
        new Vector2Int(Mathf.FloorToInt(world.x), Mathf.FloorToInt(world.y));

    public Vector2 CellToWorld(Vector2Int cell) => new Vector2(cell.x + 0.5f, cell.y + 0.5f);

    public Vector2Int RandomFloorCell() => Floor.ElementAt(Random.Range(0, Floor.Count));

    public void Generate()
    {
        busy = false;
        message = "";

        foreach (var go in spawned)
            if (go != null) Destroy(go);
        spawned.Clear();

        floorMap.ClearAllTiles();
        wallMap.ClearAllTiles();
        Floor.Clear();
        level++;

        RandomWalk();
        Paint();

        var tile = floorTile as Tile;
        Debug.Log($"[Dungeon] floor cells: {Floor.Count}, tiles on Floor map: {floorMap.GetUsedTilesCount()}, " +
                  $"floorTile: {(floorTile == null ? "NULL" : floorTile.name)}, " +
                  $"tile sprite: {(tile != null && tile.sprite != null ? tile.sprite.name : "NULL")}");
        Spawn();
        UpdateHud();
    }

    // Random Walk: «блукач» випадково рухається по сітці й залишає підлогу
    private void RandomWalk()
    {
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        for (int i = 0; i < iterations; i++)
        {
            Vector2Int position = i == 0 ? Vector2Int.zero : RandomFloorCell();
            AddBrush(position);
            for (int step = 0; step < walkLength; step++)
            {
                position += directions[Random.Range(0, directions.Length)];
                AddBrush(position);
            }
        }
    }

    private void AddBrush(Vector2Int position)
    {
        for (int x = 0; x < brushSize; x++)
            for (int y = 0; y < brushSize; y++)
                Floor.Add(position + new Vector2Int(x, y));
    }

    // Підлога на Floor, а стіни довкола неї на Walls (з колайдерами)
    private void Paint()
    {
        var walls = new HashSet<Vector2Int>();
        foreach (var cell in Floor)
        {
            floorMap.SetTile(new Vector3Int(cell.x, cell.y, 0), floorTile);
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    var neighbour = cell + new Vector2Int(dx, dy);
                    if (!Floor.Contains(neighbour)) walls.Add(neighbour);
                }
        }
        foreach (var cell in walls)
            wallMap.SetTile(new Vector3Int(cell.x, cell.y, 0), wallTile);
    }

    private void Spawn()
    {
        Vector2Int origin = Vector2Int.zero;
        player.position = CellToWorld(origin);
        var body = player.GetComponent<Rigidbody2D>();
        if (body != null) body.linearVelocity = Vector2.zero;

        int enemyCount = Mathf.Min(baseEnemies + level - 1, maxEnemies);
        var cells = Floor.Where(c => Vector2Int.Distance(c, origin) >= 8f).ToList();
        if (cells.Count < coinCount + enemyCount)
            cells = Floor.Where(c => c != origin).ToList();
        Shuffle(cells);

        coinsLeft = 0;
        for (int i = 0; i < coinCount && i < cells.Count; i++)
        {
            SpawnCoin(cells[i]);
            coinsLeft++;
        }
        for (int j = 0; j < enemyCount; j++)
        {
            int index = coinCount + j;
            if (index >= cells.Count) break;
            SpawnEnemy(cells[index]);
        }
    }

    private void SpawnCoin(Vector2Int cell)
    {
        var go = new GameObject("Coin");
        go.tag = "Collectible";
        go.transform.position = CellToWorld(cell);
        go.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = circleSprite;
        sr.color = Color.yellow;
        sr.sortingOrder = 2;
        go.AddComponent<CircleCollider2D>().isTrigger = true;
        spawned.Add(go);
    }

    private void SpawnEnemy(Vector2Int cell)
    {
        var go = new GameObject("Enemy");
        go.transform.position = CellToWorld(cell);
        go.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = circleSprite;
        sr.color = new Color(0.9f, 0.15f, 0.15f);
        sr.sortingOrder = 3;
        go.AddComponent<CircleCollider2D>();
        go.AddComponent<EnemyAI>().Init(player);
        spawned.Add(go);
    }

    public void CoinCollected()
    {
        SaveSystem.AddCoins(1);
        if (busy) return;

        coinsLeft--;
        if (coinsLeft <= 0)
        {
            busy = true;
            message = "Level complete! Next dungeon...";
            Invoke(nameof(Generate), 1.5f);
        }
        UpdateHud();
    }

    public void PlayerCaught()
    {
        if (busy) return;
        busy = true;
        level = 0;
        message = "Caught! Starting over...";
        Invoke(nameof(Generate), 1.5f);
        UpdateHud();
    }

    private void UpdateHud()
    {
        if (hud == null) return;
        hud.text = $"Dungeon {level}   Coins left: {coinsLeft}   Saved coins: {SaveSystem.Data.coins}\n" +
                   $"{message}\nR - new dungeon";
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
