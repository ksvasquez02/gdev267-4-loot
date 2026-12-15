using UnityEngine;

public abstract class CardSpritesBaseSO : ScriptableObject
{
    public static CardSpriteData SPRITES { get; protected set; }
    public abstract void Init();

    public static Sprite[] RANKS
    {
        get { return SPRITES.Ranks; }
    }

    public static Sprite GET_FACE(string name)
    {
        return SPRITES.GetFace(name);
    }

    public static Sprite BACK
    {
        get { return SPRITES.Back; }
    }

    public static void RESET()
    {
        SPRITES = null;
    }
}
