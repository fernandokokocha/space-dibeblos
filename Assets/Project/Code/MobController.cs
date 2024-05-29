using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class MobController : MonoBehaviour
{
    public GameObject mobPrefab;
    public Transform mobsContainer;
    public Transform gemsContainer;
    public Transform player;

    private int index = 0;
    private int myIndex;
    private int maxMobs = 200;
    private int currentMobs = 0;

    void Start()
    {
        float spawnCooldown = 2.5f;
        float cooldownDiff = -0.02f;
        SpawnMob();
        StartCoroutine(SpawnMobsForever(spawnCooldown, cooldownDiff));
        StartCoroutine(UpdateCurrentMobs(2.0f));
    }

    private IEnumerator SpawnMobsForever(float spawnCooldown, float cooldownDiff)
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnCooldown);
            spawnCooldown = Mathf.Clamp(spawnCooldown + cooldownDiff, 0.1f, spawnCooldown);
            if (currentMobs < maxMobs)
            {
                SpawnMob();
            }
        }
    }

    private IEnumerator UpdateCurrentMobs(float cooldown)
    {
        while (true)
        {
            yield return new WaitForSeconds(cooldown);
            currentMobs = GameObject.FindGameObjectsWithTag("Mob").Length;
        }
    }

    void SpawnMob()
    {
        myIndex = index++;
        Vector3 offCamera = GetOffCameraPoint();
        Quaternion rotation = Quaternion.identity;
        var newMob = Instantiate(mobPrefab, offCamera, rotation, mobsContainer);
        newMob.name = $"Mob {myIndex}";
        Mob mob = newMob.GetComponent<Mob>();
        mob.player = player;
        mob.gemsContainer = gemsContainer;
    }

    private Vector3 GetOffCameraPoint()
    {
        float x, y;
        if (Random.Range(0, 2) == 0)
        {
            x = 1.05f;
            y = Random.Range(0.5f, 1.05f);
        } else
        {
            x = Random.Range(0.5f, 1.05f);
            y = 1.05f;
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
