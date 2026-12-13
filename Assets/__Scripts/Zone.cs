using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(RectTransform))]
public class Zone : MonoBehaviour
{
    public enum SortOrder { stack, queue, lowValue, highValue }

    protected RectTransform rectTrans;

    [Header("Inscribed")]
    [SerializeField]
    protected bool cardsFaceUp = true;
    [SerializeField]
    protected SortingLayer layer;
    [SerializeField]
    protected CardLoot.eState cardState = CardLoot.eState.drawpile;
    [SerializeField]
    protected SortOrder order = SortOrder.stack;

    [Header("Dynamic", order=10)]
    [SerializeField]
    protected List<CardLoot> contents = new();

    public Vector3 Center {  get { return (Vector3)rectTrans.rect.center + transform.position; } }
    public List<CardLoot> Contents { get { return contents; } }

    public delegate void ZoneChangeEvent(CardLoot newCard);
    public ZoneChangeEvent OnZoneChange;

    private void Awake()
    {
        rectTrans = GetComponent<RectTransform>();
    }

    protected virtual void AddOne(CardLoot card)
    {
        card.gameObject.transform.SetParent(transform, false);
        card.FaceUp = cardsFaceUp;
        card.SetSpriteSortingLayer(layer.name);
        card.state = cardState;

        switch (order)
        {
            case SortOrder.stack:
                contents.Insert(0, card);
                break;
            case SortOrder.queue:
                contents.Add(card);
                break;
            case SortOrder.lowValue:
                contents.Add(card);
                contents.Sort(delegate (CardLoot a, CardLoot b)
                {
                    return CompareLow(a,b);
                });
                break;
            case SortOrder.highValue:
            default:
                Debug.LogWarning($"Sorting not implemented: {order}!");
                contents.Add(card);
                break;
        }

        OnZoneChange?.Invoke(card);
    }

    public virtual void Add(CardLoot card)
    {
        AddOne(card);
        Arrange();
    }

    public virtual void Add(IEnumerable<CardLoot> cards)
    {
        foreach (CardLoot card in cards)
        {
            AddOne(card);
        }
        Arrange();
    }

    public virtual CardLoot Draw()
    {
        CardLoot card = contents[0];
        contents.RemoveAt(0);
        OnZoneChange?.Invoke(null);
        Arrange();
        return card;
    }

    protected virtual int CompareLow(CardLoot a, CardLoot b)
    {
        return (a.rank >= b.rank) ? 1 : -1;
    }

    public virtual void Arrange()
    {
        foreach (CardLoot card in contents)
        {
            card.transform.position = transform.position;
        }
    }

    private void OnDrawGizmosSelected()
    {
        var rect = GetComponent<RectTransform>();
        Vector3 center = transform.position + (Vector3)rect.rect.center;
        Vector3 size = rect.rect.size * transform.lossyScale;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(center, size);
    }
}
