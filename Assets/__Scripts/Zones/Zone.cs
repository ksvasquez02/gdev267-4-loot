using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.Rendering;

[RequireComponent(typeof(RectTransform))]
public class Zone : MonoBehaviour
{
    public enum SortOrder { stack, queue, lowValue, highValue }
    public enum Labels { star, player }

    protected RectTransform rectTrans;

    [Header("Inscribed")]
    [SerializeField]
    protected bool cardsFaceUp = true;
    [SerializeField]
    protected string layer;
    [SerializeField]
    protected CardLoot.eState cardState = CardLoot.eState.drawpile;
    [SerializeField]
    protected SortOrder order = SortOrder.stack;

    [Header("Dynamic", order=10)]
    [SerializeField]
    protected List<CardLoot> contents = new();
    private string label;

    public Vector3 Center {  get { return (Vector3)rectTrans.rect.center + transform.position; } }
    public List<CardLoot> Contents { get { return contents; } }
    public string Label { get { return label; } }
    public bool IsEmpty { get { return contents.Count == 0; }  }

    public delegate void ZoneChangeEvent(CardLoot newCard);
    public ZoneChangeEvent OnZoneChange;
    public ZoneChangeEvent OnZoneClick;

    private void Awake()
    {
        rectTrans = GetComponent<RectTransform>();
    }

    protected virtual void AddOne(CardLoot card)
    {
        card.gameObject.transform.SetParent(transform, false);
        card.FaceUp = cardsFaceUp;
        card.SetSpriteSortingLayer(layer);
        card.state = cardState;
        card.Outliner.DisplayOutline(false);
        AttachEventListeners(card);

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
        CardLoot card = RemoveAt(0);
        return card;
    }

    public virtual List<CardLoot> DrawAll()
    {
        List<CardLoot> cards = new();
        while (contents.Count > 0)
        {
            cards.Add(RemoveAt(0));
        }
        return cards;
    }


    public virtual CardLoot Remove(CardLoot card)
    {
        int index = contents.IndexOf(card);
        RemoveAt(index);
        return card;
    }

    private CardLoot RemoveAt(int index)
    {
        CardLoot card = contents[index];
        contents.RemoveAt(index);
        OnZoneChange?.Invoke(null);
        DettachEventListeners(card);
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

    public virtual void ChangeLabel(string label)
    {
        this.label = label;
        OnZoneChange?.Invoke(null);
    }

    private void AttachEventListeners(CardLoot card)
    {
        card.OnCardClicked += OnCardClicked;
        card.OnCardHoveredEnter += OnCardHoveredEnter;
        card.OnCardHoveredExit += OnCardHoveredExit;
    }
    private void DettachEventListeners(CardLoot card)
    {
        card.OnCardClicked -= OnCardClicked;
        card.OnCardHoveredEnter -= OnCardHoveredEnter;
        card.OnCardHoveredExit -= OnCardHoveredExit;
    }

    public virtual void OnCardClicked(CardLoot card)
    {
        LootGame.Instance.OnCardClicked(card, this);
    }
    public virtual void OnCardHoveredEnter(CardLoot card)
    {
        LootGame.Instance.OnCardHighlight(true, card, this);
    }
    public virtual void OnCardHoveredExit(CardLoot card)
    {
        LootGame.Instance.OnCardHighlight(false, card, this);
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
