using System;
using System.Collections.Generic;
using UnityEngine;

public enum MeadowDecoration
{
    LightPatch,
    DarkPatch
}

public readonly struct MeadowPlacement
{
    public readonly MeadowDecoration decoration;
    public readonly Vector2 localPosition;
    public readonly float rotation;
    public readonly float scale;
    public readonly bool flipX;

    public MeadowPlacement(MeadowDecoration decoration, Vector2 localPosition, float rotation, float scale, bool flipX)
    {
        this.decoration = decoration;
        this.localPosition = localPosition;
        this.rotation = rotation;
        this.scale = scale;
        this.flipX = flipX;
    }
}

public static class MeadowPlacementGenerator
{
    private const int WorldSeed = 0x2b5d1e;

    public static IReadOnlyList<MeadowPlacement> Generate(int chunkX, int chunkY, float chunkSize)
    {
        var random = new System.Random(SeedFor(chunkX, chunkY));
        var placements = new List<MeadowPlacement>();

        // Most chunks are intentionally empty. Occasional broad, translucent marks
        // make movement readable without turning the ground into a prop field.
        if (random.NextDouble() > 0.32)
            return placements;

        MeadowDecoration patch = random.NextDouble() < 0.52
            ? MeadowDecoration.LightPatch
            : MeadowDecoration.DarkPatch;
        placements.Add(new MeadowPlacement(
            patch,
            RandomPosition(random, chunkSize, 0.72f),
            NextFloat(random, 0f, 360f),
            NextFloat(random, 1.05f, 1.55f),
            random.Next(2) == 0));

        return placements;
    }

    private static int SeedFor(int x, int y)
    {
        unchecked
        {
            uint hash = (uint)WorldSeed;
            hash ^= (uint)x * 0x9e3779b9u;
            hash = (hash << 13) | (hash >> 19);
            hash ^= (uint)y * 0x85ebca6bu;
            hash ^= hash >> 16;
            hash *= 0x7feb352du;
            hash ^= hash >> 15;
            return (int)hash;
        }
    }

    private static Vector2 RandomPosition(System.Random random, float chunkSize, float spread)
    {
        float halfSpread = chunkSize * spread * 0.5f;
        return new Vector2(
            NextFloat(random, -halfSpread, halfSpread),
            NextFloat(random, -halfSpread, halfSpread));
    }

    private static float NextFloat(System.Random random, float min, float max)
    {
        return min + (float)random.NextDouble() * (max - min);
    }
}
