using UnityEngine;

public class GemXP : MonoBehaviour
{
    private float speed = 15f;
    private Transform followObject;
    public bool IsMagnetized => followObject;

    public void Magnetize(Transform player)
    {
        followObject = player;
    }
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
            Magnetize(GameObject.FindWithTag("Player").transform);
        }

        if (collider.gameObject.tag == "Player")
        {
            XP xp = collider.gameObject.GetComponent<XP>();
            RunTelemetryRecorder.Active?.RecordXpGemPickedUp();
            GreedEffects.OnGemPickedUp(collider.gameObject.GetComponent<Stats>());
            xp.Add(1);
            transform.parent.GetComponent<GemPickupAudio>().Play();
            Destroy(gameObject);
        }
    }
}
