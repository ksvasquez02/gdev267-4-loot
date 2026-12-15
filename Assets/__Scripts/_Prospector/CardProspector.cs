using System.Collections.Generic;
using UnityEngine;

public enum eProspectorCardState { drawpile, mine, target, discard }

public class CardProspector : Card
{
    [Header("Dynamic: CardProspector")]
    public eProspectorCardState state = eProspectorCardState.drawpile;
    public List<CardProspector> hiddenBy = new();
    public int layoutID;
    public JsonLayoutSlot layoutSlot;

    public override void OnMouseUpAsButton()
    {
        //base.OnMouseUpAsButton();
        Prospector.CARD_CLICKED(this);
    }
}
