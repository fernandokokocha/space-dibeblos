using UnityEngine;

[DisallowMultipleComponent]
public sealed class PoliticianSwitchRuntime : MonoBehaviour
{
    public const string DamageSource = "Switched mobs";
    public float SwitchDuration { get; private set; }

    public static PoliticianSwitchRuntime AddForHero(GameObject player, string hero, int level = 1)
    {
        if (!player || hero != "Politician")
            return null;
        PoliticianSwitchRuntime runtime = player.AddComponent<PoliticianSwitchRuntime>();
        runtime.SwitchDuration = HeroLevels.PerkValue("Politician", level);
        return runtime;
    }

    public static bool Protects(Mob mob) => mob && mob.IsSwitched;
}
