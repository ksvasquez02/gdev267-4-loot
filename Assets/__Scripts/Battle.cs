using System;
using System.Collections.Generic;
using UnityEngine;

public class Battle : MonoBehaviour
{
    [Serializable]
    public struct Fleet
    {
        public char suit;
        public int dir;
        public int playerId;
        public Zone pirates;
    }

    public CardLoot merchantShip;
    public List<Fleet> ships = new();

    [SerializeField]
    private Zone merchantZone;
    [SerializeField]
    private Zone[] pirateZones = new Zone[4];

    private void Awake()
    {
        for(int i = 1; i < transform.childCount && i <= 4; i++)
        {
            Transform child = transform.GetChild(i);
            GameObject go = child.gameObject;
            if (go.TryGetComponent(out Zone childZone))
            {
                if (childZone != null)
                {
                    pirateZones[i - 1] = childZone;
                }
            }
        }
    }

    public void StartBattle(CardLoot merchant)
    {
        if (IsValidMerchant(merchant))
        {
            merchantShip = merchant;
            merchantZone.Add(merchant);
            return;
        }
        Debug.LogError("Attempted to add non-merchant card as battle start!");
    }

    public static bool IsValidMerchant(CardLoot card)
    {
        return card.IsMerchant && card.rank < 9;
    }

    public static bool IsValidPirate(CardLoot card)
    {
        return !card.IsMerchant;
    }

    public bool IsFleetPlayable(char suit)
    {
        foreach (Fleet fleet in ships)
        {
            if (fleet.suit == suit)
            {
                return false;
            }
        }
        return true;
    }

    public int IsPiratePlayable(CardLoot pirate)
    {
        char suit = pirate.suit;
        int playerId = pirate.ownerId;

        for (int i = 0; i < ships.Count; i++)
        {
            Fleet fleet = ships[i];
            if (fleet.suit == suit && fleet.playerId == playerId)
            {
                return i;
            }
        }
        return -1;
    }

    private Fleet CreateFleet(char suit, int playerId)
    {
        int dir = ships.Count;
        Fleet newFleet = new()
        {
            suit = suit,
            dir = dir,
            playerId = playerId,
            pirates = pirateZones[dir]
        };
        return newFleet;
    }

    public void Add(CardLoot pirate)
    {
        int fleetId = IsPiratePlayable(pirate);
        if (fleetId > -1)
        {
            AddPirate(pirate);
        }
        else
        {
            AddFleet(pirate);
        }
    }

    public bool AddFleet(CardLoot pirate)
    {
        bool isValid = IsFleetPlayable(pirate.suit);
        if (isValid)
        {
            Fleet fleet = CreateFleet(pirate.suit, pirate.ownerId);
            fleet.pirates.Add(pirate);
            ships.Add(fleet);
            //Debug.Log($"Played pirate {pirate.gameObject.name} in new fleet {fleet.pirates.gameObject.name}");
            return true;
        }
        Debug.Log($"Unable to play pirate {pirate.gameObject.name} in new fleet ");
        return false;
    }

    public bool AddPirate(CardLoot pirate)
    {
        int fleetId = IsPiratePlayable(pirate);
        if (fleetId > -1)
        {
            Fleet fleet = ships[fleetId];
            fleet.pirates.Add(pirate);
            //Debug.Log($"Played pirate {pirate.gameObject.name} in fleet {fleet.pirates.gameObject.name}");
            return true;
        }
        Debug.Log($"Unable to play pirate {pirate.gameObject.name} in any existing fleet ");
        return false;
    }
}
