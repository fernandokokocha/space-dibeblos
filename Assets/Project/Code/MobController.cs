using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobController : MonoBehaviour
{
    public GameObject mobPrefab;
    public Transform mobsContainer;
    public Transform player;

    private int index = 0;
    private int myIndex;

    void Start()
    {
        float initialSpawn = 1.0f;
        float subsequentSpawns = 2.0f;
        InvokeRepeating("SpawnMob", initialSpawn, subsequentSpawns);
    }

    void SpawnMob()
    {
        myIndex = index++;
        Vector3 offCamera = GetOffCameraPoint();
        Quaternion rotation = Quaternion.identity;
        var newMob = GameObject.Instantiate(mobPrefab, offCamera, rotation, mobsContainer);
        newMob.name = $"Mob {myIndex}";
        Mob mob = newMob.GetComponent<Mob>();
        mob.player = player;
    }

    private Vector3 GetOffCameraPoint()
    {
        // Equasion for circle: r^2 = x^2 + y^2
        float r = 1.5f;
        float x = Random.Range(-r, r);
        float y = Mathf.Sqrt(r * r - x * x);
        float z = -Camera.main.transform.position.z;
        return Camera.main.ViewportToWorldPoint(new Vector3(x, y, z));
    }
}
