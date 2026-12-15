using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BattleLayout : MonoBehaviour
{
    [Header("Inscribed")]
    [SerializeField]
    private GameObject battlePrefab;
    [SerializeField]
    private List<Vector2> startPoints = new();
    [SerializeField]
    private Vector2 rowsCols = Vector2.zero;

    [Header("Inscribed: Expansion")]
    public List<Vector2> expandCol = new();
    public Vector2 expansionOffset;

    [Header("Dynamic")]
    [SerializeField]
    private List<Vector2> points = new();
    [SerializeField]
    private List<Battle> battles = new();
    [SerializeField]
    private int expansions = 0;
    private int latestPoint = 0;
    private Dictionary<int, int> battlesAtPoints = new();

    public List<Battle> Battles { get { return battles; } }

    private void Start()
    {
        points = new List<Vector2>(startPoints);
        for (int i = 0; i < points.Count; i++)
        {
            battlesAtPoints[i] = 0;
        }
        latestPoint = 0;
    }

    public Battle CreateBattle()
    {
        GameObject go = Instantiate(battlePrefab, transform);
        Battle battle = go.GetComponent<Battle>();

        int id = GetNewId();

        if (!battlesAtPoints.ContainsKey(id))
            battlesAtPoints[id] = 0;

        battlesAtPoints[id]++;
        latestPoint = id;
        battle.posId = id;

        Vector3 pos = go.transform.localPosition;
        Vector2 point = points[id];
        pos = new Vector3(point.x, point.y, pos.y);
        go.transform.localPosition = pos;

        battle.OnBattleClicked += TargetBattle;

        battles.Add(battle);
        return battle;
    }

    private int GetNewId()
    {
        // Prioritize next-in-line
        int nextId = latestPoint;
        int lowestValue = battlesAtPoints[nextId];
        if (lowestValue == 0) return nextId;

        // If the next-in-line is occupied, find the first empty slot
        foreach (var kvp in battlesAtPoints)
        { 
            if (kvp.Value < lowestValue) 
            {
                nextId = kvp.Key;
                lowestValue = kvp.Value;
            }
        }

        // If all slots occupied, expand the battlefield
        if (lowestValue > 0)
        {
            nextId = points.Count;
            ExpandPoints();
        }

        return nextId;
    }

    private void ExpandPoints()
    {
        // Increment expansion count
        expansions++;

        // Add a column if odd-numbered expansion (1st, 3rd, etc)
        if (expansions % 2 == 1)
        {
            rowsCols.y++;
            points.AddRange(ExpandColumn());
        }
        // Add a row if even-numbered (2nd, 4th, etc)
        else
        {
            rowsCols.x++;
            points.AddRange(ExpandRow());
        }

        // Register new points
        for (int i = 0; i < points.Count; i++)
        {
            if (!battlesAtPoints.ContainsKey(i))
                battlesAtPoints[i] = 0;
        }

        // Tell GameManager about the expansion
        Debug.Log($"Expanding play area to {points.Count} points (#{expansions})!");
        LootGame.Instance.OnExpandArea(expansions, expansionOffset); // could be an event
    }

    private List<Vector2> ExpandColumn()
    {
        // Add one point for each point a column has
        List<Vector2> newPoints = new();
        for (int row = 0; row < rowsCols.x; row++)
        {
            // Stagger pattern changes each row
            int pattern = row % expandCol.Count;
            Vector2 p = expandCol[pattern];
            p.x += expansionOffset.x * rowsCols.y;
            p.y += expansionOffset.y * (1 + row);
            newPoints.Add(p);
        }
        return newPoints;
    }

    private List<Vector2> ExpandRow()
    {
        // Add one point for each point a row has
        List<Vector2> newPoints = new();
        for (int col = 0; col < rowsCols.y; col++)
        {
            // Stagger pattern is the same for a particular row
            int pattern = (int)(rowsCols.x - 1) % expandCol.Count;
            Vector2 p = expandCol[pattern];
            p.y += expansionOffset.y * rowsCols.x;
            p.x += expansionOffset.x * (1 + col);
            newPoints.Add(p);
        }
        return newPoints;
    }

    public void CleanBattles()
    {
        for (int i = 0; i < battles.Count; i++)
        {
            Battle b = battles[i];
            if (b.merchantShip != null) continue;

            battlesAtPoints[b.posId]--;
            b.OnBattleClicked -= TargetBattle;

            battles.RemoveAt(i);
            Destroy(b.gameObject);
            i--; // make sure to fix the indexer
        }
    }

    public void ClearTarget()
    {
        foreach (Battle b in battles)
        {
            if (b.Arrower != null)
                b.Arrower.Display(false);
            LootGame.Instance.OnClearBattle(b);
        }
    }

    public void TargetBattle(Battle battle)
    {
        if (battle == null) return;
        ClearTarget();
        battle.Arrower.Display(true);
        LootGame.Instance.OnTargetBattle(battle);
    }

    private void OnDrawGizmosSelected()
    {
        float sphere = 2.925f;

        Gizmos.color = Color.darkGreen;
        foreach (Vector2 point in startPoints)
        {
            Gizmos.DrawWireSphere(point, sphere);
        }
        Gizmos.color = Color.darkSeaGreen;
        foreach (Vector2 point in expandCol)
        {
            Gizmos.DrawWireSphere(point + expansionOffset, sphere);
        }
        Gizmos.color = Color.green;
        foreach (Vector2 point in points)
        {
            Gizmos.DrawWireSphere(point, sphere);
        }
    }
}
