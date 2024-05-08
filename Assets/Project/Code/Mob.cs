using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mob : MonoBehaviour
{
    public Transform player;
    public float speed;

    private SpriteRenderer sr;
    private Rigidbody2D rb;

    void Start()
    {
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
    }
}
