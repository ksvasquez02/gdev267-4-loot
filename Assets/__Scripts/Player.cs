using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public class Player : MonoBehaviour
{
    public int id = -1;
    public GameObject hud;
    public ZoneHand hand;
    public ZonePile loot;

    public Battle lastTarget;

    public bool hasAction = false;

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

    public void DisplayHUD(bool enable)
    {
        hud.SetActive(enable);
    }
}
