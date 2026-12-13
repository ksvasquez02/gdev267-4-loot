using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Deck))]
public class LootGame : MonoBehaviour
{
    public enum TurnPhase { start, main, wait }
    public static string[] ALIASES = { "Ahoy", "Booty", "Chest", "Davey Jones" };

    public static LootGame Instance { get; private set; }

    [Header("Inscribed")]
    public List<Player> players;
    public GameObject prefabPlayerHUD;
    public int startingHand = 5;
    public Transform anchor;
    public Zone drawPile;
    public Zone discardPile;
    public BattleLayout sea;
    public TMP_Text turnDisplay;

    [Header("Dynamic")]
    public List<CardLoot> deckList;
    private Deck deck;
    private int currentTurn = 0;
    private TurnPhase turnPhase = TurnPhase.start;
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
            InitPlayer(i);
        }

        StartTurn(0);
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

    private void InitPlayer(int id)
    {
        Player player = players[id];

        GameObject hud = Instantiate(prefabPlayerHUD, anchor);
        hud.name = $"{prefabPlayerHUD.name}_{id}";
        player.Init(hud, id);

        player.AddToHand(Draw(6));
    }
    
    private void StartTurn(int id)
    {
        turnPhase = TurnPhase.start;
        currentTurn = id;

        foreach (Player p in players)
        {
            p.DisplayHUD(false);
        }
        CurrentPlayer.DisplayHUD(true);
        OverlayCardsHand();

        if (turnDisplay != null)
        {
            turnDisplay.SetText($"Player {id} \"{ALIASES[id]}\"");
        }

        Invoke(nameof(RunTurnIntro), 0.5f);
    }

    private void RunTurnIntro()
    {
        ResolveBattles();
        turnPhase = TurnPhase.main;
    }

    private void ResolveBattles()
    {
        foreach (Battle b in sea.battles)
        {
            if (!b.ResolveBattle(currentTurn)) continue;
            Discard(b.ClearCards());
        }
        sea.CleanBattles();

        if (CurrentPlayer.lastTarget != null)
        {
            sea.TargetBattle(CurrentPlayer.lastTarget);
        }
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
                CurrentPlayer.AddToLoot(card);
                return;
            }
        }
        discardPile.Add(card);
    }

    private void Discard(IEnumerable<CardLoot> cards)
    {
        foreach(CardLoot card in cards)
        {
            Discard(card);
        }
    }

    public void OnCardClicked(CardLoot card, Zone zone)
    {
        if (turnPhase != TurnPhase.main) return;
        switch (card.state)
        {
            case CardLoot.eState.drawpile:
                CurrentPlayer.AddToHand(Draw());
                card.Outliner.DisplayOutline(false);
                OverlayCardsHand();
                AdvanceTurn();
                break;
            case CardLoot.eState.hand:
                if (card.ownerId == currentTurn && zone == CurrentPlayer.hand)
                {
                    PlayCardFromHand(card, zone);
                }
                break;
            case CardLoot.eState.play:
            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    private void PlayCardFromHand(CardLoot card, Zone hand)
    {
        // Play a merchant to sea
        if (card.IsMerchant)
        {
            hand.Remove(card);
            card.Outliner.DisplayOutline(false);

            Battle battle = sea.CreateBattle();
            battle.StartBattle(card);
            sea.TargetBattle(battle); // Target new battle

            AdvanceTurn();
        }
        // Play a pirate (or admiral) to battle
        else if (target != null)
        {
            if (!target.IsPlayable(card))
            {
                Debug.LogWarning($"Can't play card {card.gameObject.name} to battle {target.gameObject.name}");
                return;
            }

            hand.Remove(card);
            card.Outliner.DisplayOutline(false);

            target.Add(card);

            AdvanceTurn();
        }
    }

    public void OnTargetBattle(Battle battle)
    {
        target = battle;
        CurrentPlayer.lastTarget = target;
        OverlayCardsHand();
    }

    public void AdvanceTurn()
    {
        currentTurn++;
        if (currentTurn >= players.Count)
            currentTurn -= players.Count;

        sea.ClearTarget();
        target = null;
        StartTurn(currentTurn);
    }

    public void OnCardHighlight(CardLoot card)
    {
        if (turnPhase != TurnPhase.main) return;

        CardLoot topDraw = drawPile.Contents[0];

        switch (card.state)
        {
            case CardLoot.eState.drawpile:
                if (topDraw != null)
                    topDraw.Outliner.DisplayOutline(true);
                break;

            case CardLoot.eState.hand:
                if (card.ownerId == currentTurn && !card.Outliner.IsOverlay)
                    card.Outliner.DisplayOutline(true);
                break;

            case CardLoot.eState.play:
                if (!card.IsMerchant)
                    card.Outliner.DisplayOutline(0, true);
                break;

            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    public void OnBattleHover(bool isOn, Battle battle)
    {
        if (isOn && turnPhase != TurnPhase.main) return;

        battle.merchantShip.Outliner.DisplayOutline(1, isOn);

        foreach(Battle.Fleet fleet in battle.pirateFleets)
        {
            foreach(CardLoot card in fleet.pirates.Contents)
            {
                if (card.ownerId == currentTurn)
                {
                    card.Outliner.DisplayOutline(1, isOn);
                }
            }
        }
    }

    public void OnCardHighlightOff(CardLoot card)
    {
        CardLoot topDraw = drawPile.Contents[0];

        switch (card.state)
        {
            case CardLoot.eState.drawpile:
                if (topDraw != null)
                    topDraw.Outliner.DisplayOutline(false);
                break;

            case CardLoot.eState.hand:
                card.Outliner.DisplayOutline(false);
                break;

            case CardLoot.eState.play:
                if (!card.IsMerchant)
                    card.Outliner.DisplayOutline(0, false);
                break;

            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    public void OverlayCardsHand()
    {
        Debug.Log("Updating Overlays!");
        foreach(CardLoot card in CurrentPlayer.hand.Contents)
        {
            bool playable = CardIsPlayable(card, target);
            card.Outliner.DisplayOverlay(!playable);
        }
    }

    public bool CardIsPlayable(CardLoot card, Battle target)
    {
        if (card.IsMerchant) return true;

        if (target == null)
        {
            if (!card.IsMerchant) return false;
        }

        return target.IsPlayable(card);
    }

    public static string PLAYER(int id)
    {
        return $"Player {id} \"{ALIASES[id]}\"";
    }
}
