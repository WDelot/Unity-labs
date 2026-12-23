using System.Collections.Generic;
using UnityEngine;

// Алгоритм A* на сітці (4 напрямки)
public static class Pathfinder
{
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    public static List<Vector2Int> FindPath(HashSet<Vector2Int> walkable, Vector2Int start, Vector2Int goal)
    {
        var path = new List<Vector2Int>();
        if (start == goal || !walkable.Contains(start) || !walkable.Contains(goal)) return path;

        var open = new List<Vector2Int> { start };
        var closed = new HashSet<Vector2Int>();
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var g = new Dictionary<Vector2Int, int> { { start, 0 } };
        var f = new Dictionary<Vector2Int, int> { { start, Heuristic(start, goal) } };

        while (open.Count > 0)
        {
            // Беремо клітинку з найменшою оцінкою f = g + h
            int best = 0;
            for (int i = 1; i < open.Count; i++)
                if (f[open[i]] < f[open[best]]) best = i;

            Vector2Int current = open[best];
            if (current == goal) return Rebuild(cameFrom, start, goal);

            open.RemoveAt(best);
            closed.Add(current);

            foreach (var dir in Directions)
            {
                Vector2Int next = current + dir;
                if (!walkable.Contains(next) || closed.Contains(next)) continue;

                int tentative = g[current] + 1;
                if (!g.TryGetValue(next, out int known) || tentative < known)
                {
                    cameFrom[next] = current;
                    g[next] = tentative;
                    f[next] = tentative + Heuristic(next, goal);
                    if (!open.Contains(next)) open.Add(next);
                }
            }
        }
        return path; // шляху немає
    }

    // Манхеттенська відстань
    private static int Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private static List<Vector2Int> Rebuild(Dictionary<Vector2Int, Vector2Int> cameFrom,
        Vector2Int start, Vector2Int goal)
    {
        var path = new List<Vector2Int>();
        Vector2Int node = goal;
        while (node != start)
        {
            path.Add(node);
            node = cameFrom[node];
        }
        path.Reverse();
        return path;
    }
}
