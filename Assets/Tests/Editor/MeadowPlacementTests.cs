using System.Collections.Generic;
using NUnit.Framework;

public class MeadowPlacementTests
{
    [Test]
    public void Generate_SameChunkAlwaysProducesSameDecorations()
    {
        IReadOnlyList<MeadowPlacement> first = MeadowPlacementGenerator.Generate(-17, 42, 2.56f);
        IReadOnlyList<MeadowPlacement> second = MeadowPlacementGenerator.Generate(-17, 42, 2.56f);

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
    public void Generate_NeighbouringChunksDoNotRepeatTheSameLayout()
    {
        IReadOnlyList<MeadowPlacement> first = MeadowPlacementGenerator.Generate(8, -3, 2.56f);
        IReadOnlyList<MeadowPlacement> neighbour = MeadowPlacementGenerator.Generate(9, -3, 2.56f);

        Assert.That(neighbour[0].localPosition, Is.Not.EqualTo(first[0].localPosition));
    }
}
