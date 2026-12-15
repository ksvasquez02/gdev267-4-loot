using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LootConfig", menuName = "ScriptableObjects/LootConfig")]
public class LootConfig : ScriptableObject
{
    private static LootConfig S;

    public int playerCount;

    public List<Deck.Config> deckConfig = new();

    public void Init()
    {
        INIT_STATICS(this);
    }

    public static int PLAYER_COUNT
    {
        get { return (S != null) ? S.playerCount : -1; }
        set { if (S != null) S.playerCount = value; }
    }

    public static List<Deck.Config> DECK_CONFIG { get { return S.deckConfig ?? null; } }

    public static void INIT_STATICS(LootConfig lootConfig)
    {
        if (S != null)
        {
            return;
        }

        S = lootConfig;
    }
}
