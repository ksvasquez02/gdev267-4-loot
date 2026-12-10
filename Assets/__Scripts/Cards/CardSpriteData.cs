using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSpriteData
{
    public Sprite[] Ranks { get; private set; }
    public Sprite[] Faces { get; private set; }
    public Sprite Back { get; private set; }
    public Dictionary<char, Sprite> Suits { get; private set; }

    public CardSpriteData(Sprite back, Sprite[] faceSprs, Sprite[] rankSprs, Dictionary<char, Sprite> suits)
    {
        Back = back;
        Faces = faceSprs;
        Ranks = rankSprs;
        Suits = suits;
    }

    public Sprite GetFace(string name)
    {
        foreach (Sprite spr in Faces)
        {
            if (spr.name == name) return spr;
        }
        return null;
    }
}