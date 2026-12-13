using TMPro;
using UnityEngine;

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

    [SerializeField]
    private Color color = Color.white;

    public int Score
    {
        get
        {
            int score = 0;
            foreach(Card c in _zone.Contents)
            {
                score += c.rank;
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
        //color = scoreText.color;
        Display();
    }

    private void Display()
    {
        if (hideZero && Value == 0)
        {
            scoreText.SetText("");
            return;
        }

        scoreText.SetText("{0}", Value);

        if (useCardColor)
        {
            scoreText.color = color;
        }
    }

    private void Display(CardLoot newCard)
    {
        if (useCardColor && newCard != null)
        {
            Debug.Log(newCard.color);
            Debug.Log(newCard.colS);
            color = newCard.color;
        }
        Display();
    }
}
