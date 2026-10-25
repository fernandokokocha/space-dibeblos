using UnityEngine;

public sealed class MenuStatValue
{
    public float Base { get; private set; }
    public float Upgrades { get; private set; }
    public float Hero { get; private set; }
    public float Weapon { get; private set; }
    public float Total => Base + Upgrades + Hero + Weapon;

    public MenuStatValue(float baseValue, float upgrades = 0f, float hero = 0f, float weapon = 0f)
    {
        Base = baseValue;
        Upgrades = upgrades;
        Hero = hero;
        Weapon = weapon;
    }
}

public sealed class MenuHeroStats
{
    public MenuStatValue HitPoints;
    public MenuStatValue MoveSpeed;
    public MenuStatValue HpRegen;
    public MenuStatValue Armor;
    public float DamageReduction;
    public MenuStatValue Dodge;
    public MenuStatValue Hitbox;
}

public sealed class MenuWeaponStats
{
    public string Name;
    public MenuStatValue Range;
    public MenuStatValue Cooldown;
    public string Effect;
}

public sealed class MenuUpgradeStats
{
    public MenuStatValue MaxProjectiles;
    public MenuStatValue ProjectilesWithEffect;
    public MenuStatValue Luck;
    public MenuStatValue PullRange;
    public MenuStatValue XpGain;
    public MenuStatValue Rerolls;
}

public sealed class MenuStatsSnapshot
{
    public MenuHeroStats Hero;
    public MenuWeaponStats Weapon;
    public MenuUpgradeStats Upgrades;
}

public static class MenuStatsBreakdown
{
    public static MenuStatsSnapshot Build(GameSetup setup, string hero, Weapon weapon)
    {
        HeroCalibration heroValues = string.IsNullOrWhiteSpace(hero) ? null : Calibration.Current.Hero(hero);
        PlayerCalibration player = Calibration.Current.player;
        float heroHp = heroValues == null ? 0f : heroValues.hpBonus;
        float heroSpeed = heroValues == null ? 0f : heroValues.movementSpeedBonus;
        float heroArmor = heroValues == null ? 0f : heroValues.armorBonus;
        float heroDodge = heroValues == null ? 0f : heroValues.dodgeBonus;
        float heroHitbox = heroValues == null ? 0f : heroValues.hitboxScale - 1f;
        WeaponCalibration weaponValues = weapon ? Calibration.Current.Weapon(weapon.itemName) : null;

        return new MenuStatsSnapshot
        {
            Hero = new MenuHeroStats
            {
                HitPoints = new MenuStatValue(player.hp, setup.upgradeHP, heroHp),
                MoveSpeed = new MenuStatValue(player.movementSpeed, setup.upgradeMovementSpeed, heroSpeed),
                HpRegen = new MenuStatValue(0f, setup.upgradeHpRegen),
                Armor = new MenuStatValue(0f, 0f, heroArmor),
                DamageReduction = Rules.ArmorToDamageReduction(Mathf.RoundToInt(heroArmor)),
                Dodge = new MenuStatValue(0f, 0f, heroDodge),
                Hitbox = new MenuStatValue(1f, 0f, heroHitbox)
            },
            Weapon = new MenuWeaponStats
            {
                Name = weapon ? weapon.itemName : null,
                Range = new MenuStatValue(0f, 0f, 0f, weaponValues != null ? weaponValues.range : 0f),
                Cooldown = new MenuStatValue(0f, 0f, 0f, weaponValues != null ? weaponValues.cooldown : 0f),
                Effect = weapon ? WeaponEffect(weapon.itemName) : "pick a weapon"
            },
            Upgrades = new MenuUpgradeStats
            {
                MaxProjectiles = Upgrade(GameSetup.MaxProjectilesBase, setup.maxProjectiles),
                ProjectilesWithEffect = Upgrade(GameSetup.ProjectilesWithEffectBase, setup.maxProjectilesLifesteal),
                Luck = Upgrade(GameSetup.LuckBase, setup.luck),
                PullRange = Upgrade(GameSetup.PullRangeBase, setup.pullRange),
                XpGain = Upgrade(GameSetup.XpGainBase, setup.xpGain),
                Rerolls = Upgrade(GameSetup.RerollsBase, setup.rerolls)
            }
        };
    }

    private static MenuStatValue Upgrade(float baseValue, float total)
    {
        return new MenuStatValue(baseValue, total - baseValue);
    }

    public static string WeaponEffect(string item)
    {
        switch (item)
        {
            case Loadout.DogLauncher: return "dog fetches nearby gems";
            case Loadout.Laser: return "pierces every mob in its line";
            case Loadout.PlasmaGrenade: return "blast on landing";
            default: return "straight, dependable zap";
        }
    }
}
