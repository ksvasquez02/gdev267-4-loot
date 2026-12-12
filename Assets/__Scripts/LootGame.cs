using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Deck))]
public class LootGame : MonoBehaviour
{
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
            AddCardsToHand(p, 6);
        }

        StartTurn(0);

        TestBattle();
        TestBattle();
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
    }
    
    private void StartTurn(int id)
    {
        foreach(Player p in players)
        {
            p.DisplayHUD(false);
        }

        Player current = players[id];
        current.DisplayHUD(true);
    }

    private void AddCardsToHand(Player player, int count)
    {
        for (int i = 0; i < count; i++)
        {
            player.AddToHand(Draw());
        }
    }

    private CardLoot Draw()
    {
        return drawPile.Draw();
    }

    private CardLoot DrawUntilSuit(string suits, int ownerId = -1)
    {
        List<char> suitList = new(suits.ToCharArray());
        int draws = 1;

        CardLoot target = Draw();
        target.ownerId = ownerId;

        while (!suitList.Contains(target.suit) && drawPile.Contents.Count > 0)
        {
            Discard(target);
            //target.gameObject.SetActive(false);

            target = Draw();
            target.ownerId = ownerId;

            draws++;
        }

        Debug.Log($"Drew Suit-{suits} in {draws} attempts.");
        return target;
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
