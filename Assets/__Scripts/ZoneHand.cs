using UnityEngine;

public class ZoneHand : Zone
{
    private static string ORDER = "RGBVM";

    [Header("Hand: Inscribed", order = 2)]
    public float gap = 1f;
    public bool isReverse = false;

    private float Dir { get { return isReverse ? -1f : 1f; }  }

    public override void Arrange()
    {
        if (contents.Count <= 0) return;

        float cardW = contents[0].GetComponent<BoxCollider2D>().size.x;
        float gapCount = Mathf.Max(contents.Count - 1, 0);

        float preferredWidth = cardW * contents.Count + gap * gapCount;
        float maxWidth = rectTrans.rect.width;

        float useWidth = Mathf.Min(maxWidth, preferredWidth);
        float withoutFirst = useWidth - cardW;

        float slotW = withoutFirst / Mathf.Max(contents.Count - 1, 1); // Ignore first card
        float startX = -Dir * withoutFirst * 0.5f;

        for (int i = 0; i < contents.Count; i++)
        {
            CardLoot card = contents[i];
            Vector3 pos = Center;
            float adjusted = startX + Dir * i * slotW;
            pos.x += adjusted;
            card.transform.position = pos;

            Vector3 local = card.transform.localPosition;
            local.z = -i * 0.1f;
            card.SetLocalPos(local);

            card.SetSpriteSortingOrder(-200 + i * 3);
        }

        //LootGame.Instance.OverlayCardsHand();
    }

    protected override int CompareLow(CardLoot a, CardLoot b)
    {
        // Group by suits
        int aSuit = ORDER.IndexOf(a.suit);
        int bSuit = ORDER.IndexOf(b.suit);
        return base.CompareLow(a, b) + (aSuit - bSuit) * 10;
    }
}
