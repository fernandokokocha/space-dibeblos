using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class StatsViewRow
{
    public string Label { get; }
    public string Value { get; }

    public StatsViewRow(string label, string value)
    {
        Label = label;
        Value = value;
    }
}

public sealed class StatsViewSection
{
    public string Heading { get; }
    public List<StatsViewRow> Rows { get; } = new List<StatsViewRow>();

    public StatsViewSection(string heading) => Heading = heading;

    public StatsViewSection Add(string label, string value)
    {
        Rows.Add(new StatsViewRow(label, value));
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
                yield return row.Label + "|" + row.Value;
        }
    }

    public static StatsViewData ForLoadout(GameSetup source, string hero, string weapon,
        string passiveItem, string passiveItemSlot3)
    {
        GameSetup setup = Object.Instantiate(source);
        GameObject preview = new GameObject("Stats preview");
        try
        {
            setup.klass = hero;
            setup.weapon = weapon;
            setup.passiveItem = passiveItem;
            setup.passiveItemSlot3 = passiveItemSlot3;
            Stats stats = preview.AddComponent<Stats>();
            stats.Setup(setup);
            if (!string.IsNullOrWhiteSpace(weapon))
            {
                WeaponCalibration values = Calibration.Current.Weapon(weapon);
                Weapon.ApplyWeaponStats(stats, values.range,
                    WeaponLevels.Cooldown(weapon, setup.LevelOf(WeaponLevels.Kind, weapon)));
            }
            return Build(stats, 1, stats.baseHP, setup);
        }
        finally
        {
            Destroy(preview);
            Destroy(setup);
        }
    }

    public static StatsViewData ForRun(Stats stats, int level, Health health, GameSetup setup) =>
        Build(stats, level, health ? health.maxHP : stats.baseHP, setup);

    private static StatsViewData Build(Stats stats, int level, float maxHp, GameSetup setup)
    {
        var result = new StatsViewData();
        string hero = string.IsNullOrWhiteSpace(stats.klass) ? setup.klass : stats.klass;
        string weapon = setup.weapon;
        int heroLevel = setup.LevelOf(HeroLevels.Kind, hero);
        int weaponLevel = setup.LevelOf(WeaponLevels.Kind, weapon);
        float hitbox = string.IsNullOrWhiteSpace(hero) ? 1f : Calibration.Current.Hero(hero).hitboxScale;
        float weaponDamage = stats.damage * WeaponLevels.DamageMultiplier(weapon, weaponLevel);
        float weaponCrit = WeaponLevels.CritChance(weapon, weaponLevel, stats.critChance);

        result.Sections.Add(new StatsViewSection("Run now")
            .Add("Level", level.ToString(CultureInfo.InvariantCulture)));
        result.Sections.Add(new StatsViewSection("Hero: " + Display(hero, "Pick a hero"))
            .Add("Hero perk", string.IsNullOrWhiteSpace(hero) ? "-" : HeroLevels.NextDescription(hero, heroLevel))
            .Add("Hit points", Number(maxHp))
            .Add("Move speed", Number(stats.movementSpeed))
            .Add("HP regen", Number(stats.hpRegenPerMinute) + " / min")
            .Add("Armor", stats.armor.ToString(CultureInfo.InvariantCulture) +
                " (" + Mathf.RoundToInt(stats.damageReduction * 100f) + "% less)")
            .Add("Dodge", Percent(stats.dodge))
            .Add("Hitbox", Percent(hitbox)));
        result.Sections.Add(new StatsViewSection("Weapon: " + Display(weapon, "Pick a weapon"))
            .Add("Level perk", string.IsNullOrWhiteSpace(weapon) ? "-" :
                WeaponLevels.NextDescription(weapon, weaponLevel))
            .Add("Damage", Number(weaponDamage))
            .Add("Cooldown", Number(stats.cooldown) + " s")
            .Add("Range", Number(stats.range))
            .Add("Projectiles", stats.projectiles.ToString(CultureInfo.InvariantCulture))
            .Add("Crit chance", Percent(weaponCrit))
            .Add("Crit damage", "×" + Number(stats.critMultiplier)));
        result.Sections.Add(new StatsViewSection("Run bonuses")
            .Add("Pull range", Number(stats.pullGemsRange))
            .Add("XP gain", "+0%")
            .Add("Rerolls", stats.rerollsLeft.ToString(CultureInfo.InvariantCulture)));

        StatsViewSection items = new StatsViewSection("Items");
        string[] equipped = { setup.passiveItem, setup.passiveItemSlot3 };
        foreach (string item in equipped.Where(value => !string.IsNullOrWhiteSpace(value)).Distinct())
            items.Add(item, "Level " + setup.LevelOf(ItemLevels.Kind, item));
        if (items.Rows.Count == 0) items.Add("None", "No suspicious trinkets");
        result.Sections.Add(items);
        return result;
    }

    private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    private static string Percent(float value) => Mathf.RoundToInt(value * 100f) + "%";
    private static string Display(string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;

    private static void Destroy(Object value)
    {
        if (!value) return;
        if (Application.isPlaying) Object.Destroy(value);
        else Object.DestroyImmediate(value);
    }
}
