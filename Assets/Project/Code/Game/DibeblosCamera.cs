using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DibeblosCamera : MonoBehaviour
{
    public Transform player;
    private Vector3 offset;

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

    public Vector3 GetOffCameraPoint()
    {
        float x, y;
        if (Random.Range(0, 2) == 0)
        {
            x = 1.2f;
            y = Random.Range(0.5f, 1.2f);
        }
        else
        {
            x = Random.Range(0.5f, 1.2f);
            y = 1.2f;
        }
        if (Random.Range(0, 2) == 0)
        {
            x = 1f - x;
        }
        if (Random.Range(0, 2) == 0)
        {
            y = 1f - y;
        }

        float z = -Camera.main.transform.position.z;
        return Camera.main.ViewportToWorldPoint(new Vector3(x, y, z));
    }
}
