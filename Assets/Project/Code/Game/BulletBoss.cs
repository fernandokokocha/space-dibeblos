using System.Collections;
using UnityEngine;

public class BulletBoss : MonoBehaviour
{
    private bool dispatched = false;
    private float damage;
    private float TTL;

    private Transform player;
    private AudioSource damageAudio;
    private Health source;
    public void Setup(float speed, float range, float damage, AudioSource damageAudio, Health source = null)
    {
        this.damageAudio = damageAudio;
        this.damage = damage;
        this.source = source;
        TTL = range / speed;
        player = GameObject.FindWithTag("Player").transform;
        StartCoroutine(DestroyAfter(TTL));
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (dispatched) return;
        if (collider.gameObject.tag == "Player")
        {
            dispatched = true;


            Health playerHealth = player.transform.GetChild(0).GetComponent<Health>();
            if (playerHealth.DealDamage(-damage, source))
            {
                SoundEffectPlayer.PlayOneShot(damageAudio, SoundEffect.PlayerHurt);
            }

            Destroy(gameObject);
        }
    }
    private IEnumerator DestroyAfter(float TTL)
    {
        yield return new WaitForSeconds(TTL);
        Destroy(gameObject);
    }
}
