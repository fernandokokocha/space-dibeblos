using UnityEngine;

public class DibeblosCamera : MonoBehaviour
{
    public Transform player;
    private Vector3 offset;
    private float shakeUntil;
    private float shakeMagnitude;

    void Start()
    {
        offset = transform.position;
    }

    void Update()
    {
        Vector2 shake = Time.time < shakeUntil ? Random.insideUnitCircle * shakeMagnitude : Vector2.zero;
        transform.position = new Vector3(
            player.position.x + offset.x + shake.x,
            player.position.y + offset.y + shake.y,
            offset.z
        );
    }

    public void Shake(float duration, float magnitude)
    {
        if (Time.time >= shakeUntil)
            shakeMagnitude = 0f;
        shakeUntil = Mathf.Max(shakeUntil, Time.time + Mathf.Max(0f, duration));
        shakeMagnitude = Mathf.Max(shakeMagnitude, Mathf.Max(0f, magnitude));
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
