using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum eScoreEvent
{
    draw,
    mine,
    gameWin,
    gameLoss
}

public class ScoreManager : MonoBehaviour
{
    static private ScoreManager S;

    static public string KEY_HIGH_SCORE = "ProspectorHighScore";

    static public int SCORE_FROM_PREV_ROUND = 0;
    static public int SCORE_THIS_ROUND = 0;
    static public int HIGH_SCORE = 0;

    [Header("Inscribed")]
    public GameObject floatingScorePrefab;

    public float floatDuration = 0.75f;
    public Vector2 fsPosMid = new(0.5f, 0.90f);
    public Vector2 fsPosRun = new(0.5f, 0.75f);
    public Vector2 fsPosMid2 = new(0.4f, 1.0f);
    public Vector2 fsPosEnd = new(0.5f, 0.95f);

    [Tooltip("If true, then score events are logged to the Console.")]
    public bool logScoreEvents = true;

    [Header("Dynamic")]
    public int chain;
    public int scoreRun;
    public int score;

    [Header("Check this box to reset the ProspectorHighScore to 100")]
    public bool checkToResetHighScore = false;

    private Transform canvasTrans;
    private FloatingScore fsFirstInRun;

    static public int CHAIN { get { return S.chain; } }
    static public int SCORE { get { return S.score; } }
    static public int SCORE_RUN { get { return S.scoreRun; } }


    private void Awake()
    {
        if (S != null) Debug.LogError("ScoreManager.S is already set!");
        S = this;

        if (PlayerPrefs.HasKey(KEY_HIGH_SCORE))
        {
            HIGH_SCORE = PlayerPrefs.GetInt(KEY_HIGH_SCORE);
        }

        score += SCORE_FROM_PREV_ROUND;
        SCORE_THIS_ROUND = 0;
    }

    private void Start()
    {
        ScoreBoard.SCORE = SCORE;
        canvasTrans = GameObject.Find("Canvas").transform;
    }

    static public void TALLY(eScoreEvent evt)
    {
        S.Tally(evt);
    }

    private void Tally(eScoreEvent evt)
    {
        switch (evt)
        {
            case eScoreEvent.mine:
                chain++;
                scoreRun += chain;
                break;
            case eScoreEvent.draw:
            case eScoreEvent.gameWin:
            case eScoreEvent.gameLoss:
                chain = 0;
                score += scoreRun;
                scoreRun = 0;
                break;
        }

        string scoreStr = score.ToString("#,##0");

        switch (evt)
        {
            case eScoreEvent.gameWin:
                SCORE_THIS_ROUND = score - SCORE_FROM_PREV_ROUND;
                Log($"You won this round! Round score: {SCORE_THIS_ROUND}");
                SCORE_FROM_PREV_ROUND = score;

                if (HIGH_SCORE <= score)
                {
                    Log($"Game Win. Your new high score was: {scoreStr}");
                    HIGH_SCORE = score;
                    PlayerPrefs.SetInt(KEY_HIGH_SCORE, score);
                }
                break;

            case eScoreEvent.gameLoss:
                if (HIGH_SCORE <= score)
                {
                    Log($"Game Over. Your new high score was: {scoreStr}");
                    HIGH_SCORE = score;
                    PlayerPrefs.SetInt(KEY_HIGH_SCORE, score);
                }
                else
                {
                    Log($"Game Over. Your final score was: {scoreStr}");
                }
                break;

            default:
                Log($"score:{scoreStr}  scoreRun:{scoreRun}  chain:{chain}");
                break;
        }

        FloatingScoreHandler(evt);

        if(evt == eScoreEvent.gameWin || evt == eScoreEvent.gameLoss)
        {
            FloatingScore.REROUTE_TO_SCOREBOARD();
        }
    }

    void FloatingScoreHandler(eScoreEvent evt)
    {
        List<Vector2> fsPts;

        switch (evt)
        {
            case eScoreEvent.mine:
                GameObject go = Instantiate(floatingScorePrefab, canvasTrans);
                FloatingScore fs = go.GetComponent<FloatingScore>();

                fs.score = chain;

                Vector2 mousePos = Input.mousePosition;
                mousePos.x /= Screen.width;
                mousePos.y /= Screen.height;

                fsPts = new List<Vector2>()
                {
                    mousePos,
                    fsPosMid,
                    fsPosRun
                };

                fs.fontSizes = new float[]{ 10, 56, 10 };

                if (fsFirstInRun == null)
                {
                    fsFirstInRun = fs;
                    fs.fontSizes[2] = 48;
                }
                else
                {
                    fs.FSCallbackEvent += fsFirstInRun.FSCallback;
                }

                fs.Init(fsPts, floatDuration);
                break;

            case eScoreEvent.draw:      // ???
            case eScoreEvent.gameWin:
            case eScoreEvent.gameLoss:
                if (fsFirstInRun != null)
                {
                    fsPts = new List<Vector2>()
                    {
                        fsPosRun, fsPosMid2, fsPosEnd
                    };
                    fsFirstInRun.fontSizes = new float[] { 48, 56, 10 };
                    fsFirstInRun.FSCallbackEvent += ScoreBoard.FS_CALLBACK;
                    fsFirstInRun.Init(fsPts, floatDuration, 0);
                    fsFirstInRun = null;
                }
                break;
        }
    }

    void Log(string str)
    {
        if (logScoreEvents) Debug.Log(str);
    }

    private void OnDrawGizmos()
    {
        if (checkToResetHighScore)
        {
            checkToResetHighScore = false;
            PlayerPrefs.SetInt(KEY_HIGH_SCORE, 100);
            Debug.LogWarning("PlayerPrefs.ProspectorHighScore reset to 100!");
        }
    }
}
