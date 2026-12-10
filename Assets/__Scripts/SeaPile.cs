using System;
using System.Collections.Generic;
using UnityEngine;


public class SeaPile : MonoBehaviour
{
    [Serializable]
    public struct Fleet
    {
        public char suit;
        public List<CardLoot> pirates;
    }

    public CardLoot merchantShip;
    public Fleet[] ships;
}
