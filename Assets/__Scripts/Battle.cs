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

    public struct Power
    {
        public int shipPower;
    }

    public CardLoot merchantShip;
    public List<Fleet> pirateFleets = new();

    [SerializeField]
    private Zone merchantZone;
    [SerializeField]
    private Zone[] pirateZones = new Zone[4];

    [SerializeField]
    private Arrower arrower;
    private int lastCaptain = -1;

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
            //merchant.OnCardClicked += CardInBattleClicked;
            return;
        }
        Debug.LogError("Attempted to add non-merchant card as battle start!");
    }

    public bool IsPlayable(CardLoot pirate)
    {
        if (merchantShip != null &&IsAdmiral(pirate))
            return (pirate.ownerId == merchantShip.ownerId);
        int fleetId = FindPlayableFleet(pirate);
        if (fleetId > -1) return true;
        return IsUniqueSuit(pirate.suit);
    }

    private int FindPlayableFleet(CardLoot pirate)
    {
        char suit = pirate.suit;
        int playerId = pirate.ownerId;

        for (int i = 0; i < pirateFleets.Count; i++)
        {
            Fleet fleet = pirateFleets[i];
            if (fleet.suit == suit && fleet.playerId == playerId)
            {
                return i;
            }
        }
        return -1;
    }
    
    private bool IsUniqueSuit(char suit)
    {
        foreach (Fleet fleet in pirateFleets)
        {
            if (fleet.suit == suit) return false;
        }
        return true;
    }

    private bool IsAdmiral(CardLoot admiral)
    {
        if (!admiral.IsFace || admiral.suit != 'M') return false;
        return true;
    }

    public void Add(CardLoot pirate)
    {
        if (IsAdmiral(pirate))
        {
            if (!AddAdmiral(pirate))
                Debug.LogWarning($"Couldn't add admiral {pirate.gameObject.name} to battle {gameObject.name}!");
            return;
        }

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

    private bool AddAdmiral(CardLoot admiral)
    {
        if (admiral.ownerId != merchantShip.ownerId) return false;
        Fleet fleet = new()
        {
            suit = admiral.suit,
            dir = -1,
            playerId = admiral.ownerId,
            pirates = merchantZone
        };
        pirateFleets.Add(fleet);

        return AddPirate(admiral, pirateFleets.Count - 1);
    }

    private bool AddPirate(CardLoot pirate, int fleetId)
    {
        if (fleetId <= -1) return false;

        Fleet fleet = pirateFleets[fleetId];

        fleet.pirates.Add(pirate);
        //pirate.OnCardClicked += CardInBattleClicked;

        if (pirate.IsFace)
        {
            SetLastCaptain(fleet);
        }

        return true;
    }

    private bool AddFleet(CardLoot pirate)
    {
        bool isValid = IsUniqueSuit(pirate.suit);
        if (isValid)
        {
            Fleet fleet = CreateFleet(pirate.suit, pirate.ownerId);
            pirateFleets.Add(fleet);
            return AddPirate(pirate, pirateFleets.Count - 1);
        }
        Debug.LogWarning($"Unable to play pirate {pirate.gameObject.name} in new fleet ");
        return false;
    }

    private Fleet CreateFleet(char suit, int playerId)
    {
        int dir = pirateFleets.Count;
        Fleet newFleet = new()
        {
            suit = suit,
            dir = dir,
            playerId = playerId,
            pirates = pirateZones[dir]
        };
        return newFleet;
    }

    private void SetLastCaptain(Fleet fleet)
    {
        lastCaptain = fleet.playerId;

        // Update display
        foreach(Fleet f in pirateFleets)
        {
            if (f.suit == fleet.suit) continue;
            f.pirates.ChangeLabel("");
        }
        fleet.pirates.ChangeLabel("Star");
    }

    public Dictionary<int,int> CalculateFleetPowers()
    {
        Dictionary<int, int> playerPowers = new();

        foreach (Fleet fleet in pirateFleets)
        {
            int id = fleet.playerId;

            if (!playerPowers.ContainsKey(id))
            {
                playerPowers.Add(id, 0);
            }

            int power = playerPowers[id];
            foreach (CardLoot pirate in fleet.pirates.Contents)
            {
                if (!pirate.IsFace) power += pirate.rank;
            }
            playerPowers[id] = power;
        }

        return playerPowers;
    }

    public bool ResolveBattle(int turn)
    {
        // Calculate strengths of all players
        Dictionary<int, int> playerPowers = CalculateFleetPowers();

        // If no players contested the ship, WIN
        if (playerPowers.Keys.Count <= 0 && merchantShip.ownerId == turn)
        {
            Debug.Log($"{LootGame.PLAYER(turn)} won: No contest!");
            return true;
        }

        // If the current player isn't in this battle, LOSE
        if (!playerPowers.ContainsKey(turn)) return false;

        // If there is a captain/admiral in play...
        if (lastCaptain > -1)
        {
            // If the current player has played the most recent captain, WIN
            if (lastCaptain == turn)
            {
                Debug.Log($"{LootGame.PLAYER(turn)} won: Played the last captain!");
                return true;
            }
            // Otherwise, automatic LOSE
            else
            {
                Debug.Log($"{LootGame.PLAYER(turn)} lost: Captain is in play ({LootGame.PLAYER(lastCaptain)}).");
                return false;
            }
        }

        // Check if any opponent has equal or higher power...
        int turnPower = playerPowers[turn];
        foreach (var kvp in playerPowers)
        {
            // If any do, current player LOSES
            if (kvp.Value >= turnPower && kvp.Key != turn)
            {
                Debug.Log($"{LootGame.PLAYER(turn)} lost: {turnPower} vs {kvp.Value} ({LootGame.PLAYER(kvp.Key)}).");
                return false;
            }
        }
        // Otherwise, current player WINS
        Debug.Log($"{LootGame.PLAYER(turn)} won: {turnPower}!");
        return true;
    }

    public List<CardLoot> ClearCards()
    {
        List<CardLoot> cards = new();
        cards.AddRange(ClearMerchant());
        cards.AddRange(ClearPirates());
        foreach (CardLoot card in cards)
        {
            //card.OnCardClicked -= CardInBattleClicked;
        }
        return cards;
    }

    private List<CardLoot> ClearMerchant()
    {
        List<CardLoot> cards = merchantZone.DrawAll();
        merchantShip = null;
        return cards;
    }

    private List<CardLoot> ClearPirates()
    {
        List<CardLoot> cards = new();
        foreach (Zone z in pirateZones)
        {
            cards.AddRange(z.DrawAll());
        }
        pirateFleets.Clear();
        return cards;
    }


    private void OnMouseUpAsButton()
    {
        OnBattleClicked?.Invoke(this);
    }
    public void OnMouseEnter()
    {
        LootGame.Instance.OnBattleHover(true, this);
    }
    public void OnMouseExit()
    {
        LootGame.Instance.OnBattleHover(false, this);
    }
}
