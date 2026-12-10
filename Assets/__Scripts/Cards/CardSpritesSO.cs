using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardSprites", menuName = "ScriptableObjects/CardSpritesSO")]
public class CardSpritesSO : CardSpritesBaseSO
{
    [Header("Card Stock")]
    public Sprite cardBack;
    public Sprite cardBackGold;
    public Sprite cardFront;
    public Sprite cardFrontGold;

    [Header("Suits")]
    public Sprite suitClub;
    public Sprite suitDiamond;
    public Sprite suitHeart;
    public Sprite suitSpade;

    [Header("Pip Sprites")]
    public Sprite[] faceSprites;
    public Sprite[] rankSprites;

    //private static CardSpritesSO S;
    //public static CardSpriteData SPRITES;
    public static Dictionary<char, Sprite> SUITS { get; private set; }

    public override void Init()
    {
        INIT_STATICS(this);
    }

    public static void INIT_STATICS(CardSpritesSO cSS0)
    {
        if (SPRITES != null)
        {
            Debug.LogError("CardSpritesSO.S can’t be set a 2nd time!");
            return;
        }

        SUITS = new Dictionary<char, Sprite>()
        {
            {'C', cSS0.suitClub },
            {'D', cSS0.suitDiamond },
            {'H', cSS0.suitHeart },
            {'S', cSS0.suitSpade }
        };

        SPRITES = new CardSpriteData(cSS0.cardBack, cSS0.faceSprites, cSS0.rankSprites, SUITS);
    }
}
