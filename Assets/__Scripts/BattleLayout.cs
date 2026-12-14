using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BattleLayout : MonoBehaviour
{
    [Header("Inscribed")]
    [SerializeField]
    private GameObject battlePrefab;
    public List<Vector2> startPoints = new();

    [Header("Inscribed: Expansion")]
    public List<Vector2> expandCol = new();
    //public List<Vector2> expandRow = new();
    public Vector2 expansionOffset;
    [SerializeField]
    private Vector2 rowsCols = Vector2.zero;

    [Header("Dynamic")]
    [SerializeField]
    private List<Vector2> points = new();
    [SerializeField]
    private List<Battle> battles = new();
    public int latestPoint = 0;
    public Dictionary<int, int> battlesAtPoints = new();

    [SerializeField]
    private int expansions = 0;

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
        int next = latestPoint;

        // Get the point with the fewest battles
        int lowestId = next;
        int lowestValue = battlesAtPoints[next];
        foreach (var kvp in battlesAtPoints)
        { 
            if (kvp.Value < lowestValue)
            {
                lowestId = kvp.Key;
                lowestValue = kvp.Value;
            }
        }

        if (lowestValue > 0)
        {
            lowestId = points.Count;
            ExpandPoints();
        }

        return Mathf.Max(lowestId, 0);
    }

    private void ExpandPoints()
    {
        expansions++;

        List<Vector2> expansion = new();
        if (expansions % 2 == 1)
        {
            rowsCols.y++;
            expansion.AddRange(ExpandPointCol());
        }
        else
        {
            rowsCols.x++;
            expansion.AddRange(ExpandPointRow());
        }
        points.AddRange(expansion);

        // Register
        for (int i = 0; i < points.Count; i++)
        {
            if (!battlesAtPoints.ContainsKey(i))
                battlesAtPoints[i] = 0;
        }

        Debug.Log($"Expanding play area to {points.Count} points (#{expansions})!");
        LootGame.Instance.OnExpandArea(expansions, expansionOffset);
    }

    private List<Vector2> ExpandPointCol()
    {
        List<Vector2> newPoints = new();
        for (int row = 0; row < rowsCols.x; row++)
        {
            int pattern = row % expandCol.Count;
            Vector2 p = expandCol[pattern];
            p.x += expansionOffset.x * rowsCols.y;
            p.y += expansionOffset.y * (1 + row);
            newPoints.Add(p);
        }
        return newPoints;
    }

    private List<Vector2> ExpandPointRow()
    {
        List<Vector2> newPoints = new();
        for (int col = 0; col < rowsCols.y; col++)
        {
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
            i--;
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
        //Vector2 expandX = new(expansionOffset.x, 0);
        //Vector2 expandY = new(0, expansionOffset.y);

        Gizmos.color = Color.darkGreen;
        foreach (Vector2 point in startPoints)
        {
            Gizmos.DrawWireSphere(point, sphere);
        }
        Gizmos.color = Color.darkOliveGreen;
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
