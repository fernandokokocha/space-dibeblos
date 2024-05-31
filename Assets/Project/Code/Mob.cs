using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mob : MonoBehaviour
{
    // you can't set Transforms in Prefabs in the editor - these fields are public for other scripts
    public Transform player;
    public Transform gemsContainer;

    public AudioSource audio;
    public float speed;
    public float damageCooldown;
    public float pGem;
    public GameObject gemPrefab;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private float currentCooldown;

    void Start()
    {
        currentCooldown = 0.0f;
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Health myHealth = transform.GetChild(0).GetComponent<Health>();
        myHealth.OnDeath += PlayDeathSound;
        myHealth.OnDeath += MaybeSpawnXPGem;
    }

    void Update()
    {
        if (player)
        {
            Vector3 newPosition = Vector3.MoveTowards(
                rb.transform.position,
                player.position,
                speed
            );
            rb.MovePosition(newPosition);
            sr.flipX = transform.position.x > player.position.x;
        }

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
        if (currentCooldown <= 0)
        {
            Health playerHealth = go.transform.GetChild(0).GetComponent<Health>();
            playerHealth.UpdateHP(-1.0f);
            currentCooldown = damageCooldown;
            audio.Play();
        }
    }

    private void MaybeSpawnXPGem()
    {
        if (Random.Range(0f, 1f) < pGem)
        {
            Quaternion rotation = gemPrefab.transform.rotation;
            Instantiate(gemPrefab, transform.position, rotation, gemsContainer);
        }
    }

    private void PlayDeathSound()
    {
        transform.parent.GetComponent<AudioSource>().Play();
    }
}
