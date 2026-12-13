using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

[RequireComponent(typeof(Zone))]
public class PileScore : MonoBehaviour
{
    public enum eMode { score, count }

    private Zone _zone;
    public TMP_Text scoreText;
    public eMode mode = eMode.score;
    [SerializeField]
    private bool hideZero = true;
    [SerializeField]
    private bool useCardColor = false;

    private Color color = Color.white;

    public int Score
    {
        get
        {
            int score = 0;
            foreach(CardLoot c in _zone.Contents)
            {
                if (!c.IsFace) score += c.rank;
            }
            return score;
        }
    }

    public int Count
    {
        get { return _zone.Contents.Count; }
    }

    public int Value
    {
        get
        {
            switch (mode)
            {
                case eMode.score: return Score;
                case eMode.count: return Count;
                default: return 0;
            }
        }
    }

    private void Awake()
    {
        _zone = GetComponent<Zone>();
        _zone.OnZoneChange += Display;
    }

    private void Start()
    {
        Display();
    }

    private void Display()
    {
        string suffix = GetSuffix(_zone.Label);

        if (hideZero && Value == 0 && suffix == null)
        {
            scoreText.SetText("");
            return;
        }

        string text = $"{Value}{suffix ?? ""}";
        scoreText.SetText(text);

        if (useCardColor)
        {
            scoreText.color = color;
        }
    }

    private void Display(CardLoot newCard)
    {
        if (useCardColor && newCard != null)
        {
            color = newCard.color;
        }

        Display();
    }

    private string GetSuffix(string label)
    {
        switch (label)
        {
            case "Star": return "\n*!*";
            default: return null;
        }
    }
}
