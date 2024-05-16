using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    new public AudioSource audio;
    public GameObject bulletPrefab;
    public Transform player;
    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            audio.Play();
            Vector3 mousePositionInScreen = Input.mousePosition;
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePositionInScreen.x, mousePositionInScreen.y, Camera.main.transform.position.z));

            var newBullet = Instantiate(bulletPrefab, player.position, Quaternion.identity);
            newBullet.transform.LookAt(mousePosition);

            Rigidbody2D rb = newBullet.GetComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            float speed = 150.0f;
            rb.velocity = (player.position - mousePosition).normalized * speed;
        }
    }
}
