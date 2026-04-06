using UnityEngine;

public class GridRenderer : MonoBehaviour
{
    [SerializeField] private Sprite pathSprite;
    [SerializeField] private Sprite placeableSprite;
    [SerializeField] private Sprite backgroundSprite;

    private void Start()
    {
        var gm = GridManager.Instance;
        if (gm == null) return;

        for (int x = 0; x < gm.Width; x++)
        {
            for (int y = 0; y < gm.Height; y++)
            {
                var tileType = gm.GetTileType(x, y);
                Sprite sprite = tileType == TileType.Path ? pathSprite
                              : tileType == TileType.Placeable ? placeableSprite
                              : backgroundSprite;

                var go = new GameObject($"Tile_{x}_{y}");
                go.transform.SetParent(transform);
                go.transform.position = new Vector3(x, y, 0.1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = -10;
            }
        }
    }
}
