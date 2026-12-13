using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Deck))]
public class LootGame : MonoBehaviour
{
    public static LootGame Instance { get; private set; }

    [Header("Inscribed")]
    public List<Player> players;
    public GameObject prefabPlayerHUD;
    public int startingHand = 5;
    public Transform anchor;
    public Zone drawPile;
    public Zone discardPile;
    public BattleLayout battles;

    [Header("Dynamic")]
    public List<CardLoot> deckList;
    private Deck deck;
    private int currentTurn = 0;
    public Battle target;

    public Player CurrentPlayer { get { return players[currentTurn]; } }

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        deck = GetComponent<Deck>();

        deck.InitDeck();
        Deck.Shuffle(ref deck.cards);

        deckList = ConvertCards(deck.cards);
        drawPile.Add(deckList);

        for(int i = 0; i < players.Count; i++)
        {
            Player p = players[i];
            InitPlayer(p, i);
        }

        StartTurn(0);

        //TestBattle();
        //TestBattle();
    }

    private List<CardLoot> ConvertCards(List<Card> cardList)
    {
        List<CardLoot> cardProsList = new();
        foreach (Card card in cardList)
        {
            CardLoot cp = card as CardLoot;
            cardProsList.Add(cp);
        }
        return cardProsList;
    }

    private void InitPlayer(Player player, int id)
    {
        GameObject hud = Instantiate(prefabPlayerHUD, anchor);
        hud.name = $"{hud.name}_{id}";
        player.Init(hud, id);
        player.AddToHand(Draw(6));
    }
    
    private void StartTurn(int id)
    {
        foreach(Player p in players)
        {
            p.DisplayHUD(false);
        }

        currentTurn = id;
        CurrentPlayer.DisplayHUD(true);
    }

    private CardLoot Draw()
    {
        return drawPile.Draw();
    }

    private List<CardLoot> Draw(int count)
    {
        List<CardLoot> cards = new();
        for (int i = 0; i < count; i++)
        {
            cards.Add(Draw());
        }
        return cards;
    }

    private void Discard(CardLoot card)
    {
        if (card.IsMerchant)
        {
            if (0 <= card.ownerId && card.ownerId < players.Count)
            {
                players[card.ownerId].AddToLoot(card);
                return;
            }
        }
        discardPile.Add(card);
    }

    public void OnCardClicked(CardLoot card, Zone zone)
    {
        switch (card.state)
        {
            case CardLoot.eState.drawpile:
                CurrentPlayer.AddToHand(Draw());
                break;
            case CardLoot.eState.hand:
                PlayCardFromHand(card, zone);
                break;
            case CardLoot.eState.play:
            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    private void PlayCardFromHand(CardLoot card, Zone zone)
    {
        if (card.IsMerchant)
        {
            zone.Remove(card);
            Battle battle = battles.CreateBattle();
            battle.StartBattle(card);
            battles.TargetBattle(battle);
        }
        else if (target != null)
        {
            if (target.IsPlayable(card))
            {
                zone.Remove(card);
                target.Add(card);
            }
            else
            {
                Debug.LogWarning($"Can't play card {card.gameObject.name} to battle {target.gameObject.name}");
            }
        }
    }

    public void OnTargetBattle(Battle battle)
    {
        target = battle;
    }


    // Test

    private CardLoot DrawUntilSuit(string suits, int ownerId = -1)
    {
        List<char> suitList = new(suits.ToCharArray());
        int draws = 1;

        CardLoot target = Draw();
        target.ownerId = ownerId;

        while (!suitList.Contains(target.suit) && drawPile.Contents.Count > 0)
        {
            Discard(target);

            target = Draw();
            target.ownerId = ownerId;

            draws++;
        }

        Debug.Log($"Drew Suit-{suits} in {draws} attempts.");
        return target;
    }

    private void TestBattle()
    {
        Battle battle = battles.CreateBattle();

        CardLoot merchant = DrawUntilSuit("M", 0);

        battle.StartBattle(merchant);

        CardLoot pirate1 = DrawUntilSuit("RGBV", 0);
        battle.Add(pirate1);

        CardLoot pirate2;

        for (int i = 0; i < 5; i++)
        {
            pirate2 = DrawUntilSuit("RGBV", 0);
            battle.Add(pirate2);
        }
    }
}
