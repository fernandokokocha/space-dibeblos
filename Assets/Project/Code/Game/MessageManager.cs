using System.Collections;
using UnityEngine;

public class MessageManager : MonoBehaviour
{
    public PlayerMovement player;
    public GameObject messagePrefab;
    public GameObject critPrefab;
    public Canvas mainCanvas;
    private float pendingCritHealing;
    private Coroutine critHealingPopup;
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
    public void AccumulateCritHealing(float amount)
    {
        pendingCritHealing += Mathf.Max(0f, amount);
        if (critHealingPopup == null)
            critHealingPopup = StartCoroutine(ShowAccumulatedCritHealing());
    }

    private IEnumerator ShowAccumulatedCritHealing()
    {
        yield return new WaitForSeconds(Calibration.Current.perks.critHealPopupInterval);
        float rounded = RoundedHealingPopupAmount(pendingCritHealing);
        pendingCritHealing = 0f;
        critHealingPopup = null;
        if (rounded <= 0f)
            yield break;

        SpawnHealingMessage(rounded);
    }

    public static float RoundedHealingPopupAmount(float amount)
    {
        float rounded = Mathf.Round(Mathf.Max(0f, amount) * 10f) / 10f;
        return rounded >= Calibration.Current.perks.critHealPopupMinimum ? rounded : 0f;
    }

    private void SpawnHealingMessage(float amount)
    {
        var message = Instantiate(messagePrefab, player.transform.position, Quaternion.identity,
            mainCanvas.transform);
        message.GetComponent<Message>().Show($"+{amount:0.#}", new Color32(92, 225, 125, 255));
    }
}
