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
            DealOneDmgRespectingCooldown(collision.gameObject);
        }
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            DealOneDmgRespectingCooldown(collision.gameObject);
        }
    }

    private void DealOneDmgRespectingCooldown(GameObject go)
    {
        Mob sourceMob = GetComponentInParent<Mob>();
        if (ShrineEffectRuntime.IsFrozen || (sourceMob && !sourceMob.CanAttack))
            return;

        if (currentCooldown <= 0)
        {
            Health playerHealth = go.transform.GetChild(0).GetComponent<Health>();
            Health source = transform.parent ? transform.parent.GetComponentInChildren<Health>() : null;
            if (playerHealth.DealDamage(-damage, source))
            {
                SoundEffectPlayer.PlayOneShot(audio, SoundEffect.PlayerHurt);
            }
            currentCooldown = damageCooldown;
        }
    }
}
