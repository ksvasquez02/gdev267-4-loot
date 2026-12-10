using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BezierMover : MonoBehaviour
{
    public enum eState { idle, pre, active, post }
    public enum ePosMode { world, local, ugui }

    [Header("Inscribed")]
    [Tooltip("world sets transform.position, " +
        "local sets transform.localPosition, " +
        "ugui sets anchorMin and anchorMax of RectTransform.")]
    public ePosMode posMode = ePosMode.ugui;

    [Header("Dynamic")]
    public eState state = eState.idle;
    public float timeStart = -1f;
    public float timeDuration = 1f;
    public string easingCurve = Easing.InOut;
    public List<Vector3> bezierPts;

    public UnityEvent completionEvent;

    private RectTransform rectTrans;

    public float U { get; private set; }
    public float UCurved {  get; private set; }

    public Vector3 Pos
    {
        get
        {
            switch (posMode)
            {
                case ePosMode.ugui:
                    return rectTrans.anchorMin;
                case ePosMode.local:
                    return transform.localPosition;
                default:
                    return rectTrans.position;
            }
        }
        set
        {
            switch (posMode)
            {
                case ePosMode.ugui:
                    rectTrans.anchorMin = rectTrans.anchorMax = value;
                    break;
                case ePosMode.local:
                    transform.localPosition = value;
                    break;
                default:
                    transform.position = value;
                    break;
            }
        }
    }


    public void Init(List<Vector3> pts, float tDur = 1, float tStart = 0)
    {
        if (pts == null || pts.Count == 0)
        {
            Debug.LogError("You must pass at least one point into Init()!");
            return;
        }

        rectTrans = GetComponent<RectTransform>();

        Pos = pts[0];
        if (pts.Count == 1)
        {
            completionEvent.Invoke();
            return;
        }

        bezierPts = new List<Vector3>(pts);
        if (tStart == 0) tStart = Time.time;
        timeStart = tStart;
        timeDuration = tDur;

        state = eState.pre;
    }

    public void Init(List<Vector2> ptsV2, float tDur = 1, float tStart = 0)
    {
        List<Vector3> ptsV3 = new();
        foreach (Vector2 v2 in ptsV2)
        {
            ptsV3.Add((Vector3)v2);
        }
        Init(ptsV3, tDur, tStart);
    }

    private void Update()
    {
        if (state == eState.idle || state == eState.post) return;

        U = (Time.time - timeStart) / timeDuration;
        UCurved = Easing.Ease(U, easingCurve);
        if (U < 0)
        {
            state = eState.pre;
        }
        else if (U < 1)
        {
            state = eState.active;
        }
        else
        {
            UCurved = 1;
            state = eState.post;
            completionEvent.Invoke();
        }

        Pos = Utils.Bezier(UCurved, bezierPts);
    }
}
