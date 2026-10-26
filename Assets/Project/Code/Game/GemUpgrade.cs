using UnityEngine;

public class GemUpgrade : MonoBehaviour
{
    [System.NonSerialized] public bool isBossDrop;
    private float speed = 15f;
    private Transform followObject;
    void Update()
    {
        if (followObject)
        {
            transform.position = Vector3.MoveTowards(transform.position, followObject.position, speed * Time.deltaTime);
        }
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Pull gems")
        {
            followObject = GameObject.FindWithTag("Player").transform;
        }

        if (collider.gameObject.tag == "Player")
        {
            XP xp = collider.gameObject.GetComponent<XP>();
            RunTelemetryRecorder.Active?.RecordUpgradeGemPickedUp(isBossDrop);
            xp.AddUpgrade(1);
            SoundEffectPlayer.PlayOneShot(transform.parent.GetComponent<AudioSource>(), SoundEffect.UpgradePickup);
            Destroy(gameObject);
        }
    }
}
