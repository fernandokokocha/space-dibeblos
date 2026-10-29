using UnityEngine;

public class DealDamage : MonoBehaviour
{
    public AudioSource audio;
    [Min(0f)] public float damage = 1f;
    public float damageCooldown;

    private float currentCooldown;

    void Start()
    {
        currentCooldown = 0.0f;
    }

    void Update()
    {
        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            TryDamagePlayer(collision.gameObject, Random.Range(0f, 1f));
        }
        else
        {
            TryDamageMob(collision.gameObject.GetComponentInParent<Mob>());
        }
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            TryDamagePlayer(collision.gameObject, Random.Range(0f, 1f));
        }
        else
        {
            TryDamageMob(collision.gameObject.GetComponentInParent<Mob>());
        }
    }

    public bool TryDamagePlayer(GameObject go, float switchRoll)
    {
        Mob sourceMob = GetComponentInParent<Mob>();
        if (ShrineEffectRuntime.IsFrozen || (sourceMob && !sourceMob.CanAttack))
            return false;

        if (currentCooldown > 0)
            return false;

        if (sourceMob && sourceMob.TrySwitch(go.transform, switchRoll, Time.time))
        {
            currentCooldown = damageCooldown;
            return false;
        }

        Health playerHealth = go.transform.GetChild(0).GetComponent<Health>();
        Health source = sourceMob ? sourceMob.myHealth :
            (transform.parent ? transform.parent.GetComponentInChildren<Health>() : null);
        bool dealt = playerHealth.DealDamage(-damage, source);
        if (dealt)
            SoundEffectPlayer.PlayOneShot(audio, SoundEffect.PlayerHurt);
        currentCooldown = damageCooldown;
        return dealt;
    }

    public bool TryDamageMob(Mob target)
    {
        Mob sourceMob = GetComponentInParent<Mob>();
        if (ShrineEffectRuntime.IsFrozen || currentCooldown > 0 || !sourceMob ||
            !target || target == sourceMob || target.IsSwitched == sourceMob.IsSwitched)
            return false;

        DealDamage targetContact = target.GetComponentInChildren<DealDamage>();
        if (!targetContact || targetContact.currentCooldown > 0)
            return false;

        Health targetHealth = target.myHealth ? target.myHealth : target.GetComponentInChildren<Health>();
        Health sourceHealth = sourceMob.myHealth ? sourceMob.myHealth : sourceMob.GetComponentInChildren<Health>();
        if (!targetHealth || !sourceHealth)
            return false;

        // Resolve one collision as a simultaneous exchange. Capturing both sources first keeps
        // the retaliation intact even when the first applied hit is lethal.
        string sourceDamageName = sourceMob.IsSwitched
            ? PoliticianSwitchRuntime.DamageSource
            : null;
        string targetDamageName = target.IsSwitched
            ? PoliticianSwitchRuntime.DamageSource
            : null;
        currentCooldown = damageCooldown;
        targetContact.currentCooldown = targetContact.damageCooldown;

        bool sourceDealt = targetHealth.DealDamage(-damage, sourceHealth, sourceDamageName);
        bool targetDealt = sourceHealth.DealDamage(-targetContact.damage, targetHealth,
            targetDamageName);
        return sourceDealt || targetDealt;
    }
}
