using System;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(DeckManager))]
[RequireComponent(typeof(HighlightManager))]
[RequireComponent(typeof(UIManager))]
public class LootGame : MonoBehaviour
{
    public enum TurnPhase { start = 0, main, end, standby }
    public static string[] ALIASES = { "Ahoy", "Booty", "Cutlass", "Davey Jones" };

    public static LootGame Instance { get; private set; }

    #region Fields
    [Header("Inscribed")]
    [SerializeField]
    private GameObject prefabPlayer;
    [SerializeField]
    private int startingHand = 5;
    [SerializeField]
    private GameObject prefabPlayerHUD;
    [SerializeField]
    private Transform playAnchor;
    [SerializeField]
    private BattleLayout sea;
    [SerializeField]
    private BackgroundExpander expandBG;

    [Header("Dynamic")]
    [SerializeField]
    private List<Player> players;
    [SerializeField]
    private int activeId = 0;
    [SerializeField]
    private TurnPhase turnPhase = TurnPhase.start;
    [SerializeField]
    private Battle target;
    private float baseCamSize;

    private DeckManager _deck;
    private HighlightManager _highlight;
    private UIManager _ui;

    public List<Player> Players { get { return players; } }
    public int ActiveId { get { return activeId; } }
    public Player ActivePlayer { get { return players[activeId]; } }
    public TurnPhase Phase { get { return turnPhase; } }
    public Battle Target { get { return target; } }
    public Zone DrawPile { get { return _deck.DrawPile; } }
    public Zone DiscardPile { get { return _deck.discardPile; } }
    public BattleLayout Sea { get { return sea; } }
    public HighlightManager Highlight { get { return _highlight; } }
    #endregion

    #region Init
    private void Awake()
    {
        Instance = this;
        _deck = GetComponent<DeckManager>();
        _highlight = GetComponent<HighlightManager>();
        _ui = GetComponent<UIManager>();
    }

    void Start()
    {
        baseCamSize = Camera.main.orthographicSize;

        _deck.Init();

        if (LevelManager.Instance != null)
        {
            Init(LevelManager.Instance.playerCount);
        }
        else
        {
            Init(4);
        }
    }

    public void Init(int playerCount)
    {
        for (int i = 0; i < playerCount; i++)
        {
            InitPlayer(i);
        }

        _ui.Init();

        activeId = 0;
        StartTurn();
    }

    private void InitPlayer(int id)
    {
        GameObject playerGO = Instantiate(prefabPlayer, transform);
        Player player = playerGO.GetComponent<Player>();
        players.Add(player);

        playerGO.name = ALIAS(id);

        GameObject hud = Instantiate(prefabPlayerHUD, playAnchor);
        hud.name = $"{prefabPlayerHUD.name}_{id}";
        player.Init(hud, id);

        player.AddToHand(_deck.Draw(startingHand));
    }
    #endregion

    #region Turn Flow
    private void StartTurn()
    {
        // Set turn phase to start
        turnPhase = TurnPhase.start;

        // Display current player's HUD
        foreach (Player p in players)
        {
            p.DisplayHUD(false);
        }
        ActivePlayer.DisplayHUD(true);
        _highlight.UpdateCardOverlays();

        _ui.UpdateGameHUD();

        // Pause for the intro
        Invoke(nameof(RunTurnIntro), 0.5f);
    }

    private void RunTurnIntro()
    {
        if (turnPhase != TurnPhase.start) return;

        // Resolve all battles
        ResolveBattles();

        // Proceed to main phase
        turnPhase = TurnPhase.main;

        _ui.UpdateGameHUD();
        _highlight.UpdateCardOverlays();
    }

    private void ResolveBattles()
    {
        // If any battles won, discard all its cards (adding merchants to loot)
        foreach (Battle b in sea.Battles)
        {
            if (!b.ResolveBattle(activeId)) continue;
            List<CardLoot> toDiscard = b.ClearCards();
            _deck.Discard(toDiscard, activeId);
            ActivePlayer.ClearTarget(b);
        }
        sea.CleanBattles();

        // Update the active player's target if it wasn't won
        if (ActivePlayer.LastTarget != null)
        {
            sea.TargetBattle(ActivePlayer.LastTarget);
        }
    }

    private void CompleteTurn()
    {
        turnPhase = TurnPhase.end;
        _highlight.UpdateCardOverlays();
        Invoke(nameof(RunTurnEnd), 0.1f);
    }

    private void RunTurnEnd()
    {
        if (turnPhase != TurnPhase.end) return;
        _ui.ToggleNextTurnButton(true);
    }

    // Unity Event
    public void EnterStandby()
    {
        if (turnPhase != TurnPhase.end) return;
        turnPhase = TurnPhase.standby;

        if (CheckForGameOver())
        {
            GameOver();
            return;
        }

        _ui.DisplayStandbyScreen();
    }

    // Unity Event
    public void ExitStandby()
    {
        _ui.HideStandbyScreen();
        AdvanceTurn();
    }

    public void AdvanceTurn()
    {
        if (turnPhase != TurnPhase.standby) return; // TEST

        // Advance player turn
        activeId = GetNextId();

        // Reset target
        target = null;
        sea.ClearTarget();

        // Start a new turn
        StartTurn();
    }

    public bool CheckForGameOver()
    {
        return DrawPile.IsEmpty && ActivePlayer.Hand.IsEmpty;
    }

