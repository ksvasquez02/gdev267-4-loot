using UnityEngine;

public class Arrower : MonoBehaviour
{
    public GameObject highlight;

    private void Start()
    {
        //highlight.SetActive(false);
    }

    public void Display(bool toggle)
    {
        if (highlight == null) return;
        highlight.SetActive(toggle);
    }
}
