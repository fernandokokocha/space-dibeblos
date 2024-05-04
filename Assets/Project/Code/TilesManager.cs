using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilesManager : MonoBehaviour
{
    [SerializeField]
    Tilemap tilemap;

    [SerializeField]
    Tile[] tiles;

    [SerializeField]
    int rangeX;

    [SerializeField]
    int rangeY;

    void Start()
    {
        EnsureTiles(new Vector3Int(0, 0, 0));
    }

    public void GenerateIfNotExists(int x, int y)
    {
        Vector3Int coords = new Vector3Int(x, y, 0);

        TileBase tile = tilemap.GetTile(coords);
        if (tile)
            return;

        tilemap.SetTile(coords, tiles[Random.Range(0, tiles.Length - 1)]);
    }

    public void EnsureTiles(Vector3Int cell)
    {
        for (int i = cell.x - rangeX; i < cell.x + rangeX; i++)
        {
            for (int j = cell.y - rangeY; j < cell.y + rangeY; j++)
            {
                GenerateIfNotExists(i, j);
            }
        }
    }

    // public void GenerateIfNotExistsFromLocal(Vector3 pos)
    // {
    //     Vector3Int cell = grid.LocalToCell(pos);
    //     GenerateIfNotExists(cell.x, cell.y);
    // }
}
