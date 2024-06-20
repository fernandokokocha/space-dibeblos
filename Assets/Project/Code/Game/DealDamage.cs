using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DealDamage : MonoBehaviour
{
    public AudioSource audio;
    public float damageCooldown;

    private float currentCooldown;

    void Start()
    {
        currentCooldown = 0.0f;
    }

    void Update()
    {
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
            if (playerHealth.DealDamage(-1.0f))
            {
                audio.Play();
            }
            currentCooldown = damageCooldown;
        }
    }
}
