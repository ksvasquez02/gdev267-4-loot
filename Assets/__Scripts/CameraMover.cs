using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.SceneView;

public class CameraMover : MonoBehaviour
{
    [Header("Inscribed")]
    public Camera _cam;
    public float speedMulti;

    [Header("Dynamic")]
    public Vector2 targetPos;
    public float targetSize;

    private bool isActive = false;
    private float _t = 0;
    private Vector2 _startPos;
    private float _startSize;

    private Vector2 basePos;
    private float baseSize;

    public float WidthRatio { get { return (float)Screen.width / Screen.height; } }

    private void Start()
    {
        if (_cam == null) _cam = Camera.main;
        basePos = _cam.transform.position;
        baseSize = _cam.orthographicSize;
    }

    private void LateUpdate()
    {
        if (!isActive) return;

        if (_t >= 1)
        {
            _startPos = targetPos;
            _startSize = targetSize;
            isActive = false;
        }

        _t += Time.deltaTime * speedMulti;
        _t = Mathf.Clamp01(_t);

        Vector3 camPos = _cam.transform.position;
        Vector2 newPos = Vector2.Lerp(_startPos, targetPos, _t);
        _cam.transform.position = new Vector3(newPos.x, newPos.y, camPos.z);

        float newSize = Mathf.Lerp(_startSize, targetSize, _t);
        _cam.orthographicSize = newSize;
    }

    public void StartMove(Vector2 targetPos, float targetSize = -1)
    {
        if (targetSize < 0) targetSize = _cam.orthographicSize;
        this.targetPos = targetPos;
        this.targetSize = targetSize;
        _startPos = _cam.transform.position;
        _startSize = _cam.orthographicSize;
        _t = 0;
        isActive = true;
    }

    public float GetSizeToExpandMove(Vector2 expandedPos)
    {
        // Expand camera size
        float baseCamWidth = baseSize * WidthRatio;

        float expandMultiX = 1 + Mathf.Abs(expandedPos.x) / baseCamWidth;
        float expandMultiY = 1 + Mathf.Abs(expandedPos.y) / baseSize;

        float expandedSize = baseSize * Mathf.Max(expandMultiX, expandMultiY);
        return expandedSize;
    }

    public void ExpandMoveTo(Vector2 expandedPos)
    {
        float expandedSize = GetSizeToExpandMove(expandedPos);
        StartMove(expandedPos, expandedSize);
    }
}
