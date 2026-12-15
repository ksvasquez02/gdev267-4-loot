using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[RequireComponent(typeof(BezierMover))]
[RequireComponent(typeof(TMP_Text))]
public class FloatingScore : MonoBehaviour
{
    static List<FloatingScore> FS_ALL = new();

    private TMP_Text textField;
    private BezierMover mover;

    [Header("Inscribed")]
    public float[] fontSizes = { 10, 56, 48 }; // Scaled via a Bezier curve    // a

    [Header("Dynamic")]
    [SerializeField]
    private int _score = 0; // The backing field for score                     // b
    public int score
    {
        get { return (_score); }                                               // c
        set
        {
            _score = value;
            textField.text = _score.ToString("#,##0");// The 0 is a zero       // d
        }

    }

    public delegate void FloatingScoreDelegate(FloatingScore fs);
    public event FloatingScoreDelegate FSCallbackEvent;

    private void Awake()
    {
        textField = GetComponent<TMP_Text>();
        mover = GetComponent<BezierMover>();
    }

    public void Init(List<Vector2> pts, float tDur = 1, float tStart = 0)
    {
        mover.completionEvent.AddListener(MoverCompleteCallback);
        mover.Init(pts, tDur, tStart);
    }

    void Update()
    {
        if (mover.state == BezierMover.eState.active)
        {
            if (fontSizes != null && fontSizes.Length > 0)
            {
                float size = Utils.Bezier(mover.UCurved, fontSizes);
                textField.fontSize = size;
            }
        }
    }

    void MoverCompleteCallback()
    {
        if (FSCallbackEvent != null)
        {
            FSCallbackEvent(this);
            FSCallbackEvent = null;
            Destroy(gameObject);
        }
    }

    public void FSCallback(FloatingScore fs)
    {
        score += fs.score;
    }

    static public void REROUTE_TO_SCOREBOARD()
    {
        Vector2 fsPosEnd = new(0.5f, 0.9f);
        foreach(FloatingScore fs in FS_ALL)
        {
            fs.mover.bezierPts[fs.mover.bezierPts.Count - 1] = fsPosEnd;
            fs.FSCallbackEvent = null;
            fs.FSCallbackEvent += ScoreBoard.FS_CALLBACK;
        }
        FS_ALL.Clear();
    }
}
