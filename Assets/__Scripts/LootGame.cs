using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

[RequireComponent(typeof(Deck))]
[RequireComponent(typeof(JsonParseLayout))]
public class LootGame : MonoBehaviour
{
    [Header("Dynamic")]
    public List<PlayerLoot> players;
    public List<CardLoot> drawPile;
    public List<CardLoot> discardPile;
    public List<SeaPile> playArea;

    public int startingHand = 5;
    public ZoneHand zHand;
    public Zone zDraw;

    public Battle battle;
    //public Zone zBattleM;
    //public Zone zBattlePS;

    private Transform layoutAnchor;
    private Deck deck;
    private JsonLayout jsonLayout;

    void Start()
    {
        jsonLayout = GetComponent<JsonParseLayout>().layout;
        deck = GetComponent<Deck>();

        deck.InitDeck();
        Deck.Shuffle(ref deck.cards);

        drawPile = ConvertCards(deck.cards);
        zDraw.Add(drawPile);

        AddCardToHand();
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

    int count = 0;
    private void AddCardToHand()
    {
        if (count >= startingHand) return;

        CardLoot drawn = zDraw.Draw();
        zHand.Add(drawn);
        count++;

        Invoke(nameof(AddCardToHand), 0.5f);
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
        CardLoot merchant = DrawUntilSuit("M");

        battle.StartBattle(merchant);

        CardLoot pirate1 = DrawUntilSuit("RGBV");
        pirate1.ownerId = 1;
        char suit = pirate1.suit;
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
