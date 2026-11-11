using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CatalogPerkEntry
{
    public readonly string id;
    public readonly PerkSchool school;
    public readonly string label;
    public readonly bool special;

    public CatalogPerkEntry(Type type, PerkSchool school, string label, bool special = false)
    {
        id = type.Name;
        this.school = school;
        this.label = label;
        this.special = special;
    }
}

public static class CatalogData
{
    public static readonly PerkSchool[] Schools =
    {
        PerkSchool.Firepower, PerkSchool.Precision, PerkSchool.Bulk,
        PerkSchool.Swift, PerkSchool.Greed, PerkSchool.Control
    };

    public static readonly CatalogPerkEntry[] Perks =
    {
        new CatalogPerkEntry(typeof(DamagePerk), PerkSchool.Firepower, "+20% damage"),
        new CatalogPerkEntry(typeof(KnockbackPerk), PerkSchool.Firepower, "Hits push mobs away"),
        new CatalogPerkEntry(typeof(BigShotPerk), PerkSchool.Firepower, "Every 5th shot is big"),
        new CatalogPerkEntry(typeof(FirepowerRangePerk), PerkSchool.Firepower, "Damage, range, wander", true),
        new CatalogPerkEntry(typeof(CritChancePerk), PerkSchool.Precision, "Crit chance"),
        new CatalogPerkEntry(typeof(CritMultiplierPerk), PerkSchool.Precision, "Crit multiplier"),
        new CatalogPerkEntry(typeof(CritKillPopPerk), PerkSchool.Precision, "Crit kills pop"),
        new CatalogPerkEntry(typeof(CritHealingPerk), PerkSchool.Precision, "Crits heal", true),
        new CatalogPerkEntry(typeof(HPRegenPerk), PerkSchool.Bulk, "HP regeneration"),
        new CatalogPerkEntry(typeof(MaxHpPerk), PerkSchool.Bulk, "More max HP"),
        new CatalogPerkEntry(typeof(SlowAuraPerk), PerkSchool.Bulk, "Nearby mobs slow down"),
        new CatalogPerkEntry(typeof(BulkBurnPerk), PerkSchool.Bulk, "Revenge burn", true),
        new CatalogPerkEntry(typeof(AttackSpeedPerk), PerkSchool.Swift, "Attack speed"),
        new CatalogPerkEntry(typeof(MovementSpeedPerk), PerkSchool.Swift, "Movement speed"),
        new CatalogPerkEntry(typeof(DodgePerk), PerkSchool.Swift, "Dodge"),
        new CatalogPerkEntry(typeof(CloseCallPerk), PerkSchool.Swift, "Dodge zap", true),
        new CatalogPerkEntry(typeof(RerollPerk), PerkSchool.Greed, "Reroll"),
        new CatalogPerkEntry(typeof(GemPopPerk), PerkSchool.Greed, "Gems pop"),
        new CatalogPerkEntry(typeof(DoubleGemPerk), PerkSchool.Greed, "Double gems"),
        new CatalogPerkEntry(typeof(GemHealingPerk), PerkSchool.Greed, "Gem snacks heal", true),
        new CatalogPerkEntry(typeof(ArmorPerk), PerkSchool.Control, "Armor"),
        new CatalogPerkEntry(typeof(AreaPerk), PerkSchool.Control, "Area"),
        new CatalogPerkEntry(typeof(FreezeChancePerk), PerkSchool.Control, "Freeze on hit"),
        new CatalogPerkEntry(typeof(ShockwavePerk), PerkSchool.Control, "Shockwave", true)
    };

    public static string Drops(MobCalibration mob)
    {
        CalibrationData data = Calibration.Current;
        if (data.events.Any(value => value.boss && value.mob == mob.name))
            return $"{data.currency.bossDrops} currency, chest, caged hero";
        string gems = mob.gemsPerDrop > 1
            ? $"{mob.gemsPerDrop} gems"
            : mob.upgradeGemChance > 0f
                ? $"Upgrade gem {mob.upgradeGemChance * 100f:0}%"
                : $"Gem {mob.gemChance * 100f:0}%";
        return data.chests.droppedBy.Contains(mob.name) ? $"{gems}, chest" : gems;
    }

    public static bool IsKnownPerk(string id) => Perks.Any(value => value.id == id);

