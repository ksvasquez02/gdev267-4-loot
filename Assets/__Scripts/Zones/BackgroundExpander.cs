using UnityEngine;

public class BackgroundExpander : MonoBehaviour
{
    [SerializeField]
    private GameObject prefabBgTile;
    [SerializeField]
    private int tiles;

    public float TileSize { get { return prefabBgTile.transform.localScale.x; }  }

    public void ExpandToSize(float minSize)
    {
        Debug.Log($"Expanding BG: {TileSize * tiles} => {minSize}");

        while (TileSize * tiles < minSize)
        {
            Expand();
        }
    }

    private void Expand()
    {
        int prev = tiles;
        int size = tiles + 1;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (x < prev && y < prev) continue;
                float offX = x * TileSize;
                float offY = -y * TileSize;
                CreateTile(offX, offY);
            }
        }

        tiles++;
    }

    private void CreateTile(float x, float y)
    {
        GameObject bg = Instantiate(prefabBgTile, transform);
        bg.transform.localPosition = new Vector3(x, y, 0);
    }
}
