using System;
using UnityEngine;

public class Mob : MonoBehaviour
{
    public EnemyDefinition definition;

    // you can't set Transforms in Prefabs in the editor - these fields are public for other scripts
    public Transform player;
    public Transform gemsXPContainer;
    public Transform gemsUpgradeContainer;
    public DibeblosCamera dibeblosCamera;

    public float speed;
    public float pGemXP;
    public float pGemUpgrade;
    public GameObject gemXPPrefab;
    public GameObject gemUpgradePrefab;
    public bool alwaysSpawnUpgrade = false;
    [System.NonSerialized] public Health myHealth;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private ChargerController charger;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        charger = GetComponent<ChargerController>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        myHealth = transform.GetChild(0).GetComponent<Health>();
        if (definition)
        {
            definition.ApplyTo(this, myHealth, GetComponentInChildren<DealDamage>());
            gameObject.name = definition.displayName;
        }
        myHealth.OnDeath += PlayDeathSound;
        myHealth.OnDeath += MaybeSpawnGems;
    }
    public void SetOnDeath(Action OnDeath)
    {
        myHealth = transform.GetChild(0).GetComponent<Health>();
        myHealth.OnDeath += OnDeath;
    }

    void FixedUpdate()
    {
        if (IsWayOffCamera() && (!charger || charger.AllowsCameraTeleport))
        {
            TeleportToCameraEdge();
        }

        if (player)
        {
            if (charger)
            {
                charger.Move(rb, player, sr, Time.fixedDeltaTime);
                return;
            }

            Vector2 newPosition = CalculateNextPosition(
                rb.transform.position,
                player.position,
                speed,
                Time.fixedDeltaTime
            );
            rb.MovePosition(newPosition);
            sr.flipX = transform.position.x > player.position.x;
        }
    }
    public static Vector2 CalculateNextPosition(Vector2 currentPosition, Vector2 targetPosition, float speed, float deltaTime)
    {
        return Vector2.MoveTowards(currentPosition, targetPosition, speed * deltaTime);
    }
    private void MaybeSpawnGems()
    {
        float r = UnityEngine.Random.Range(0f, 1f);
        if (alwaysSpawnUpgrade) r = 0.0f;
        if (r < pGemUpgrade)
        {
            Quaternion rotation = gemUpgradePrefab.transform.rotation;
            Instantiate(gemUpgradePrefab, transform.position, rotation, gemsUpgradeContainer);
            return;
        }

        r = UnityEngine.Random.Range(0f, 1f);
        if (r < pGemXP)
        {
            Quaternion rotation = gemXPPrefab.transform.rotation;
            Instantiate(gemXPPrefab, transform.position, rotation, gemsXPContainer);
        }
    }
    private void PlayDeathSound()
    {
        SoundEffectPlayer.PlayOneShot(transform.parent.GetComponent<AudioSource>(), SoundEffect.EnemyDeath);
    }
    private bool IsWayOffCamera()
    {
        Vector3 inCameraPosition = Camera.main.WorldToViewportPoint(transform.position);
        return inCameraPosition.x < -0.30f || inCameraPosition.x > 1.30f || inCameraPosition.y < -0.30f || inCameraPosition.y > 1.30f;
    }
    private void TeleportToCameraEdge()
    {
        transform.position = dibeblosCamera.GetOffCameraPoint();
    }
}
