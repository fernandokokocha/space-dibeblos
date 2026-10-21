using System.Collections;
using UnityEngine;

public class MobEliteController : MonoBehaviour
{
    public GameObject mobPrefab;
    public GameObject bossPrefab;
    public GameObject healthBarBossPrefab;
    public Transform mobsContainer;
    public Transform gemsXPContainer;
    public Transform gemsUpgradeContainer;
    public Transform player;
    public GameSetup gameSetup;
    public DibeblosCamera dibeblosCamera;
    public GameManager gameManager;
    public AudioSource mainAudioSource;
    public Canvas ui;

    public float offset;
    public float minCooldown;
    public float maxCooldown;
    public float bossOffset;

    private int index = 0;

    void Start()
    {
        StartCoroutine(SpawnEliteMobsForever());
        StartCoroutine(SpawnBoss());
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
    private IEnumerator SpawnBoss()
    {
        yield return new WaitForSeconds(bossOffset);
        mainAudioSource.Stop();
        Mob boss = SpawnMob(bossPrefab);
        boss.SetOnDeath(gameManager.WinGame);

        // replace regular healthbar with big UI health bar
        // create a new bar
        var hb = Instantiate(healthBarBossPrefab, new Vector3(0, 0, 0), Quaternion.identity, ui.transform);
        hb.GetComponent<HealthBarBoss>().Setup(boss.myHealth);
        // change bar's position based on experiments in editor
        hb.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -70);
        Vector3 oldPosition = hb.GetComponent<RectTransform>().localPosition;
        hb.GetComponent<RectTransform>().localPosition = new Vector3(oldPosition.x, oldPosition.y, 0);
        hb.GetComponent<RectTransform>().localScale = new Vector3(40, 40, 1);
        // remove the old bar
        boss.myHealth.GetComponent<HealthBar>().enabled = false;
        Destroy(boss.myHealth.transform.GetChild(0).gameObject);
        Destroy(boss.myHealth.transform.GetChild(1).gameObject);
    }
    Mob SpawnMob(GameObject prefab)
    {
        int myIndex = index++;
        Vector3 offCamera = dibeblosCamera.GetOffCameraPoint();
        Quaternion rotation = Quaternion.identity;
        var newMob = Instantiate(prefab, offCamera, rotation, mobsContainer);
        Mob mob = newMob.GetComponent<Mob>();
        newMob.name = mob.definition ? $"{mob.definition.displayName} {myIndex}" : $"Elite {myIndex}";
        mob.player = player;
        mob.gemsXPContainer = gemsXPContainer;
        mob.gemsUpgradeContainer = gemsUpgradeContainer;
        mob.dibeblosCamera = dibeblosCamera;
        mob.alwaysSpawnUpgrade = (gameSetup.upgrades == 0);
        return mob;
    }
}
