using UnityEngine;
using UnityEngine.Tilemaps;




//!!! THIS CODE WAS MADE WITH AI TO MAKE THE SCENE SETUP QUICKER. NOT MY CODE!!!




// Dual-grid tilemap for a 16-tile corner tileset (grass / dirt).
// Paint on the Logic tilemap; this script fills the Display tilemap automatically.
[ExecuteAlways]
public class DualGridTilemap : MonoBehaviour
{
    [Tooltip("Tilemap you paint on. Use the dirt tile for dirt, any other tile for grass.")]
    public Tilemap logicMap;

    [Tooltip("Tilemap that shows the final art. Its position must be offset by (0.5, 0.5).")]
    public Tilemap displayMap;

    [Tooltip("The tile you paint dirt with on the Logic tilemap.")]
    public TileBase dirtTile;

    [Tooltip("The 16 sliced sprites in sheet order: left to right, top to bottom (_0 to _15).")]
    public Sprite[] sheetSprites = new Sprite[16];

    // Corner index (TL=8, TR=4, BL=2, BR=1) -> position in the sheet.
    static readonly int[] SheetIndexForCorners =
        { 12, 13, 0, 3, 8, 1, 14, 5, 15, 4, 11, 2, 9, 10, 7, 6 };

    Tile[] tiles;

    void OnEnable()
    {
        Tilemap.tilemapTileChanged += OnTilemapChanged;
        Refresh();
    }

    void OnDisable()
    {
        Tilemap.tilemapTileChanged -= OnTilemapChanged;
    }

    void OnValidate()
    {
        tiles = null;
    }

    void OnTilemapChanged(Tilemap map, Tilemap.SyncTile[] changes)
    {
        if (map == logicMap) Refresh();
    }

    void BuildTiles()
    {
        tiles = new Tile[16];
        for (int i = 0; i < 16; i++)
        {
            var tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sheetSprites[SheetIndexForCorners[i]];
            tile.hideFlags = HideFlags.DontSave;
            tiles[i] = tile;
        }
    }

    [ContextMenu("Refresh")]
    public void Refresh()
    {
        if (logicMap == null || displayMap == null || sheetSprites.Length < 16) return;
        if (tiles == null) BuildTiles();

        displayMap.ClearAllTiles();
        logicMap.CompressBounds();
        BoundsInt b = logicMap.cellBounds;

        for (int x = b.xMin - 1; x < b.xMax; x++)
            for (int y = b.yMin - 1; y < b.yMax; y++)
            {
                int index = (IsDirt(x, y + 1) ? 8 : 0)   // top-left
                          | (IsDirt(x + 1, y + 1) ? 4 : 0) // top-right
                          | (IsDirt(x, y) ? 2 : 0)       // bottom-left
                          | (IsDirt(x + 1, y) ? 1 : 0);  // bottom-right
                displayMap.SetTile(new Vector3Int(x, y, 0), tiles[index]);
            }
    }

    bool IsDirt(int x, int y)
    {
        return logicMap.GetTile(new Vector3Int(x, y, 0)) == dirtTile;
    }
}