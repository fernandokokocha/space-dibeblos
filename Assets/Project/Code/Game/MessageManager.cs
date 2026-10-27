using UnityEngine;

public class MessageManager : MonoBehaviour
{
    public PlayerMovement player;
    public GameObject messagePrefab;
    public GameObject critPrefab;
    public Canvas mainCanvas;
    void Start()
    {
        player.OnAutoAttackToggle += SpawnAutoAttackMessage;
    }
    public void SpawnAutoAttackMessage(bool newValue)
    {
        var message = Instantiate(messagePrefab, player.transform.position, Quaternion.identity, mainCanvas.transform);
        string v = newValue ? "on" : "off";
        message.GetComponent<Message>().Show($"Auto attack {v}");
    }
    public void SpawnDodgeMessage()
    {
        var message = Instantiate(messagePrefab, player.transform.position, Quaternion.identity, mainCanvas.transform);
        message.GetComponent<Message>().Show($"Dodge!");
        SoundEffectPlayer.PlayOneShot(GetComponent<AudioSource>(), SoundEffect.Dodge);
    }
    public void SpawnCritMessage(Vector3 p)
    {
        Instantiate(critPrefab, p, Quaternion.identity);
    }
    public void SpawnPlotArmorMessage()
    {
        var message = Instantiate(messagePrefab, player.transform.position, Quaternion.identity, mainCanvas.transform);
        message.GetComponent<Message>().Show("PLOT SAYS: NOT YET!");
    }
    public void SpawnHealingMessage(float amount)
    {
        var message = Instantiate(messagePrefab, player.transform.position, Quaternion.identity,
            mainCanvas.transform);
        message.GetComponent<Message>().Show($"+{amount:0.#}", new Color32(92, 225, 125, 255));
    }
}
