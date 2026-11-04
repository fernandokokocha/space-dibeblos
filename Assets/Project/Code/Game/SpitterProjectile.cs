using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SpitterProjectile : MonoBehaviour
{
    private Transform target;
    private AudioSource damageAudio;
    private float damage;
    private bool spent;
    private Health source;
    private Rigidbody2D body;
    private Vector2 movingVelocity;

    public void Setup(
        Transform target,
        Vector2 direction,
        float speed,
        float range,
        float damage,
        AudioSource damageAudio,
        Health source = null)
    {
        this.target = target;
        this.damage = Mathf.Max(0f, damage);
        this.damageAudio = damageAudio;
        this.source = source;
        body = GetComponent<Rigidbody2D>();
        movingVelocity = direction.normalized * Mathf.Max(0f, speed);
        body.velocity = movingVelocity;
        EnemyProjectileVisuals.Apply(gameObject);
        StartCoroutine(DestroyAfter(CalculateLifetime(range, speed)));
    }

    private void FixedUpdate()
    {
        if (!body) body = GetComponent<Rigidbody2D>();
        body.velocity = ShrineEffectRuntime.IsFrozen ? Vector2.zero : movingVelocity;
    }

    public static float CalculateLifetime(float range, float speed)
    {
        return speed > 0f ? Mathf.Max(0f, range) / speed : 0f;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        Mob sourceMob = source ? source.GetComponentInParent<Mob>() : null;
        if (spent || ShrineEffectRuntime.IsFrozen || (sourceMob && !sourceMob.CanAttack))
            return;

        bool hitPlayer = collider.CompareTag("Player");
        Mob victimMob = collider.GetComponentInParent<Mob>();
        bool hitSwitchedMob = sourceMob && !sourceMob.IsSwitched && victimMob &&
            victimMob.IsSwitched;
        if (!hitPlayer && !hitSwitchedMob)
            return;

        spent = true;
        Transform victim = hitSwitchedMob
            ? victimMob.transform
            : (target ? target : collider.transform);
        Health health = victim.GetComponentInChildren<Health>();
        if (health && health.DealDamage(-damage, source) && hitPlayer)
            SoundEffectPlayer.PlayOneShot(damageAudio, SoundEffect.PlayerHurt);
        Destroy(gameObject);
    }

    private IEnumerator DestroyAfter(float lifetime)
    {
        yield return new WaitForSeconds(lifetime);
        Destroy(gameObject);
    }
}
