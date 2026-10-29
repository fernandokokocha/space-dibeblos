using UnityEngine;

[DisallowMultipleComponent]
public sealed class PoliticianSwitchRuntime : MonoBehaviour
{
    public const string DamageSource = "Switched mobs";

    public static PoliticianSwitchRuntime AddForHero(GameObject player, string hero)
    {
        if (!player || hero != "Politician")
            return null;
        return player.AddComponent<PoliticianSwitchRuntime>();
    }
}
