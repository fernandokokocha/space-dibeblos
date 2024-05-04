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
    Grid grid;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = -3; i < 3; i++)
        {
            for (int j = -3; j < 3; j++)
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

    public void GenerateIfNotExistsFromLocal(Vector3 pos)
    {
        Vector3Int cell = grid.LocalToCell(pos);
        GenerateIfNotExists(cell.x, cell.y);
    }
}
