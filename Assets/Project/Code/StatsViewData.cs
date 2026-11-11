using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class StatsViewRow
{
    public string Label { get; }
    public string Value { get; }
    public string Detail { get; }
    public bool ShowsAreaIcon { get; }
    public IReadOnlyList<string> StatsFields { get; }

    public StatsViewRow(string label, string value, bool showsAreaIcon = false,
        params string[] statsFields)
    {
        Label = label;
        Value = value;
        ShowsAreaIcon = showsAreaIcon;
        StatsFields = statsFields ?? new string[0];
    }

    public StatsViewRow(string label, string value, string detail, bool showsAreaIcon)
        : this(label, value, showsAreaIcon) => Detail = detail;
}

public sealed class StatsViewSection
{
    public string Heading { get; }
    public List<StatsViewRow> Rows { get; } = new List<StatsViewRow>();

    public StatsViewSection(string heading) => Heading = heading;

    public StatsViewSection Add(string label, string value, bool showsAreaIcon = false,
        params string[] statsFields)
    {
        Rows.Add(new StatsViewRow(label, value, showsAreaIcon, statsFields));
        return this;
    }

    public StatsViewSection AddUpgrade(string label, int level, string nextDescription,
        bool showsAreaIcon)
    {
        string levelText = "Level " + level.ToString(CultureInfo.InvariantCulture);
        string prefix = levelText + ": ";
        string effect = nextDescription.StartsWith(prefix)
            ? nextDescription.Substring(prefix.Length)
            : nextDescription;
        Rows.Add(new StatsViewRow(label, levelText, effect, showsAreaIcon));
        return this;
    }
}

public sealed class StatsViewData
{
    public List<StatsViewSection> Sections { get; } = new List<StatsViewSection>();

    public IEnumerable<string> Lines()
    {
        foreach (StatsViewSection section in Sections)
        {
            yield return "[" + section.Heading + "]";
            foreach (StatsViewRow row in section.Rows)
                yield return row.Label + "|" + row.Value +
                    (row.Detail == null ? string.Empty : "|" + row.Detail);
        }
    }

    public static StatsViewData ForRun(Stats stats, int level, Health health, GameSetup setup,
        IEnumerable<PerkSchool> schools = null) =>
        Build(stats, level, health ? health.maxHP : stats.baseHP, setup, schools);

