using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilesManager : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public Tilemap tilemap;
    public Tile[] tiles;
    public int rangeX;
    public int rangeY;

    void Start()
    {
        playerMovement.OnTileChange += EnsureTiles;
        EnsureTiles(0, 0);
    }

    public void EnsureTiles(int x, int y)
    {
        for (int i = x - rangeX; i < x + rangeX; i++)
        {
            for (int j = y - rangeY; j < y + rangeY; j++)
            {
                GenerateIfNotExists(i, j);
            }
        }
    }
    public void GenerateIfNotExists(int x, int y)
    {
        Vector3Int coords = new Vector3Int(x, y, 0);

        TileBase tile = tilemap.GetTile(coords);
        if (tile)
            return;

        tilemap.SetTile(coords, tiles[Random.Range(0, tiles.Length - 1)]);
    }
}
