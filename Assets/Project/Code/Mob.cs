using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mob : MonoBehaviour
{
    public Transform player;
    public float speed;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, speed);
            sr.flipX = transform.position.x > player.position.x;
        }
    }

    // public void SetPlayer(Transform t)
    // {
    //     player = t;
    // }
}
