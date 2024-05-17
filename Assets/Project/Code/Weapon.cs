using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public AudioSource audio;
    public GameObject bulletPrefab;
    public Transform player;
    public MobController mobController;

    private float range = 10.0f;
    private float speed = 50.0f;
    private float cooldown = 0.5f;
    private float currentCooldown = 0;

    private bool autoattack = false;
    public void Start()
    {
        player.GetComponent<PlayerMovement>().OnAutoAttackToggle += ToggleAutoAttack;
    }
    public void Update()
    {
        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
        }

        if (currentCooldown <= 0)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mousePositionInScreen = Input.mousePosition;
                Vector3 mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePositionInScreen.x, mousePositionInScreen.y, -Camera.main.transform.position.z));
                mousePosition.z = 0;

                SpawnBullet(mousePosition);
            }
            else if (autoattack)
            {
                Transform closestMob = mobController.GetClosestMob(range);
                if (closestMob) SpawnBullet(closestMob.position);
            }
        }
    }

    private void SpawnBullet(Vector3 targetPosition)
    {
        audio.Play();

        var newBullet = Instantiate(bulletPrefab, player.position, Quaternion.identity);
        Rigidbody2D rb = newBullet.GetComponent<Rigidbody2D>();
        Bullet bullet = newBullet.GetComponent<Bullet>();
        bullet.Setup(range, speed);
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.velocity = (targetPosition - player.position).normalized * speed;

        currentCooldown = cooldown;
    }

    private void ToggleAutoAttack(bool newValue)
    {
        autoattack = newValue;
    }
}
