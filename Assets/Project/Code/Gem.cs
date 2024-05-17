using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            XP xp = collider.gameObject.GetComponent<XP>();
            xp.Add(1);
            transform.parent.GetComponent<AudioSource>().Play();
            Destroy(gameObject);
        }
    }
}
