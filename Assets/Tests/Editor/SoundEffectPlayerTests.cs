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

    static readonly System.Collections.Generic.Dictionary<SoundEffect, string[]> ApprovedClips = new()
    {
        [SoundEffect.XpPickup] = new[] { "casual_gem" },
        [SoundEffect.UpgradePickup] = new[] { "power_up" },
        [SoundEffect.PlayerHurt] = new[] { "laser_smack" },
        [SoundEffect.Dodge] = new[] { "nope" },
        [SoundEffect.LevelUp] = new[] { "barcelona_crunch", "barcelona_sparkle", "barcelona_square", "barcelona_triangle" },
        [SoundEffect.MenuClick] = new[] { "click" },
        [SoundEffect.NormalAttack] = new[] { "shoot" },
        [SoundEffect.DibeblosAttack] = new[] { "blue_comet" },
        [SoundEffect.DruidAttack] = new[] { "dog_bark" },
        [SoundEffect.PlasmaGrenadeBlast] = new[] { "plasma_blast" },
        [SoundEffect.Dash] = new[] { "jump" },
        [SoundEffect.ShieldBreak] = new[] { "shield_pop" },
        [SoundEffect.Shockwave] = new[] { "shockwave" },
        [SoundEffect.SheepBaa] = new[] { "space_baa" },
        [SoundEffect.BossAttack] = new[] { "doom_ring_a", "doom_ring_b", "doom_ring_c" },
        [SoundEffect.BossBigOne] = new[] { "big_one" },
        [SoundEffect.BossTantrum] = new[] { "tantrum" },
        [SoundEffect.BossTantrumLoop] = new[] { "tantrum_loop" },
        [SoundEffect.BossRush] = new[] { "rush" },
        [SoundEffect.BossLastGasp] = new[] { "last_gasp" },
        [SoundEffect.BossSlamImpact] = new[] { "slam_impact" },
        [SoundEffect.Hiccup] = new[] { "hic_a", "hic_b" },
        [SoundEffect.PetRockBonk] = new[] { "pet_rock_bonk" },
        [SoundEffect.ShrineLevelUp] = new[] { "shrine_level_up" },
        [SoundEffect.ShrineAppears] = new[] { "shrine_appears" },
        [SoundEffect.ChestPickup] = new[] { "chest_pickup" },
        [SoundEffect.HeroUnlock] = new[] { "hero_unlock" },
        [SoundEffect.PlayerDeath] = new[] { "player_death" },
        [SoundEffect.BazookaShot] = new[] { "bazooka_shot" },
        [SoundEffect.ShrineBomb] = new[] { "shrine_bomb" },
        [SoundEffect.BlobDeath] = new[] { "jelly_bloop_a", "jelly_bloop_b", "jelly_bloop_c" },
        [SoundEffect.RogueDeath] = new[] { "spaceman_ugh_a", "spaceman_ugh_b", "spaceman_ugh_c" },
        [SoundEffect.SwarmerDeath] = new[] { "bug_scatter_a", "bug_scatter_b", "bug_scatter_c" },
        [SoundEffect.LeakwalkerDeath] = new[] { "gurgle_pop_a", "gurgle_pop_b", "gurgle_pop_c" },
        [SoundEffect.BruteDeath] = new[] { "heavy_thud_a", "heavy_thud_b", "heavy_thud_c" },
        [SoundEffect.ChargerDeath] = new[] { "meteor_crack_a", "meteor_crack_b", "meteor_crack_c" },
    };

    [Test]
    public void EverySoundEffectShufflesExactlyItsApprovedClipsFromItsOwnFolder()
    {
        foreach (SoundEffect effect in System.Enum.GetValues(typeof(SoundEffect)))
        {
            string[] clips = System.Array.ConvertAll(Resources.LoadAll<AudioClip>("Sounds/Approved/" + effect), clip => clip.name);
            System.Array.Sort(clips);
            string[] expected = (string[])ApprovedClips[effect].Clone();
            System.Array.Sort(expected);

            CollectionAssert.AreEqual(expected, clips, effect.ToString());
        }
    }

    [Test]
    public void ApprovedSoundsHaveOneFolderPerSoundEffectAndNothingElse()
    {
        string root = "Assets/Project/Resources/Sounds/Approved";
        string[] folders = System.Array.ConvertAll(System.IO.Directory.GetDirectories(root), System.IO.Path.GetFileName);
        string[] subfolders = System.IO.Directory.GetDirectories(root, "*", System.IO.SearchOption.AllDirectories);

        CollectionAssert.AreEquivalent(System.Enum.GetNames(typeof(SoundEffect)), folders);
        Assert.AreEqual(folders.Length, subfolders.Length, "no nested folders");
    }

    [Test]
    public void SheepBaa_IsAShortLambMeh()
    {
        AudioClip clip = Resources.Load<AudioClip>("Sounds/Approved/SheepBaa/space_baa");

        Assert.That(clip, Is.Not.Null);
        Assert.That(clip.length, Is.EqualTo(.45f).Within(.02f));
    }
}
