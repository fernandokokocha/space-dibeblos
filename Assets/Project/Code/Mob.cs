using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mob : MonoBehaviour
{
    // you can't set Transforms in Prefabs in the editor - these fields are public for other scripts
    public Transform player;
    public Transform gemsContainer;

    public float speed;
    public float pGem;
    public GameObject gemPrefab;

    private SpriteRenderer sr;
    private Rigidbody2D rb;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Health myHealth = transform.GetChild(0).GetComponent<Health>();
        myHealth.OnDeath += PlayDeathSound;
        myHealth.OnDeath += MaybeSpawnXPGem;
    }

    void FixedUpdate()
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
