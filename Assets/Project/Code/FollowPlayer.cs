using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField]
    public Transform player;

    [SerializeField]
    public Vector3 offset;

    void Start()
    {
        offset = transform.position;
    }

    void Update()
    {
        transform.position = new Vector3(
            player.position.x + offset.x,
            player.position.y + offset.y,
            offset.z
        );
    }
}
