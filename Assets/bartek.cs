using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bartek : MonoBehaviour
{
    float minY;
    float minX;
    float maxX;
    float maxY;
    [SerializeField] float speed = 0.005f;

    // Start is called before the first frame update
    void Start()
    {
        minX = -(Screen.width / 2.0f);
        maxX = +(Screen.width / 2.0f);

        minY = -(Screen.height / 2.0f);
        maxY = +(Screen.height / 2.0f);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 tempPos = transform.position;
        
        if (Input.GetKey(KeyCode.RightArrow))
        {
            tempPos.x = tempPos.x + speed;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            tempPos.x = tempPos.x - speed;
        }

        if (Input.GetKey(KeyCode.UpArrow))
        {
            tempPos.y = tempPos.y + speed;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            tempPos.y = tempPos.y - speed;
        }

        transform.position = tempPos;

        var pos = Camera.main.WorldToViewportPoint(transform.position);
        pos.x = Mathf.Clamp01(pos.x);
        pos.y = Mathf.Clamp01(pos.y);
        transform.position = Camera.main.ViewportToWorldPoint(pos);

    }
}
