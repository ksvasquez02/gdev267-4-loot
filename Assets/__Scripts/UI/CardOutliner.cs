using UnityEngine;
using UnityEngine.UI;

public class CardOutliner : MonoBehaviour
{
    [SerializeField]
    private GameObject outline;
    [SerializeField]
    private GameObject overlay;

    private SpriteRenderer outlineSr;

    private bool isOutline = false;
    private bool isOverlay = false;

    private int outlineCount = 0;

    public bool IsOutline { get { return isOutline; } }
    public bool IsOverlay { get { return isOverlay; } }

    private void Awake()
    {
        outlineSr = outline.GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (!isOutline) outline.SetActive(false);
        if (!isOverlay) overlay.SetActive(false);
    }

    public void DisplayOutline(bool toggle = true)
    {
        if (!toggle) outlineCount = 0;

        isOutline = toggle;
        outline.SetActive(toggle);
    }

    public void DisplayOutline(int priority, bool toggle = true)
    {
        if (priority >= outlineCount)
        {
            outlineCount = 0;
            if (toggle) outlineCount = priority;

            isOutline = toggle;
            outline.SetActive(toggle);
        }
    }

    public void SetOutlineColor(Color color)
    {
        outlineSr.color = color;
    }

    public void DisplayOverlay(bool toggle = true)
    {
        isOverlay = toggle;
        overlay.SetActive(toggle);

        //Vector3 pos = gameObject.transform.localPosition;
        //pos.z = toggle ? 1 : 0;
        //gameObject.transform.localPosition = pos;
    }
}
