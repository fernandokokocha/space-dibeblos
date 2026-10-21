using System.Collections;
using UnityEngine;

public class MobController : MonoBehaviour
{
    public GameObject mobPrefab;
    public Transform mobsContainer;
    public Transform gemsXPContainer;
    public Transform gemsUpgradeContainer;
    public Transform player;
    public GameSetup gameSetup;
    public DibeblosCamera dibeblosCamera;

    public float offset;
    public float startingMaxMobs;
    public float maxMaxMobs;
    public float batchIncrease;

    private int index = 0;
    private int currentMobs = 0;

    void Start()
    {
        StartCoroutine(SpawnMobsForever());
    }

    private IEnumerator SpawnMobsForever()
    {
        float maxMobs = startingMaxMobs;
        yield return new WaitForSeconds(offset);
        while (true)
        {
            int batch = (int)maxMobs - currentMobs;
            if (batch > 0)
            {
                maxMobs = Mathf.Clamp(maxMobs + batchIncrease, 1, maxMaxMobs);
            }
            while (batch-- > 0)
            {
                var newMob = SpawnMob(mobPrefab);
                currentMobs++;
                newMob.SetOnDeath(DecrementCurrentMobs);
            }
            yield return new WaitForSeconds(1);
        }
    }
    private void DecrementCurrentMobs()
    {
        currentMobs--;
    }
    Mob SpawnMob(GameObject prefab)
    {
        int myIndex = index++;
        Vector3 offCamera = dibeblosCamera.GetOffCameraPoint();
        Quaternion rotation = Quaternion.identity;
        var newMob = Instantiate(prefab, offCamera, rotation, mobsContainer);
        Mob mob = newMob.GetComponent<Mob>();
        newMob.name = mob.definition ? $"{mob.definition.displayName} {myIndex}" : $"Mob {myIndex}";
        mob.player = player;
        mob.gemsXPContainer = gemsXPContainer;
        mob.gemsUpgradeContainer = gemsUpgradeContainer;
        mob.dibeblosCamera = dibeblosCamera;
        return mob;
    }
}
