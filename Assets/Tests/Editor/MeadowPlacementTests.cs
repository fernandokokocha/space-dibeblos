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
}
