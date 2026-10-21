using System.Collections.Generic;
using UnityEngine;

public class MeadowManager : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public float chunkSize = 2.56f;
    public int rangeX = 10;
    public int rangeY = 8;
    public Sprite lightPatch;
    public Sprite darkPatch;
    public Sprite[] propSprites;
    public float[] propScales;

    private readonly HashSet<Vector2Int> generatedChunks = new HashSet<Vector2Int>();

    private void Start()
    {
        MeadowPlaceholderSprites.FillMissing(this);
        playerMovement.OnTileChange += EnsureChunks;
        EnsureChunks(0, 0);
    }

    private void OnDestroy()
    {
        if (playerMovement != null)
            playerMovement.OnTileChange -= EnsureChunks;
    }

    public void EnsureChunks(int centerX, int centerY)
    {
        for (int x = centerX - rangeX; x <= centerX + rangeX; x++)
        {
            for (int y = centerY - rangeY; y <= centerY + rangeY; y++)
                GenerateIfNeeded(x, y);
        }
    }

    public void GenerateIfNeeded(int chunkX, int chunkY)
    {
        var coordinates = new Vector2Int(chunkX, chunkY);
        if (!generatedChunks.Add(coordinates))
            return;

        var chunk = new GameObject($"Meadow {chunkX}, {chunkY}");
        chunk.transform.SetParent(transform, false);
        chunk.transform.localPosition = new Vector3(
            (chunkX + 0.5f) * chunkSize,
            (chunkY + 0.5f) * chunkSize,
            0f);

        IReadOnlyList<MeadowPlacement> placements = MeadowPlacementGenerator.Generate(chunkX, chunkY, chunkSize);
        for (int i = 0; i < placements.Count; i++)
            CreateDecoration(chunk.transform, placements[i], i);
    }

    private void CreateDecoration(Transform parent, MeadowPlacement placement, int index)
    {
        Sprite sprite = GetSprite(placement.decoration);
        if (sprite == null)
            return;

        var decoration = new GameObject($"{placement.decoration} {index}");
        decoration.transform.SetParent(parent, false);
        decoration.transform.localPosition = placement.localPosition;
        decoration.transform.localRotation = Quaternion.Euler(0f, 0f, placement.rotation);
        decoration.transform.localScale = Vector3.one * placement.scale * GetPropScale(placement.decoration);

        SpriteRenderer renderer = decoration.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.flipX = placement.flipX;
        renderer.sortingLayerName = "Background";
        renderer.sortingOrder = placement.decoration < MeadowDecoration.CraterA ? -11 : -10;
    }

    private Sprite GetSprite(MeadowDecoration decoration)
    {
        if (decoration == MeadowDecoration.LightPatch)
            return lightPatch;
        if (decoration == MeadowDecoration.DarkPatch)
            return darkPatch;

        int index = (int)decoration - (int)MeadowDecoration.CraterA;
        return propSprites != null && index >= 0 && index < propSprites.Length
            ? propSprites[index]
            : null;
    }

    private float GetPropScale(MeadowDecoration decoration)
    {
        int index = (int)decoration - (int)MeadowDecoration.CraterA;
        return propScales != null && index >= 0 && index < propScales.Length
            ? propScales[index]
            : 1f;
    }
}
