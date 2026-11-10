using UnityEngine;

public static class BigShot
{
    public static bool BeginVolley(Stats stats)
    {
        if (!stats || stats.bigShotBonus <= 0f) return false;
        stats.shotsFired++;
        bool isBig = stats.shotsFired % Mathf.Max(1, Calibration.Current.perks.bigShotInterval) == 0;
        if (isBig) RunTelemetryRecorder.Active?.RecordBigShot();
        return isBig;
    }

    public static float DamageMultiplier(Stats stats, bool isBig) =>
        isBig && stats ? 1f + Mathf.Max(0f, stats.bigShotBonus) : 1f;

    public static bool ApplyKnockback(Stats stats, Transform mob, Vector2 origin, bool isBig)
    {
        return stats && stats.knockback > 0f && mob &&
            ControlEffects.BeginPushSlide(mob.GetComponent<Mob>(), origin, stats.knockback);
    }

    public static float VisualScale(bool isBig) =>
        isBig ? Calibration.Current.perks.bigShotVisualScale : 1f;

    public static Color Brighter(Color color, bool isBig) => isBig
        ? Color.Lerp(color, Color.white, Calibration.Current.perks.bigShotBrightness)
        : color;
}
