using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobEliteController : MonoBehaviour
{
    public GameObject mobPrefab;
    public Transform mobsContainer;
    public Transform gemsXPContainer;
    public Transform gemsUpgradeContainer;
    public Transform player;
    public GameSetup gameSetup;
    public DibeblosCamera dibeblosCamera;

    public float offset;
    public float minCooldown;
    public float maxCooldown;

    private int index = 0;

    void Start()
    {
        StartCoroutine(SpawnEliteMobsForever());
    }
    private IEnumerator SpawnEliteMobsForever()
    {
        yield return new WaitForSeconds(offset);
        while (true)
        {
            float r = Random.Range(minCooldown, maxCooldown);
            yield return new WaitForSeconds(r);
            SpawnMob(mobPrefab);
        }
    }
    Mob SpawnMob(GameObject prefab)
    {
        int myIndex = index++;
        Vector3 offCamera = dibeblosCamera.GetOffCameraPoint();
        Quaternion rotation = Quaternion.identity;
        var newMob = Instantiate(prefab, offCamera, rotation, mobsContainer);
        newMob.name = $"Mob {myIndex}";
        Mob mob = newMob.GetComponent<Mob>();
        mob.player = player;
        mob.gemsXPContainer = gemsXPContainer;
        mob.gemsUpgradeContainer = gemsUpgradeContainer;
        mob.dibeblosCamera = dibeblosCamera;
        mob.alwaysSpawnUpgrade = (gameSetup.upgrades == 0);
        return mob;
    }
}
