using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobController : MonoBehaviour
{
    public GameObject mobPrefab;
    public Transform mobsContainer;
    public Transform gemsContainer;
    public Transform player;

    private int index = 0;
    private int myIndex;

    void Start()
    {
        float spawnCooldown = 2.5f;
        float cooldownDiff = -0.02f;
        SpawnMob();
        StartCoroutine(SpawnMobsForever(spawnCooldown, cooldownDiff));
    }

    private IEnumerator SpawnMobsForever(float spawnCooldown, float cooldownDiff)
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnCooldown);
            spawnCooldown = Mathf.Clamp(spawnCooldown + cooldownDiff, 0.1f, spawnCooldown);
            SpawnMob();
            Debug.Log(spawnCooldown);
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
        // Equation for circle: r^2 = x^2 + y^2
        float r = 1.5f;
        float x = Random.Range(-r, r);
        float y = Mathf.Sqrt(r * r - x * x);
        if (Random.Range(0.0f, 1.0f) > 0.5f) y = -y;
        float z = -Camera.main.transform.position.z;
        return Camera.main.ViewportToWorldPoint(new Vector3(x, y, z));
    }

    public Transform GetClosestMob(float maxRange)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Mob");
        Transform tMin = null;
        float minDist = Mathf.Infinity;
        Vector3 currentPos = player.position;
        foreach (GameObject t in enemies)
        {
            float dist = Vector3.Distance(t.transform.position, currentPos);

            if (dist <= maxRange && dist < minDist)
            {
                tMin = t.transform;
                minDist = dist;
            }
        }

        return tMin;
    }
}
