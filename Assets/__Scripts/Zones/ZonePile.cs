using UnityEngine;

public class ZonePile : Zone
{

    [Header("Pile: Inscribed")]
    public Vector2 stagger = Vector2.zero;
    public int staggerChunk = 1;

    public override void Arrange()
    {
        for (int i = 0; i < contents.Count; i++)
        {
            CardLoot card = contents[i];
            card.transform.position = transform.position;

            int off = contents.Count - 1 - i;
            float chunk = Mathf.Ceil(off / staggerChunk);
            Vector2 offset = Vector2.zero + stagger * chunk;

            card.SetLocalPos(offset);
            card.SetSpriteSortingOrder(10 * off);
        }
    }
}