    public static string WeaponDescription(string weapon)
    {
        switch (weapon)
        {
            case Loadout.Beam: return "Fast straight shot.";
            case Loadout.DogLauncher: return "Bites a mob, then fetches a second one.";
            case Loadout.Laser: return "Pierces two mobs, weaker on each.";
            case Loadout.PlasmaGrenade: return "Explodes on hit, hurting every mob nearby.";
            case Loadout.Bazooka: return "A heavy rocket that hits one mob hard and throws it far away.";
            default: return string.Empty;
        }
    }

    public static string ItemDescription(string item)
    {
        switch (item)
        {
            case Loadout.Feather: return "Caps how hard one hit can hurt. Dash goes twice as far.";
            case Loadout.VampireFangs: return "Hits heal you. No other healing works.";
            case Loadout.MagicMirror: return "Doubles your projectiles; mirrored shots hit softer.";
            case Loadout.PlotArmor: return "Survive a lethal hit at 1 HP.";
            case Loadout.GreedyWig: return "Gems are worth more XP, but vanish if ignored.";
            case Loadout.PetRock: return "Rocks circle you, bonking mobs away.";
            default: return string.Empty;
        }
    }

    public static bool IsWeapon(string item) =>
        Calibration.Current.weapons.Any(weapon => weapon.name == item);

    public static string UnlockKind(string item) => IsWeapon(item) ? "Weapon" : "Item";

    public static string UnlockDescription(string item) =>
        IsWeapon(item) ? WeaponDescription(item) : ItemDescription(item);

    public static Dictionary<string, (string description, Color color)> PerkLooks()
    {
        GameObject preview = new GameObject("Catalog perk descriptions");
        Stats stats = preview.AddComponent<Stats>();
        var result = new PerkList(stats).AllPerks.ToDictionary(
            perk => perk.GetType().Name, perk => (perk.GetNameWithRarity(), UiPalette.Perk(perk)));
        if (Application.isPlaying) UnityEngine.Object.Destroy(preview);
        else UnityEngine.Object.DestroyImmediate(preview);
        return result;
    }
}

public static class CatalogDiscovery
{
    public static bool OfferPerks(GameSetup setup, IEnumerable<IPerk> offered)
    {
        if (!setup || offered == null) return false;
        bool changed = false;
        foreach (IPerk perk in offered)
            if (perk != null && setup.DiscoverPerk(perk.GetType().Name)) changed = true;
        return changed;
    }

    public static bool MeetMob(GameSetup setup, string mobName) =>
        setup && setup.DiscoverMob(mobName);
}

public sealed class CatalogView : MonoBehaviour
{
    private const float MobPictureSize = 96f;

    private GameSetup setup;
    private GameObject screen;
    private Transform content;
    private ScrollRect scroll;
    private Button schoolsTab;
    private Button mobsTab;
    private Button weaponsTab;

    public static CatalogView Create(Transform parent, GameSetup setup)
    {
        CatalogView view = UiBlocks.Overlay(parent, "Catalog overlay").AddComponent<CatalogView>();
        view.setup = setup;
        view.Build();
        return view;
    }