    private static StatsViewData Build(Stats stats, int level, float maxHp, GameSetup setup,
        IEnumerable<PerkSchool> schools)
    {
        var result = new StatsViewData();
        string hero = string.IsNullOrWhiteSpace(stats.klass) ? setup.klass : stats.klass;
        string weapon = setup.weapon;
        int heroLevel = setup.LevelOf(HeroLevels.Kind, hero);
        int weaponLevel = setup.LevelOf(WeaponLevels.Kind, weapon);
        float hitbox = string.IsNullOrWhiteSpace(hero) ? 1f : Calibration.Current.Hero(hero).hitboxScale;
        float weaponDamage = stats.damage * WeaponLevels.DamageMultiplier(weapon, weaponLevel);
        float weaponCrit = WeaponLevels.CritChance(weapon, weaponLevel, stats.critChance);

        StatsViewSection runNow = new StatsViewSection("Run now")
            .Add("Level", level.ToString(CultureInfo.InvariantCulture));
        if (schools != null)
        {
            string schoolNames = string.Join(", ", schools.Distinct().Select(value => value.ToString()));
            if (!string.IsNullOrEmpty(schoolNames)) runNow.Add("Schools", schoolNames);
        }
        result.Sections.Add(runNow);

        StatsViewSection upgrades = new StatsViewSection("Upgrades");
        if (!string.IsNullOrWhiteSpace(hero))
            upgrades.AddUpgrade("Hero · " + hero, heroLevel,
                HeroLevels.NextDescription(hero, heroLevel), AreaScaling.UsesHero(hero));
        if (!string.IsNullOrWhiteSpace(weapon))
            upgrades.AddUpgrade("Weapon · " + weapon, weaponLevel,
                WeaponLevels.NextDescription(weapon, weaponLevel), AreaScaling.UsesLoadout(weapon));
        string[] equipped = { setup.passiveItem, setup.passiveItemSlot3 };
        foreach (string item in equipped.Where(value => !string.IsNullOrWhiteSpace(value)).Distinct())
        {
            int itemLevel = setup.LevelOf(ItemLevels.Kind, item);
            upgrades.AddUpgrade("Item · " + item, itemLevel,
                ItemLevels.NextDescription(item, itemLevel), AreaScaling.UsesLoadout(item));
        }
        result.Sections.Add(upgrades);

        result.Sections.Add(new StatsViewSection("Survival")
            .Add("Hit points", Number(maxHp), false, nameof(Stats.baseHP))
            .Add("Move speed", Number(stats.movementSpeed), false, nameof(Stats.movementSpeed))
            .Add("HP regen", Number(stats.hpRegenPerMinute) + " / min", false,
                nameof(Stats.hpRegenPerMinute))
            .Add("Armor", stats.armor.ToString(CultureInfo.InvariantCulture) +
                " (" + Mathf.RoundToInt(stats.damageReduction * 100f) + "% less)", false,
                nameof(Stats.armor), nameof(Stats.damageReduction))
            .Add("Dodge", Percent(stats.dodge), false, nameof(Stats.dodge))
            .Add("Hitbox", Percent(hitbox)));

        result.Sections.Add(new StatsViewSection("Attack")
            .Add("Damage", Number(weaponDamage), false, nameof(Stats.damage))
            .Add("Attack speed", Number(stats.attackSpeed) + " / s", false,
                nameof(Stats.attackSpeed))
            .Add("Cooldown", Number(stats.cooldown) + " s", false, nameof(Stats.cooldown))
            .Add("Range", Number(stats.range), false, nameof(Stats.range))
            .Add("Projectiles", stats.projectiles.ToString(CultureInfo.InvariantCulture), false,
                nameof(Stats.projectiles))
            .Add("Aim wander", "±" + Number(stats.aimWander) + "°", false,
                nameof(Stats.aimWander))
            .Add("Knockback", Number(stats.knockback), false, nameof(Stats.knockback))
            .Add("Crit chance", Percent(weaponCrit), false, nameof(Stats.critChance))
            .Add("Crit damage", "×" + Number(stats.critMultiplier), false,
                nameof(Stats.critMultiplier)));

        StatsViewSection runBonuses = new StatsViewSection("Run bonuses")
            .Add("Area", "+" + Percent(stats.area), false, nameof(Stats.area))
            .Add("Pull range", Number(stats.pullGemsRange), false, nameof(Stats.pullGemsRange))
            .Add("Double gems", Percent(stats.doubleGemChance), false,
                nameof(Stats.doubleGemChance))
            .Add("Freeze chance", Percent(stats.freezeChance), false,
                nameof(Stats.freezeChance))
            .Add("Rerolls", stats.rerollsLeft.ToString(CultureInfo.InvariantCulture), false,
                nameof(Stats.rerollsLeft));

        if (stats.bigShotBonus > 0f)
            runBonuses.Add("Big shot", "+" + Percent(stats.bigShotBonus) + " damage", false,
                nameof(Stats.bigShotBonus));
        if (stats.critKillPopDamageShare > 0f)
            runBonuses.Add("Crit kill pop", Percent(stats.critKillPopDamageShare) + " of hit", true,
                nameof(Stats.critKillPopDamageShare));
        if (stats.critHealingRanks > 0)
            runBonuses.Add("Crit healing",
                Percent(stats.critHealingRanks * Calibration.Current.perks.critHealMaxHpSharePerLevel) +
                " max HP", false, nameof(Stats.critHealingRanks));
        if (stats.closeCallRanks > 0)
            runBonuses.Add("Close call", stats.closeCallRanks + " rank" +
                (stats.closeCallRanks == 1 ? string.Empty : "s"), false,
                nameof(Stats.closeCallRanks), nameof(Stats.closeCallStrengthMultiplier));
        if (stats.gemPopDamage > 0f)
            runBonuses.Add("Gem pop", Number(stats.gemPopDamage) + " damage", true,
                nameof(Stats.gemPopDamage));
        if (stats.gemHealingRanks > 0)
            runBonuses.Add("Gem healing", "Every " +
                GreedEffects.HealingThreshold(stats.gemHealingRanks) + " gems", false,
                nameof(Stats.gemHealingRanks));
        if (stats.nearbyMobSlow > 0f)
            runBonuses.Add("Slow aura", Percent(stats.nearbyMobSlow), true,
                nameof(Stats.nearbyMobSlow));
        if (stats.shockwaveUnlocked)
            runBonuses.Add("Shockwave", "Every " + Number(Calibration.Current.perks.shockwaveInterval) +
                " s", true, nameof(Stats.shockwaveUnlocked),
                nameof(Stats.shockwaveStrengthMultiplier));
        if (stats.bulkBurnUnlocked)
            runBonuses.Add("Retaliation burn", "Unlocked", false,
                nameof(Stats.bulkBurnUnlocked), nameof(Stats.bulkBurnStrengthMultiplier));
        result.Sections.Add(runBonuses);

        return result;
    }

    private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    private static string Percent(float value) => Mathf.RoundToInt(value * 100f) + "%";
}
