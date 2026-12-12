using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardSprites", menuName = "ScriptableObjects/CardSpritesLoot")]
public class CardSpritesLootSO : CardSpritesBaseSO
{
    [Header("Card Stock")]
    public Sprite cardBack;
    public Sprite cardBackGold;
    public Sprite cardFront;
    public Sprite cardFrontGold;

    [Header("Suits")]
    public Sprite suitPirateR;
    public Sprite suitPirateG;
    public Sprite suitPirateB;
    public Sprite suitPirateV;
    public Sprite suitMerchant;

    [Header("Suit Colors")]
    public Color colorPirateR;
    public Color colorPirateG;
    public Color colorPirateB;
    public Color colorPirateV;
    public Color colorMerchant;

    [Header("Pip Sprites")]
    public Sprite[] faceSprites;
    public Sprite[] rankSprites;

    //private static CardSpritesLootSO S;
    //public static CardSpriteData SPRITES;
    public static Dictionary<char, Sprite> SUITS { get; private set; }
    public static Dictionary<char, Color> COLORS { get; private set; }

    public override void Init()
    {
        INIT_STATICS(this);
    }

    public static void INIT_STATICS(CardSpritesLootSO cSS0)
    {
        if (SPRITES != null)
        {
            Debug.LogError("CardSpritesLootSO.S can’t be set a 2nd time!");
            return;
        }

        SUITS = new Dictionary<char, Sprite>()
        {
            {'R', cSS0.suitPirateR },
            {'G', cSS0.suitPirateG },
            {'B', cSS0.suitPirateB },
            {'V', cSS0.suitPirateV },
            {'M', cSS0.suitMerchant }
        };

        COLORS = new Dictionary<char, Color>()
        {
            {'R', cSS0.colorPirateR },
            {'G', cSS0.colorPirateG },
            {'B', cSS0.colorPirateB },
            {'V', cSS0.colorPirateV },
            {'M', cSS0.colorMerchant }
        };

        SPRITES = new CardSpriteData(cSS0.cardBack, cSS0.faceSprites, cSS0.rankSprites, SUITS, COLORS);
    }
}