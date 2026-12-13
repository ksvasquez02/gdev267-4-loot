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

    [SerializeField]
    private Arrower arrower;

    public Arrower Arrower { get { return arrower; } }

    public delegate void BattleEvent(Battle battle);
    public BattleEvent OnBattleClicked;

    private void Awake()
    {
        for (int i = 1; i < transform.childCount && i <= 4; i++)
        {
            Transform child = transform.GetChild(i);
            GameObject go = child.gameObject;
            if (go.TryGetComponent(out Zone childZone))
            {
                if (childZone == null) continue;
                pirateZones[i - 1] = childZone;
            }
        }

        if (arrower == null)
            TryGetComponent(out arrower);
    }

    public void StartBattle(CardLoot merchant)
    {
        if (merchant.IsMerchant)
        {
            merchantShip = merchant;
            merchantZone.Add(merchant);
            merchant.OnCardClicked += CardInBattleClicked;
            return;
        }
        Debug.LogError("Attempted to add non-merchant card as battle start!");
    }

    public bool IsPlayable(CardLoot pirate)
    {
        int fleetId = FindPlayableFleet(pirate);
        if (fleetId > -1) return true;
        return IsFleetPlayable(pirate.suit);
    }

    private int FindPlayableFleet(CardLoot pirate)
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
    private bool IsFleetPlayable(char suit)
    {
        foreach (Fleet fleet in ships)
        {
            if (fleet.suit == suit) return false;
        }
        return true;
    }

    public void Add(CardLoot pirate)
    {
        int fleetId = FindPlayableFleet(pirate);
        if (fleetId > -1)
        {
            AddPirate(pirate, fleetId);
        }
        else
        {
            AddFleet(pirate);
        }
    }

    public bool AddPirate(CardLoot pirate, int fleetId)
    {
        if (fleetId <= -1) return false;

        Fleet fleet = ships[fleetId];

        fleet.pirates.Add(pirate);
        pirate.OnCardClicked += CardInBattleClicked;

        return true;
    }

    public bool AddFleet(CardLoot pirate)
    {
        bool isValid = IsFleetPlayable(pirate.suit);
        if (isValid)
        {
            Fleet fleet = CreateFleet(pirate.suit, pirate.ownerId);
            ships.Add(fleet);
            return AddPirate(pirate, ships.Count - 1);
        }
        Debug.Log($"Unable to play pirate {pirate.gameObject.name} in new fleet ");
        return false;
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

    private void CardInBattleClicked(CardLoot card)
    {
        OnBattleClicked?.Invoke(this);
    }

    public void OnMouseUpAsButton()
    {
        OnBattleClicked?.Invoke(this);
    }
}
