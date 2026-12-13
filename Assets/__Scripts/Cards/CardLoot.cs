using System.Collections.Generic;
using UnityEngine;

public class CardLoot : Card
{
    public enum eState { drawpile, hand, play, discard, score }

    [Header("Dynamic: CardProspector")]
    public eState state = eState.drawpile;
    public int ownerId = -1;

    public delegate void CardEvent(CardLoot card);
    public CardEvent OnCardClicked;

    protected override CardSpriteData CardSprites
    {
        get { return CardSpritesLootSO.SPRITES; }
    }

    public bool IsMerchant { get { return suit == 'M' && rank < 9; } }
    public bool IsFace { get { return rank >= 9; } }

    public override void Init(char eSuit, int eRank, bool startFaceUp = true)
    {
        if (CardSprites.Colors.TryGetValue(eSuit, out Color suitCol))
        {
            color = suitCol;
        }

        base.Init(eSuit, eRank, startFaceUp);
    }

    public override void OnMouseUpAsButton()
    {
        OnCardClicked?.Invoke(this);
    }
}
