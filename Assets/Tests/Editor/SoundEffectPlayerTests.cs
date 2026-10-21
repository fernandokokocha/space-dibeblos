using NUnit.Framework;
using UnityEngine;

public class SoundEffectPlayerTests
{
    [Test]
    public void ChooseIndex_DoesNotImmediatelyRepeatWhenSeveralClipsExist()
    {
        for (int lastIndex = 0; lastIndex < 4; lastIndex++)
        {
            for (int randomIndex = 0; randomIndex < 3; randomIndex++)
            {
                Assert.AreNotEqual(lastIndex, SoundEffectPlayer.ChooseIndex(4, lastIndex, randomIndex));
            }
        }
    }

    [Test]
    public void ChooseIndex_MapsEveryNonRepeatingOptionExactlyOnce()
    {
        CollectionAssert.AreEquivalent(
            new[] { 0, 2, 3 },
            new[]
            {
                SoundEffectPlayer.ChooseIndex(4, 1, 0),
                SoundEffectPlayer.ChooseIndex(4, 1, 1),
                SoundEffectPlayer.ChooseIndex(4, 1, 2)
            });
    }

    [TestCase(1, -1, 0, 0)]
    [TestCase(3, -1, 2, 2)]
    public void ChooseIndex_HandlesFirstAndSingleClipSelections(int count, int lastIndex, int randomIndex, int expected)
    {
        Assert.AreEqual(expected, SoundEffectPlayer.ChooseIndex(count, lastIndex, randomIndex));
    }

    [TestCase(0, 0.5f)]
    [TestCase(1, 0.25f)]
    [TestCase(3, 0.125f)]
    [TestCase(-1, 0.5f)]
    public void CalculateVoiceVolume_LeavesHeadroomAsSoundsOverlap(int activeVoiceCount, float expected)
    {
        Assert.AreEqual(expected, SoundEffectPlayer.CalculateVoiceVolume(activeVoiceCount), 0.0001f);
    }

    [TestCase(SoundEffect.XpPickup, 4)]
    [TestCase(SoundEffect.UpgradePickup, 1)]
    [TestCase(SoundEffect.EnemyDeath, 4)]
    [TestCase(SoundEffect.PlayerHurt, 4)]
    [TestCase(SoundEffect.Dodge, 1)]
    [TestCase(SoundEffect.LevelUp, 4)]
    [TestCase(SoundEffect.MenuClick, 1)]
    [TestCase(SoundEffect.NormalAttack, 1)]
    [TestCase(SoundEffect.DibeblosAttack, 1)]
    [TestCase(SoundEffect.DruidAttack, 1)]
    [TestCase(SoundEffect.BossAttack, 1)]
    public void ApprovedResourceFoldersContainOnlyTheChosenClips(SoundEffect effect, int expectedCount)
    {
        AudioClip[] clips = Resources.LoadAll<AudioClip>("Sounds/Approved/" + effect);

        Assert.AreEqual(expectedCount, clips.Length, effect.ToString());
    }
}
