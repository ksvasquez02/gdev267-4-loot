using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(RectTransform))]
public class Zone : MonoBehaviour
{
    public enum SortOrder { stack, queue, lowValue, highValue }

    protected RectTransform rectTrans;

    [Header("Inscribed")]
    [SerializeField]
    protected SortOrder order = SortOrder.stack;

    [Header("Dynamic", order=10)]
    [SerializeField]
    protected List<CardLoot> contents = new();

    public Vector3 Center {  get { return (Vector3)rectTrans.rect.center + transform.position; } }
    public List<CardLoot> Contents { get { return contents; } }

    private void Awake()
    {
        rectTrans = GetComponent<RectTransform>();
    }

    public virtual void Add(CardLoot card)
    {
        card.gameObject.transform.SetParent(transform, false);

        switch (order)
        {
            case SortOrder.stack:
                contents.Add(card);
                break;
            case SortOrder.queue:
                contents.Insert(0, card);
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

        Arrange();
    }

    protected virtual int CompareLow(CardLoot a, CardLoot b)
    {
        return (a.rank >= b.rank) ? 1 : -1;
    }

    public virtual void Add(IEnumerable<CardLoot> cards)
    {
        foreach (CardLoot card in cards)
        {
            Add(card);
        }
    }

    protected virtual void Arrange()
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
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(center, rect.rect.size);
    }
}