    public void GameOver()
    {
        if (turnPhase < TurnPhase.end) return;

        // Determine winner (multiple if tied)
        List<Player> winners = new();
        int highScore = -1;
        foreach(Player pl in players)
        {
            int playerScore = pl.GetLootTally();
            if (playerScore > highScore)
                winners.Clear();
            if (playerScore == highScore)
                winners.Add(pl);
        }

        _ui.DisplayGameOverScreen(winners);
    }
    #endregion

    #region Interaction
    public void OnCardClicked(CardLoot card, Zone zone)
    {
        // Only allowed to interact during the main phase
        if (turnPhase != TurnPhase.main) return;

        switch (card.state)
        {
            // Draw a card
            case CardLoot.eState.drawpile:
                DrawCardFromPile(card, zone);
                break;

            // Try to play a card from the hand
            case CardLoot.eState.hand:
                PlayCardFromHand(card, zone);
                break;

            // Handled by OnTargetBattle
            case CardLoot.eState.play:
                break;

            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    private void DrawCardFromPile(CardLoot topDeck, Zone drawPile)
    {
        // (Safety) Can't draw from a non-draw pile
        if (drawPile != DrawPile) return;

        CardLoot drawn = _deck.Draw();
        ActivePlayer.AddToHand(drawn);

        _highlight.HideOutline(topDeck);
        _highlight.HideOutline(drawn);
        _highlight.UpdateCardOverlays();

        CompleteTurn();
    }

    private void PlayCardFromHand(CardLoot card, Zone hand)
    {
        // (Safety) Can't play another player's hand
        if (card.ownerId != activeId || hand != ActivePlayer.Hand) return;

        // Play a merchant to sea
        if (card.IsMerchant)
        {
            hand.Remove(card);
            card.Outliner.DisplayOutline(false);

            Battle battle = sea.CreateBattle();
            battle.StartBattle(card);
            sea.TargetBattle(battle); // Target new battle

            CompleteTurn();
        }
        // Play a pirate (or admiral) to battle
        else if (target != null && target.IsPlayable(card))
        {
            hand.Remove(card);
            target.Add(card);

            _highlight.HighlightBattleOwn(target, true, 2);

            CompleteTurn();
        }
        // Discard a card (only allowed if the draw pile is empty)
        else if (DrawPile.IsEmpty)
        {
            Debug.Log($"Draw pile is empty and no valid target! Discarding card.");

            hand.Remove(card);
            _deck.Discard(card);

            CompleteTurn();
        }
    }

    public void OnTargetBattle(Battle battle)
    {
        // Set battle as target
        target = battle;
        ActivePlayer.lastTarget = target;

        // Highlight battle's merchant
        if (battle.merchantShip != null)
        {
            _highlight.HighlightBattleOwn(battle, true, 2);
        }

        // Show playable cards in hand
        _highlight.UpdateCardOverlays();
    }

    public void OnClearBattle(Battle battle)
    {
        if (battle != null && battle.merchantShip != null)
        {
            _highlight.HighlightBattleOwn(battle, false, 3);
        }
    }
    #endregion

    #region Events
    public void OnCardHighlight(bool isOn, CardLoot card, Zone zone)
    {
        if (isOn && turnPhase != TurnPhase.main) return;
        _highlight.HighlightCard(card, zone, isOn);
    }

    public void OnBattleHover(bool isOn, Battle battle)
    {
        if (isOn && turnPhase != TurnPhase.main) return;
        _highlight.HighlightBattle(battle, isOn);
    }

    public void OnExpandArea(int expansions, Vector2 offset)
    {
        // Adjust camera pos
        Vector3 camPos = Camera.main.transform.position;

        int expX = Mathf.FloorToInt((expansions + 1) / 2);
        int expY = Mathf.FloorToInt(expansions / 2);

        camPos.x = 0.5f * expX * offset.x;
        camPos.y = 0.5f * expY * offset.y;
        Camera.main.transform.position = camPos;

        // Expand camera size
        float widthRatio = (float)Screen.width / Screen.height;
        float baseCamWidth = baseCamSize * widthRatio;

        float expandMultiX = 1 + Mathf.Abs(offset.x * expX) / (baseCamWidth * 2);
        float expandMultiY = 1 + Mathf.Abs(offset.y * expY) / (baseCamSize * 2);

        float camSize = baseCamSize * Mathf.Max(expandMultiX, expandMultiY);
        Camera.main.orthographicSize = camSize;

        float largestSize = Mathf.Max(camSize, camSize * widthRatio) * 2;
        expandBG.ExpandToSize(largestSize);
    }

    #endregion

    #region Helpers
    public int GetNextId()
    {
        int id = activeId;
        id++;
        if (id >= players.Count) id -= players.Count;
        return id;
    }

    public int GetRelativePlayerId(int id)
    {
        int curr = ActiveId;
        int count = players.Count;
        // Transforms player id into id relative to current player's turn
        // curr => -1, curr + 1 => 0, curr + 2 => 1, etc.
        int offset = ((id + curr * (count - 1)) % count) - 1;
        return offset;
    }

    public bool IsPlayable(CardLoot card, Battle target = null)
    {
        if (card.IsMerchant) return true;

        if (target != null && target.IsPlayable(card))
        {
            return true;
        }

        return DrawPile.IsEmpty;
    }

    public static string ALIAS(int id)
    {
        return $"P{id+1} \"{ALIASES[id]}\"";
    }
    #endregion
}
