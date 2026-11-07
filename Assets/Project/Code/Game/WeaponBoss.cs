using UnityEngine;

public class WeaponBoss : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float speed = 5.0f;
    public float range = 50.0f;
    public float damage = 1.0f;
    public int projectiles = 18;
    public float cooldown = 5;

    private AudioSource shootAudio;
    private AudioSource damageAudio;
    private Transform player;
    private BossVisualAnimator visualAnimator;

    private float currentCooldown = 0;
    private float eventCooldown = -1f;
    private float eventProjectileScale = 1f;
    private Color eventProjectileColor = Color.white;
    private bool eventProjectileVisual;
    public void Start()
    {
        BossCalibration values = Calibration.Current.boss;
        speed = values.projectileSpeed;
        range = values.projectileRange;
        damage = values.projectileDamage;
        projectiles = values.projectiles;
        cooldown = values.cooldown;
        shootAudio = transform.GetChild(0).GetComponent<AudioSource>();
        damageAudio = transform.GetChild(1).GetComponent<AudioSource>();
        player = GameObject.FindWithTag("Player").transform;
        visualAnimator = GetComponentInParent<BossVisualAnimator>();
    }
    public void Update()
    {
        if (ShrineEffectRuntime.IsFrozen)
            return;

        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
        }

        if (currentCooldown <= 0)
        {
            SpawnBullets(player.position);
        }
    }
    public void Setup(Transform player)
    {
        this.player = player;
    }
    private void SpawnBullets(Vector3 targetPosition)
    {
        visualAnimator?.PlayShot();
        SoundEffectPlayer.PlayOneShot(shootAudio, SoundEffect.BossAttack);

        Vector3 baseVelocity = (targetPosition - transform.position).normalized;

        for (int i = 0; i < projectiles; i++)
        {
            var newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Rigidbody2D rb = newBullet.GetComponent<Rigidbody2D>();
            BulletBoss bulletBoss = newBullet.GetComponent<BulletBoss>();
            if (eventProjectileVisual)
            {
                newBullet.transform.localScale *= eventProjectileScale;
                SpriteRenderer bulletSprite = newBullet.GetComponent<SpriteRenderer>();
                if (bulletSprite) bulletSprite.color = eventProjectileColor;
            }
            Health source = transform.parent ? transform.parent.GetComponentInChildren<Health>() : null;
            bulletBoss.Setup(speed, range, damage, damageAudio, source);
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            float angleDiff = 20.0f;
            float angle = (angleDiff * i) - (angleDiff / 2.0f * (projectiles - 1));
            rb.velocity = Quaternion.Euler(0, 0, angle) * baseVelocity * speed;
        }

        currentCooldown = eventCooldown > 0f ? eventCooldown : cooldown;
    }

    public void SetEventCooldown(float seconds)
    {
        eventCooldown = seconds;
        if (seconds > 0f && currentCooldown > seconds)
            currentCooldown = seconds;
    }

    public void SetEventProjectileVisual(float scale, Color color)
    {
        eventProjectileScale = Mathf.Max(1f, scale);
        eventProjectileColor = color;
        eventProjectileVisual = scale > 1f || color != Color.white;
    }
}
