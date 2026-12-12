using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public class Player : MonoBehaviour
{
    public int id = -1;
    public GameObject hud;
    public ZoneHand hand;
    public List<CardLoot> loot = new();

    public void Init(GameObject hud, int id)
    {
        this.hud = hud;
        this.id = id;
        hand = hud.GetComponentInChildren<ZoneHand>();
    }

    public void DisplayHUD(bool enable)
    {
        hud.SetActive(enable);
    }
}
