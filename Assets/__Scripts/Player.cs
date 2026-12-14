using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public class Player : MonoBehaviour
{
    [Header("Dynamic")]
    public int id = -1;
    public GameObject hud;
    public ZoneHand hand;
    public ZonePile loot;

    public Battle lastTarget;

    public bool hasAction = false;

    public ZoneHand Hand { get { return hand; } }
    public ZonePile Loot { get { return loot; } }
    public Battle LastTarget { get { return lastTarget; } }

    public void Init(GameObject hud, int id)
    {
        this.hud = hud;
        this.id = id;

        hand = hud.GetComponentInChildren<ZoneHand>();
        loot = hud.GetComponentInChildren<ZonePile>();
    }

    public void AddToHand(CardLoot card)
    {
        card.ownerId = id;
        hand.Add(card);
    }
    public void AddToHand(List<CardLoot> cards)
    {
        foreach(CardLoot card in cards) 
        {
            AddToHand(card);
        }
    }

    public void AddToLoot(CardLoot card)
    {
        card.ownerId = id;
        loot.Add(card);
    }
    public void AddToLoot(List<CardLoot> cards)
    {
        foreach (CardLoot card in cards)
        {
            AddToLoot(card);
        }
    }

    public int GetLootTally()
    {
        int tally = 0;
        foreach (CardLoot card in loot.Contents)
        {
            if (card.IsMerchant) tally += card.rank;
        }
        return tally;
    }

    public void SaveTarget(Battle target)
    {
        if (target == null) return;
        lastTarget = target;
    }
    public void ClearTarget()
    {
        lastTarget = null;
    }
    public void ClearTarget(Battle target)
    {
        if (target == null) return;
        if (target == lastTarget)
        {
            ClearTarget();
        }
    }

    public void DisplayHUD(bool enable)
    {
        hud.SetActive(enable);
    }
}
