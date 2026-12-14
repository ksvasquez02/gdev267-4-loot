using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    [SerializeField]
    private TMP_Text hudTextPlayer;
    [SerializeField]
    private Button hudButtonNextTurn;
    [SerializeField]
    private GameObject standbyScreen;
    [SerializeField]
    private TMP_Text standbyTextReady;
    [SerializeField]
    private Button standbyButtonStart;

    private LootGame Game { get { return LootGame.Instance; } }

    public void UpdateGameHUD()
    {
        ToggleNextTurnButton(false);
        hudTextPlayer.SetText(GetPlayerName(Game.ActiveId));
    }

    public void DisplayStandbyScreen()
    {
        ToggleNextTurnButton(false);

        standbyScreen.SetActive(true);

        int nextPlayerId = Game.GetNextId();
        standbyTextReady.SetText($"Ready {GetPlayerName(nextPlayerId)}");
    }
    public void HideStandbyScreen()
    {
        standbyScreen.SetActive(false);
    }

    public void ToggleNextTurnButton(bool toggle)
    {
        hudButtonNextTurn.interactable = toggle;
    }

    private string GetPlayerName(int id)
    {
        return $"P{id + 1} " + $"\"{LootGame.ALIASES[id]}\"";
    }
}
