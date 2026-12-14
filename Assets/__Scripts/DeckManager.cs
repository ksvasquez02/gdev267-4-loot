using System.Collections.Generic;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

[RequireComponent(typeof(Deck))]
public class DeckManager : MonoBehaviour
{
    [Header("Inscribed")]
    public Zone drawPile;
    public Zone discardPile;

    [Header("Dynamic")]
    [SerializeField]
    private List<CardLoot> deckList;
    private Deck deck;

    private LootGame Game { get { return LootGame.Instance; } }
    public Deck Deck { get { return deck; } }
    public List<CardLoot> DeckList { get { return deckList; } }
    public Zone DrawPile { get { return drawPile; } }
    public bool IsEmpty { get { return drawPile.Contents.Count <= 0; } }

    public void Init()
    {
        deck = GetComponent<Deck>();

        deck.InitDeck();
        Deck.Shuffle(ref deck.cards);

        deckList = ConvertCards(deck.cards);
        drawPile.Add(deckList);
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

    public CardLoot Draw()
    {
        return drawPile.Draw();
    }

    public List<CardLoot> Draw(int count)
    {
        List<CardLoot> cards = new();
        for (int i = 0; i < count; i++)
        {
            cards.Add(Draw());
        }
        return cards;
    }

    public void Discard(CardLoot card, int asPlayer = -1)
    {
        if (card.IsMerchant)
        {
            if (asPlayer >= 0)
            {
                Player player = Game.Players[asPlayer];
                player.AddToLoot(card);
                return;
            }
        }
        discardPile.Add(card);
    }

    public void Discard(IEnumerable<CardLoot> cards, int asPlayer = -1)
    {
        foreach (CardLoot card in cards)
        {
            Discard(card, asPlayer);
        }
    }
}
