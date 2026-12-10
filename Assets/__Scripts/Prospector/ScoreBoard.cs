using UnityEngine;
using TMPro;
using System.Collections.Generic;

[RequireComponent(typeof(TMP_Text))]
public class ScoreBoard : MonoBehaviour
{
    private static ScoreBoard S;
    
    private TMP_Text textMP;

    [Header("Dynamic")]
    [SerializeField]
    private int _score = 0;

    public int Score
    {
        get { return _score; }
        set
        {
            _score = value;
            textMP.text = _score.ToString("#,##0");
        }
    }

    public static int SCORE
    {
        get { return S.Score; }
        set { S.Score = value; }
    }

    void Awake()
    {
        if (S != null) Debug.LogError("ScoreBoard.S is already");
        S = this;
        textMP = GetComponent<TMP_Text>();
    }

    static public void FS_CALLBACK(FloatingScore fs)
    {
        SCORE += fs.score;
    }
}
