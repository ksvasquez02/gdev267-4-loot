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
    public Zone zDraw;
    public BattleLayout battles;
    public Battle battle;

    [Header("Dynamic")]
    public List<CardLoot> drawPile;
    public List<CardLoot> discardPile;
    public List<SeaPile> playArea;

    private Deck deck;

    void Start()
    {
        deck = GetComponent<Deck>();

        deck.InitDeck();
        Deck.Shuffle(ref deck.cards);

        drawPile = ConvertCards(deck.cards);
        zDraw.Add(drawPile);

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
        hud.name += id;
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
            player.hand.Add(Draw());
        }
    }

    private CardLoot Draw()
    {
        return zDraw.Draw();
    }

    private CardLoot DrawUntilSuit(string suits)
    {
        List<char> suitList = new(suits.ToCharArray());
        int draws = 1;
        CardLoot target = Draw();
        while (!suitList.Contains(target.suit) && zDraw.Contents.Count > 0)
        {
            target.gameObject.SetActive(false);
            target = zDraw.Draw();
            draws++;
        }
        Debug.Log($"Drew Suit-{suits} in {draws} attempts.");
        return target;
    }

    private void TestBattle()
    {
        battle = battles.Add();

        CardLoot merchant = DrawUntilSuit("M");

        battle.StartBattle(merchant);

        CardLoot pirate1 = DrawUntilSuit("RGBV");
        pirate1.ownerId = 1;
        battle.Add(pirate1);

        CardLoot pirate2;

        for (int i = 0; i < 5; i++)
        {
            pirate2 = DrawUntilSuit("RGBV");
            pirate2.ownerId = 1;
            battle.Add(pirate2);
        }
    }
}
