using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField]
    private TMP_Text hudTextPlayer;
    [SerializeField]
    private Button hudButtonNextTurn;
    [SerializeField]
    private Transform hudAnchorStatus;
    [SerializeField]
    private GameObject prefabHudStatus;
    private List<PlayerStatus> hudStatuses = new();

    [Header("Standby")]
    [SerializeField]
    private GameObject standbyScreen;
    [SerializeField]
    private TMP_Text standbyTextReady;

    [Header("Game Over")]
    [SerializeField]
    private GameObject gameOverScreen;
    [SerializeField]
    private TMP_Text gameOverTextWinner;

    private LootGame Game { get { return LootGame.Instance; } }

    public void Init()
    {
        foreach (Player player in Game.Players)
        {
            GameObject statusGO = Instantiate(prefabHudStatus, hudAnchorStatus);
            PlayerStatus status = statusGO.GetComponent<PlayerStatus>();
            status.playerId = player.id;
            hudStatuses.Add(status);
        }
    }

    public void UpdateGameHUD()
    {
        ToggleNextTurnButton(false);
        hudTextPlayer.SetText(LootGame.ALIAS(Game.ActiveId));

        foreach (PlayerStatus ps in hudStatuses)
        {
            Player player = Game.Players[ps.playerId];

            ps.textName.SetText(LootGame.ALIAS(ps.playerId));
            ps.textCountCards.SetText("{0}", player.Hand.Contents.Count);
            ps.textCountLoot.SetText("{0}", player.GetLootTally());

            Color statusColor = Game.Highlight.GetColorFromId(ps.playerId);
            ps.ApplyColor(statusColor);
        }
    }

    public void DisplayStandbyScreen()
    {
        ToggleNextTurnButton(false);

        standbyScreen.SetActive(true);

        int nextPlayerId = Game.GetNextId();
        standbyTextReady.SetText($"Ready {LootGame.ALIAS(nextPlayerId)}");
    }

    public void HideStandbyScreen()
    {
        standbyScreen.SetActive(false);
    }

    public void DisplayGameOverScreen(List<Player> players)
    {
        ToggleNextTurnButton(false);

        gameOverScreen.SetActive(true);

        List<string> names = new();
        foreach (Player pl in players) names.Add(LootGame.ALIASES[pl.id]);

        string winnerStr = players.Count > 0 ? "Winner:\n" : "Tie! Winners:\n";
        string nameStr = string.Join(", ", names);

        gameOverTextWinner.SetText(winnerStr + nameStr);
    }

    public void ToggleNextTurnButton(bool toggle)
    {
        hudButtonNextTurn.interactable = toggle;
    }
}
