using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Mob")
        {
            Health health = collider.gameObject.transform.GetChild(0).GetComponent<Health>();
            health.UpdateHP(-1.0f);
            Destroy(gameObject);
        }
    }

}
