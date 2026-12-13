using Unity.Multiplayer.PlayMode;
using UnityEngine;

public class HighlightManager : MonoBehaviour
{
    [SerializeField]
    private Color colorFriendly;
    [SerializeField]
    private Color colorEnemy1;
    [SerializeField]
    private Color colorEnemy2;
    [SerializeField]
    private Color colorEnemy3;

    private LootGame Game { get { return LootGame.Instance; } }
    private int CurrentTurn { get { return Game.CurrentTurn; } }

    private void ColorOutline(CardLoot card)
    {
        if (card.ownerId == CurrentTurn)
        {
            card.Outliner.SetOutlineColor(colorFriendly);
        }
        else
        {
            card.Outliner.SetOutlineColor(colorEnemy1);
        }
    }

    public void HighlightCard(CardLoot card)
    {
        CardLoot topDraw = Game.DrawPile.Contents[0];

        switch (card.state)
        {
            case CardLoot.eState.drawpile:
                if (topDraw != null)
                    topDraw.Outliner.DisplayOutline(true);
                break;

            case CardLoot.eState.hand:
                if (card.ownerId == CurrentTurn && !card.Outliner.IsOverlay)
                    card.Outliner.DisplayOutline(true);
                break;

            case CardLoot.eState.play:
                if (!card.IsMerchant)
                    ColorOutline(card);
                    card.Outliner.DisplayOutline(0, true);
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

    public void HighlightBattle(bool isOn, Battle battle)
    {
        CardLoot merchant = battle.merchantShip;
        ColorOutline(merchant);
        merchant.Outliner.DisplayOutline(1, isOn);

        foreach (Battle.Fleet fleet in battle.pirateFleets)
        {
            foreach (CardLoot card in fleet.pirates.Contents)
            {
                if (card.ownerId == CurrentTurn)
                {
                    card.Outliner.DisplayOutline(1, isOn);
                }
            }
        }
    }

    public void OverlayCardsHand()
    {
        Debug.Log("Updating Overlays!");
        foreach (CardLoot card in Game.CurrentPlayer.hand.Contents)
        {
            bool playable = Game.CardIsPlayable(card, Game.Target);
            card.Outliner.DisplayOverlay(!playable);
        }
    }
}