    public bool IsOpen => screen.activeSelf;

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        screen.SetActive(true);
        transform.SetAsLastSibling();
        ShowSchools();
    }

    public void Close() => screen.SetActive(false);

    public void ShowSchools()
    {
        Transform page = NewPage("Schools page");
        UiBlocks.Pick(schoolsTab, mobsTab, weaponsTab);
        Dictionary<string, (string description, Color color)> looks = CatalogData.PerkLooks();
        foreach (PerkSchool school in CatalogData.Schools)
            BuildSchool(page, school, looks);
    }

    public void ShowMobs()
    {
        Transform page = NewPage("Mobs page");
        UiBlocks.Pick(mobsTab, schoolsTab, weaponsTab);
        MobPortraits portraits = MobPortraits.Load();
        foreach (MobCalibration mob in Calibration.Current.mobs)
            BuildMob(page, mob, portraits.For(mob.name));
    }

    public void ShowWeapons()
    {
        Transform page = NewPage("Weapons page");
        UiBlocks.Pick(weaponsTab, schoolsTab, mobsTab);
        WeaponPictures pictures = WeaponPictures.Load();
        foreach (WeaponCalibration weapon in Calibration.Current.weapons)
            BuildWeapon(page, weapon, pictures.For(weapon.name));
    }

    private void Build()
    {
        screen = UiBlocks.Overlay(transform, "Catalog screen");
        RectTransform window = UiBlocks.Window(screen.transform, "Catalog panel");
        MenuWindowFrame.Apply(window, MenuWindowFrame.CatalogSize);
        UiBlocks.Header(window, "Catalog", Close);
        RectTransform body = UiBlocks.Body(window);
        Button[] tabs = UiBlocks.Tabs(body, "Schools and perks", "Mobs", "Weapons");
        schoolsTab = tabs[0];
        mobsTab = tabs[1];
        weaponsTab = tabs[2];
        schoolsTab.onClick.AddListener(ShowSchools);
        mobsTab.onClick.AddListener(ShowMobs);
        weaponsTab.onClick.AddListener(ShowWeapons);
        content = UiBlocks.List(body, "Scroll area");
        scroll = content.GetComponentInParent<ScrollRect>();
        screen.SetActive(false);
    }

    private void BuildWeapon(Transform page, WeaponCalibration weapon,
        WeaponPictures.Picture picture)
    {
        bool unlocked = setup && setup.IsItemUnlocked(weapon.name);
        RectTransform cell = UiBlocks.Cell(page, unlocked ? weapon.name : "Unknown",
            unlocked ? UiPalette.Card : UiPalette.Unknown);
        if (unlocked && picture != null)
            UiBlocks.Picture(cell, picture.sprite, picture.tint, MobPictureSize);
        RectTransform about = UiBlocks.Column(cell, "About");
        UiBlocks.Title(about, unlocked ? weapon.name : "???");
        if (!unlocked)
        {
            UiBlocks.Row(about, "Found in a chest");
            return;
        }
        UiBlocks.Row(about, CatalogData.WeaponDescription(weapon.name));
        UiBlocks.Row(about, "Range", weapon.range.ToString("0.##"));
        UiBlocks.Row(about, "Fires every", $"{WeaponLevels.Cooldown(weapon.name, 1):0.##} s");
    }

    private Transform NewPage(string name)
    {
        var children = new List<GameObject>();
        foreach (Transform child in content) children.Add(child.gameObject);
        foreach (GameObject child in children)
        {
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }
        scroll.verticalNormalizedPosition = 1f;
        return UiBlocks.Column(content, name, UiBlocks.Padding);
    }

    private void BuildSchool(Transform page, PerkSchool school,
        Dictionary<string, (string description, Color color)> looks)
    {
        RectTransform section = UiBlocks.Column(page, school.ToString());
        UiBlocks.Banner(section, school.ToString(), UiPalette.School(school));
        foreach (CatalogPerkEntry perk in CatalogData.Perks.Where(value => value.school == school))
        {
            bool discovered = setup && setup.DiscoveredPerks.Contains(perk.id);
            if (!discovered)
            {
                UiBlocks.Row(UiBlocks.Cell(section, "Unknown", UiPalette.Unknown), "???");
                continue;
            }
            Color fill = perk.special ? UiPalette.Special : looks[perk.id].color;
            RectTransform cell = UiBlocks.Cell(section, perk.id, fill);
            if (perk.special) UiBlocks.Row(cell, looks[perk.id].description, "Special");
            else UiBlocks.Row(cell, looks[perk.id].description);
        }
    }

    private void BuildMob(Transform page, MobCalibration mob, MobPortraits.Portrait portrait)
    {
        bool discovered = setup && setup.DiscoveredMobs.Contains(mob.name);
        RectTransform cell = UiBlocks.Cell(page, discovered ? mob.name : "Unknown",
            discovered ? UiPalette.Card : UiPalette.Unknown);
        if (discovered) UiBlocks.Picture(cell, portrait.sprite, portrait.tint, MobPictureSize);
        RectTransform about = UiBlocks.Column(cell, "About");
        UiBlocks.Title(about, discovered ? mob.name : "???");
        if (!discovered)
        {
            UiBlocks.Row(about, "Not met yet");
            return;
        }
        UiBlocks.Row(about, "HP", $"{mob.hp:0.##}");
        UiBlocks.Row(about, "Speed", $"{mob.speed:0.##}");
        UiBlocks.Row(about, "Damage", $"{mob.damage:0.##}");
        UiBlocks.Row(about, "Drops", CatalogData.Drops(mob));
    }
}
