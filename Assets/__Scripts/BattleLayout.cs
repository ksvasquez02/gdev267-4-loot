using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BattleLayout : MonoBehaviour
{
    [SerializeField]
    private GameObject battlePrefab;

    public List<Vector2> points = new();

    public List<Battle> battles = new();

    public Vector2 expansionOffset;
    private int expansions = 0;

    public int latestPoint = 0;
    public Dictionary<int, int> battlesAtPoints = new();

    private void Start()
    {
        latestPoint = 0;
        for (int i = 0; i < points.Count; i++)
        {
            battlesAtPoints[i] = 0;
        }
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
        expansion.AddRange(ExpandPointsDimension(1, 0));
        expansion.AddRange(ExpandPointsDimension(0, 1));
        expansion.AddRange(ExpandPointsDimension(1, 1));

        points.AddRange(expansion);

        Debug.Log($"Expanding play area to {points.Count} points (#{expansions})!");
        LootGame.Instance.OnExpandArea(expansions, expansionOffset);
    }

    private List<Vector2> ExpandPointsDimension(int x, int y)
    {
        List<Vector2> newPoints = new(points);
        for (int i = 0; i < newPoints.Count; i++)
        {
            Vector2 p = newPoints[i];
            p.x += expansionOffset.x * x * expansions;
            p.y += expansionOffset.y * y * expansions;
            newPoints[i] = p;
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
        Vector2 expandX = new(expansionOffset.x, 0);
        Vector2 expandY = new(0, expansionOffset.y);

        Gizmos.color = Color.darkOliveGreen;
        foreach (Vector2 point in points)
        {
            Gizmos.DrawWireSphere(point + expandX, sphere);
        }
        foreach (Vector2 point in points)
        {
            Gizmos.DrawWireSphere(point + expandY, sphere);
        }

        Gizmos.color = Color.darkGreen;
        foreach (Vector2 point in points)
        {
            Gizmos.DrawWireSphere(point, sphere);
        }
    }
}
