using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Deck))]
[RequireComponent(typeof(JsonParseLayout))]
public class LootGame : MonoBehaviour
{
    [Header("Dynamic")]
    public List<PlayerLoot> players;
    public List<CardLoot> drawPile;
    public List<CardLoot> discardPile;
    public List<SeaPile> playArea;

    private Transform layoutAnchor;
    private Deck deck;
    private JsonLayout jsonLayout;

    void Start()
    {
        jsonLayout = GetComponent<JsonParseLayout>().layout;
        deck = GetComponent<Deck>();

        deck.InitDeck();
        //Deck.Shuffle(ref deck.cards);

        drawPile = ConvertCards(deck.cards);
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
}
