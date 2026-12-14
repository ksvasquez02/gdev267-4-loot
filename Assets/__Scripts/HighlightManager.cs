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

    public Color GetColorFromId(int id)
    {
        if (ActiveId == id) return colorFriendly;

        int relId = Game.GetRelativePlayerId(id);
        int normRel = relId % colorEnemy.Length;
        return colorEnemy[normRel];
    }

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

    public void HighlightCard(CardLoot card, Zone zone, bool isOn)
    {
        if (isOn) HighlightCard(card, zone);
        else HighlightCardOff(card, zone);
    }

    public void HighlightCard(CardLoot card, Zone zone)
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
                if (Game.Target == null) break;
                if (!Game.Target.HasZone(zone)) break;
                if (!card.IsMerchant)
                    HighlightBattleForPlayer(Game.Target, card.ownerId, true);
                else
                    HighlightBattle(Game.Target, true);
                break;

            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    public void HighlightCardOff(CardLoot card, Zone zone)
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
                if (Game.Target == null) break;
                if (!Game.Target.HasZone(zone)) break;
                if (!card.IsMerchant)
                    HighlightBattleForPlayer(Game.Target, card.ownerId, false);
                else
                    HighlightBattle(Game.Target, false);
                break;

            case CardLoot.eState.discard:
            case CardLoot.eState.score:
            default:
                break;
        }
    }

    public void HighlightBattle(Battle battle, bool isOn, int priority = 1)
    {
        CardLoot merchant = battle.merchantShip;
        if (merchant != null)
            ShowOutline(merchant, isOn, priority);

        HighlightBattleFleets(battle, -1, isOn, priority);
    }

    public void HighlightBattleOwn(Battle battle, bool isOn, int priority = 1)
    {
        CardLoot merchant = battle.merchantShip;
        if (merchant != null)
            ShowOutline(merchant, isOn, priority);

        HighlightBattleFleets(battle, ActiveId, isOn, priority);
    }


    public void HighlightBattleForPlayer(Battle battle, int id, bool isOn, int priority = 0)
    {
        CardLoot merchant = battle.merchantShip;
        if (merchant != null && merchant.ownerId == id)
            ShowOutline(merchant, isOn, priority);

        HighlightBattleFleets(battle, id, isOn, priority);
    }

    private void HighlightBattleFleets(Battle battle, int id, bool isOn, int priority)
    {
        foreach (Battle.Fleet fleet in battle.pirateFleets)
        {
            foreach (CardLoot card in fleet.pirates.Contents)
            {
                if (card.ownerId == id || id == -1)
                {
                    ShowOutline(card, isOn, priority);
                }
                else if (isOn)
                {
                    HideOutline(card, priority);
                }
            }
        }
    }

    public void HighlightAllForPlayer(int id, bool isOn, int priority = 0)
    {
        foreach(Battle battle in Game.Sea.Battles)
        {
            HighlightBattleForPlayer(battle, id, isOn, priority);
        }
    }

    public void UpdateCardOverlays()
    {
        foreach (CardLoot card in Game.ActivePlayer.hand.Contents)
        {
            bool validPhase = Game.Phase == LootGame.TurnPhase.main;
            bool playable = Game.IsPlayable(card, Game.Target);
            card.Outliner.DisplayOverlay(!validPhase || !playable);
        }
    }
}
