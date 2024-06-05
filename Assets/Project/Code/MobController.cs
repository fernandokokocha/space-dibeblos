using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobController : MonoBehaviour
{
    public GameObject mobPrefab;
    public GameObject mobPrefab2;
    public Transform mobsContainer;
    public Transform gemsXPContainer;
    public Transform gemsUpgradeContainer;
    public Transform player;

    private int index = 0;
    private int myIndex;
    private int maxMobs = 500;
    private int currentMobs = 0;

    void Start()
    {
        StartCoroutine(SpawnMobsForever(0f, 2.0f, -0.010f, mobPrefab, false));
        StartCoroutine(SpawnMobsForever(60.0f, 30.0f, 0f, mobPrefab2, true));
        StartCoroutine(UpdateCurrentMobs(2.0f));
    }

    private IEnumerator SpawnMobsForever(float offset, float spawnCooldown, float cooldownDiff, GameObject prefab, bool ignoreLimit)
    {
        yield return new WaitForSeconds(offset);
        while (true)
        {
            if (ignoreLimit || (currentMobs < maxMobs))
            {
                SpawnMob(prefab);
            }
            yield return new WaitForSeconds(spawnCooldown);
            spawnCooldown = Mathf.Clamp(spawnCooldown + cooldownDiff, 0.1f, spawnCooldown);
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

    void SpawnMob(GameObject prefab)
    {
        myIndex = index++;
        Vector3 offCamera = GetOffCameraPoint();
        Quaternion rotation = Quaternion.identity;
        var newMob = Instantiate(prefab, offCamera, rotation, mobsContainer);
        newMob.name = $"Mob {myIndex}";
        Mob mob = newMob.GetComponent<Mob>();
        mob.player = player;
        mob.gemsXPContainer = gemsXPContainer;
        mob.gemsUpgradeContainer = gemsUpgradeContainer;
        mob.mobController = this;
    }

    public Vector3 GetOffCameraPoint()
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
