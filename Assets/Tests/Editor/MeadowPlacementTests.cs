using System.Collections.Generic;
using NUnit.Framework;

public class MeadowPlacementTests
{
    [Test]
    public void Generate_SameChunkAlwaysProducesSameMeadowMark()
    {
        IReadOnlyList<MeadowPlacement> first = null;
        int markedChunk = 0;
        for (int x = -10; x <= 10; x++)
        {
            IReadOnlyList<MeadowPlacement> candidate = MeadowPlacementGenerator.Generate(x, 42, 2.56f);
            if (candidate.Count == 0)
                continue;

            first = candidate;
            markedChunk = x;
            break;
        }

        Assert.That(first, Is.Not.Null, "Expected at least one marked chunk in the sample range.");
        IReadOnlyList<MeadowPlacement> second = MeadowPlacementGenerator.Generate(markedChunk, 42, 2.56f);

        Assert.That(second.Count, Is.EqualTo(first.Count));
        for (int i = 0; i < first.Count; i++)
        {
            Assert.That(second[i].decoration, Is.EqualTo(first[i].decoration));
            Assert.That(second[i].localPosition, Is.EqualTo(first[i].localPosition));
            Assert.That(second[i].rotation, Is.EqualTo(first[i].rotation));
            Assert.That(second[i].scale, Is.EqualTo(first[i].scale));
            Assert.That(second[i].flipX, Is.EqualTo(first[i].flipX));
        }
    }

    [Test]
    public void Generate_UsesAllAuthoredPropsWithoutRotatingTheirPaintedLight()
    {
        var seen = new HashSet<MeadowDecoration>();

        for (int x = -30; x <= 30; x++)
        {
            for (int y = -30; y <= 30; y++)
            {
                IReadOnlyList<MeadowPlacement> placements = MeadowPlacementGenerator.Generate(x, y, 2.56f);
                foreach (MeadowPlacement placement in placements)
                {
                    if (placement.decoration < MeadowDecoration.CraterA)
                        continue;

                    seen.Add(placement.decoration);
                    Assert.That(placement.rotation, Is.Zero);
                    Assert.That(placement.flipX, Is.False);
                }
            }
        }

        Assert.That(seen, Is.EquivalentTo(new[]
        {
            MeadowDecoration.CraterA,
            MeadowDecoration.CraterB,
            MeadowDecoration.CraterC,
            MeadowDecoration.RockA,
            MeadowDecoration.RockB,
            MeadowDecoration.RockC,
            MeadowDecoration.MushroomsA,
            MeadowDecoration.MushroomsB,
            MeadowDecoration.GrassA,
            MeadowDecoration.GrassB
        }));
    }

    [Test]
    public void Generate_KeepsBackgroundPatchesAlongsideAuthoredProps()
    {
        bool foundPatch = false;
        bool foundProp = false;

        for (int x = -20; x <= 20; x++)
        {
            for (int y = -20; y <= 20; y++)
            {
                foreach (MeadowPlacement placement in MeadowPlacementGenerator.Generate(x, y, 2.56f))
                {
                    foundPatch |= placement.decoration == MeadowDecoration.LightPatch
                        || placement.decoration == MeadowDecoration.DarkPatch;
                    foundProp |= placement.decoration >= MeadowDecoration.CraterA;
                }
            }
        }

        Assert.That(foundPatch, Is.True);
        Assert.That(foundProp, Is.True);
    }
}
