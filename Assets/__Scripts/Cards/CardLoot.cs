using System.Collections.Generic;
using UnityEngine;

public enum eCardState { drawpile, hand, play, discard, score }

public class CardLoot : Card
{
    [Header("Dynamic: CardProspector")]
    public eCardState state = eCardState.drawpile;
    public int ownerId = -1;

    public int layoutId;
    public JsonLayoutSlot layoutSlot;

    protected override CardSpriteData CardSprites
    {
        get { return CardSpritesLootSO.SPRITES; }
    }

    public override void Init(char eSuit, int eRank, bool startFaceUp = true)
    {
        if (eSuit == 'M')
        {
            color = Color.goldenRod;
            colS = "GoldenRod";
        }
        // To do: color

        base.Init(eSuit, eRank, startFaceUp);
    }

    public override void OnMouseUpAsButton()
    {

    }
}
