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
        Vector3 position = Vector3.zero;
        Quaternion rotation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);
        var newMob = GameObject.Instantiate(mobPrefab, position, rotation, mobsContainer);
        newMob.name = $"Mob {myIndex}";
        Mob mob = newMob.GetComponent<Mob>();
        mob.player = player;
    }
}
