using Unity.Multiplayer.PlayMode;
using UnityEngine;

public class HighlightManager : MonoBehaviour
{
    [SerializeField]
    private Color colorFriendly;
    [SerializeField]
    private Color[] colorEnemy;
    [SerializeField]
    private Color colorGame;

    private LootGame Game { get { return LootGame.Instance; } }
    private int ActiveId { get { return Game.ActiveId; } }


    public void ColorOutline(CardLoot card)
    {
        if (card.ownerId == ActiveId)
        {
            card.Outliner.SetOutlineColor(colorFriendly);
        }
        else if (card.ownerId <= -1)
        {
            card.Outliner.SetOutlineColor(colorFriendly);
        }
        else
        {
            int relId = Game.GetRelativePlayerId(card.ownerId);
            int normRel = relId % colorEnemy.Length;
            card.Outliner.SetOutlineColor(colorEnemy[normRel]);
        }
    }

    public void ShowOutline(CardLoot card, bool isOn, int priority = -1)
    {
        ColorOutline(card);
        if (priority > -1)
        {
            card.Outliner.DisplayOutline(priority, isOn);
            return;
        }
        card.Outliner.DisplayOutline(isOn);
    }
    public void ShowOutline(CardLoot card, int priority = -1)
    {
        ShowOutline(card, true, priority);
    }
    public void HideOutline(CardLoot card, int priority = -1)
    {
        ShowOutline(card, false, priority);
    }

    public void HighlightCard(CardLoot card, bool isOn)
    {
        if (isOn) HighlightCard(card);
        else HighlightCardOff(card);
    }

    public void HighlightCard(CardLoot card)
    {
        CardLoot topDraw = Game.DrawPile.Contents[0];

        switch (card.state)
        {
            case CardLoot.eState.drawpile:
                if (topDraw != null) ShowOutline(topDraw);
                break;

            case CardLoot.eState.hand:
                if (card.ownerId == ActiveId && !card.Outliner.IsOverlay)
                    ShowOutline(card);
                break;

            case CardLoot.eState.play:
                if (!card.IsMerchant) ShowOutline(topDraw, 0);
                break;

            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    public void HighlightCardOff(CardLoot card)
    {
        CardLoot topDraw = Game.DrawPile.Contents[0];

        switch (card.state)
        {
            case CardLoot.eState.drawpile:
                if (topDraw != null) HideOutline(topDraw);
                break;

            case CardLoot.eState.hand:
                HideOutline(card);
                break;

            case CardLoot.eState.play:
                if (!card.IsMerchant) HideOutline(card, 0);
                break;

            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    public void HighlightBattle(Battle battle, bool isOn)
    {
        CardLoot merchant = battle.merchantShip;
        ShowOutline(merchant, isOn, 1);

        foreach (Battle.Fleet fleet in battle.pirateFleets)
        {
            foreach (CardLoot card in fleet.pirates.Contents)
            {
                if (card.ownerId == ActiveId)
                {
                    ShowOutline(card, isOn, 1);
                }
            }
        }
    }

    public void UpdateCardOverlays()
    {
        foreach (CardLoot card in Game.ActivePlayer.hand.Contents)
        {
            bool playable = LootGame.IS_PLAYABLE(card, Game.Target);
            card.Outliner.DisplayOverlay(!playable);
        }
    }
}
