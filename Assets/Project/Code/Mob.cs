using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mob : MonoBehaviour
{
    public Transform player;
    public AudioSource audio;
    public float speed;
    public float damageCooldown;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private float currentCooldown;

    void Start()
    {
        currentCooldown = 0.0f;
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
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
            Health playerHealth = collision.gameObject.transform.GetChild(0).GetComponent<Health>();
            if (currentCooldown <= 0)
            {
                playerHealth.UpdateHP(-1.0f);
                currentCooldown = damageCooldown;
                audio.Play();
            }
        }
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Health playerHealth = collision.gameObject.transform.GetChild(0).GetComponent<Health>();
            if (currentCooldown <= 0)
            {
                playerHealth.UpdateHP(-1.0f);
                currentCooldown = damageCooldown;
                audio.Play();
            }
        }
    }
}
