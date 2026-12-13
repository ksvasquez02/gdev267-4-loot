using System.Collections.Generic;
using UnityEngine;

public class BattleLayout : MonoBehaviour
{
    [SerializeField]
    private GameObject battlePrefab;

    public List<Vector2> points = new();

    public List<Battle> battles = new();

    public Battle CreateBattle()
    {
        GameObject go = Instantiate(battlePrefab, transform);
        Battle battle = go.GetComponent<Battle>();

        int id = GetNewId();
        if (id == -1)
        {
            id = battles.Count;
            battles.Add(battle);
        }
        else
        {
            battles[id] = battle; // Prefer the furthest battle
        }

        Vector3 pos = go.transform.localPosition;
        Vector2 point = points[id];
        pos = new Vector3(point.x, point.y, pos.y);
        go.transform.localPosition = pos;

        battle.OnBattleClicked += TargetBattle;

        return battle;
    }

    private int GetNewId()
    {
        int id = -1;
        for (int i = 0; i < battles.Count; i++)
        {
            if (battles[i] == null)
            {
                id = i;
                break;
            }
        }
        return id;
    }

    public bool[] ResolveBattles(int playerId)
    {
        bool[] results = new bool[battles.Count];
        for (int i = 0; i < battles.Count; i++)
        {
            if (battles[i] == null)
            {
                results[i] = false;
                continue;
            }
            bool res = battles[i].ResolveBattle(playerId);
            results[i] = res;
        }
        return results;
    }
    
    public void CleanBattles()
    {
        for (int i = 0; i < battles.Count; i++)
        {
            Battle b = battles[i];
            if (b.merchantShip == null)
            {
                Destroy(b.gameObject);
                battles.RemoveAt(i);
            }
        }
    }

    public void ClearTarget()
    {
        foreach (Battle b in battles)
        {
            if (b.Arrower != null)
                b.Arrower.Display(false);
            b.merchantShip.Outliner.DisplayOutline(2, false);
        }
    }

    public void TargetBattle(Battle battle)
    {
        if (battle == null) return;
        ClearTarget();
        battle.Arrower.Display(true);

        if (battle.merchantShip != null)
            battle.merchantShip.Outliner.DisplayOutline(2, true);

        LootGame.Instance.OnTargetBattle(battle);
    }
}
