using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
    public int playerId = -1;

    public TMP_Text textName;
    public TMP_Text textCountCards;
    public TMP_Text textCountLoot;
    public List<Image> images;

    public void ApplyColor(Color color)
    {
        textName.color = color;
        textCountCards.color = color;
        textCountLoot.color = color;

        foreach (Image image in images)
        {
            image.color = color;
        }
    }

    public void OnHoverEnter()
    {
        LootGame.Instance.Highlight.HighlightAllForPlayer(playerId, true);
    }

    public void OnHoverExit()
    {
        LootGame.Instance.Highlight.HighlightAllForPlayer(playerId, false);
    }
}
