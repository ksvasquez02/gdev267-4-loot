using System.Collections.Generic;
using UnityEngine;

public class BattleLayout : MonoBehaviour
{
    [SerializeField]
    private GameObject battlePrefab;

    public List<Vector2> points = new();

    public List<Battle> battles = new();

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
        int next = latestPoint % points.Count;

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
        return Mathf.Max(lowestId, 0);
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
}
