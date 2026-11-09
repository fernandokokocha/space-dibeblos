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

    [Header("Spawn rhythm")]
    [Min(1)] public int groupSize = 1;
    [Min(0.1f)] public float spawnInterval = 1f;
    [Min(0f)] public float groupSpread;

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
            int batch = CalculateSpawnBatch(currentMobs, (int)maxMobs, groupSize);
            if (batch > 0)
            {
                maxMobs = Mathf.Clamp(maxMobs + batchIncrease, 1, maxMaxMobs);
            }
            Vector3 groupOrigin = dibeblosCamera.GetOffCameraPoint();
            int groupCount = batch;
            for (int memberIndex = 0; memberIndex < groupCount; memberIndex++)
            {
                Vector3 spawnPosition = groupOrigin + (Vector3)CalculateGroupOffset(memberIndex, groupCount, groupSpread);
                var newMob = SpawnMob(mobPrefab, spawnPosition);
                currentMobs++;
                newMob.SetOnDeath(DecrementCurrentMobs);
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public static int CalculateSpawnBatch(int currentCount, int liveCap, int requestedGroupSize)
    {
        int vacancies = Mathf.Max(0, liveCap - Mathf.Max(0, currentCount));
        return Mathf.Min(vacancies, Mathf.Max(1, requestedGroupSize));
    }

    public static Vector2 CalculateGroupOffset(int index, int count, float radius)
    {
        if (count <= 1 || radius <= 0f)
            return Vector2.zero;

        float angle = Mathf.PI * 2f * Mathf.Clamp(index, 0, count - 1) / count;
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
    }
    private void DecrementCurrentMobs()
    {
        currentMobs--;
    }
    Mob SpawnMob(GameObject prefab, Vector3 spawnPosition)
    {
        int myIndex = index++;
        Quaternion rotation = Quaternion.identity;
        var newMob = Instantiate(prefab, spawnPosition, rotation, mobsContainer);
        Mob mob = newMob.GetComponent<Mob>();
        newMob.name = mob.definition ? $"{mob.definition.displayName} {myIndex}" : $"Mob {myIndex}";
        if (mob.definition && CatalogDiscovery.MeetMob(gameSetup, mob.definition.displayName))
            ProgressPersistence.SaveProgression(gameSetup);
        mob.player = player;
        mob.gemsXPContainer = gemsXPContainer;
        mob.gemsUpgradeContainer = gemsUpgradeContainer;
        mob.dibeblosCamera = dibeblosCamera;
        return mob;
    }
}
