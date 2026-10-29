using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class BuildIdentity
{
    public string version;
    public string commit;
    // Reserved for the calibration-file card. Empty means that calibration does not exist yet.
    public string calibrationHash;

    public static BuildIdentity Current()
    {
        TextAsset commitAsset = Resources.Load<TextAsset>("BuildCommit");
        string commit = commitAsset ? commitAsset.text.Trim() : "editor-uncommitted";
        return new BuildIdentity
        {
            version = Application.version,
            commit = string.IsNullOrWhiteSpace(commit) ? "unknown" : commit,
            calibrationHash = string.Empty
        };
    }
}

[Serializable]
public class RunUploadDocument
{
    public string ended;
    public string klass;
    public List<string> items;
    public int level;
    public int secondsSurvived;
    public int upgradesGathered;
    public bool success;
    public string killedBy;
    public List<string> newUnlocks;
    public RunTelemetry telemetry;
    public BuildIdentity build;
    public string playerId;
    public int heroLevel;
    public int weaponLevel;

    public static RunUploadDocument From(Run run)
    {
        return new RunUploadDocument
        {
            ended = run.ended.ToUniversalTime().ToString("O"),
            klass = run.klass,
            items = run.items == null ? new List<string>() : new List<string>(run.items),
            level = run.level,
            secondsSurvived = run.secondsSurvived,
            upgradesGathered = run.upgradesGathered,
            success = run.success,
            killedBy = run.killedBy,
            newUnlocks = run.newUnlocks == null
                ? new List<string>()
                : new List<string>(run.newUnlocks),
            telemetry = run.telemetry ?? new RunTelemetry(),
            build = run.build ?? BuildIdentity.Current(),
            playerId = run.playerId,
            heroLevel = run.heroLevel,
            weaponLevel = run.weaponLevel
        };
    }
}

public static class RunSubmissionConfig
{
    // This header is intentionally a shared client key, not a personal credential. Keep the
    // endpoint and key together so local-server testing needs only this one file changed.
    public const string Endpoint = "https://dibeblos.mikrus.dev/runs";
    public const string ApiKeyHeader = "X-Dibeblos-Key";
    public const string ApiKey = "dibeblos-friends-7a3f4c9e1d826b50";
}

public static class RunSubmissionQueue
{
    public const string PlayerPrefsKey = "space-dibeblos.pending-runs";

    [Serializable]
    public class Item
    {
        public string id;
        public string json;
    }

    [Serializable]
    private class QueueData
    {
        public List<Item> items = new List<Item>();
    }

    public static string Enqueue(Run run)
    {
        QueueData queue = Load();
        Item item = new Item
        {
            id = Guid.NewGuid().ToString("N"),
            json = JsonUtility.ToJson(RunUploadDocument.From(run))
        };
        queue.items.Add(item);
        Save(queue);
        return item.id;
    }

    public static Item Peek()
    {
        QueueData queue = Load();
        return queue.items.Count == 0 ? null : queue.items[0];
    }

    public static bool MarkSent(string id)
    {
        QueueData queue = Load();
        if (queue.items.Count == 0 || queue.items[0].id != id)
            return false;
        queue.items.RemoveAt(0);
        Save(queue);
        return true;
    }

    public static int Count => Load().items.Count;

    private static QueueData Load()
    {
        string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return new QueueData();
        try
        {
            QueueData queue = JsonUtility.FromJson<QueueData>(json);
            if (queue == null || queue.items == null)
                return new QueueData();
            queue.items.RemoveAll(item => item == null ||
                string.IsNullOrWhiteSpace(item.id) || string.IsNullOrWhiteSpace(item.json));
            return queue;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not read the run submission queue: {exception.Message}");
            return new QueueData();
        }
    }

    private static void Save(QueueData queue)
    {
        PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(queue));
        PlayerPrefs.Save();
    }
}

public static class RunSubmission
{
    public static void SendQueued(MonoBehaviour host, string notifyWhenSentId, Action onSent)
    {
        if (host)
            host.StartCoroutine(SendAll(notifyWhenSentId, onSent));
    }

    private static IEnumerator SendAll(string notifyWhenSentId, Action onSent)
    {
        while (true)
        {
            RunSubmissionQueue.Item item = RunSubmissionQueue.Peek();
            if (item == null)
                yield break;

            byte[] body = Encoding.UTF8.GetBytes(item.json);
            using (UnityWebRequest request = new UnityWebRequest(
                       RunSubmissionConfig.Endpoint, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader(RunSubmissionConfig.ApiKeyHeader,
                    RunSubmissionConfig.ApiKey);
                request.timeout = 10;
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success ||
                    request.responseCode < 200 || request.responseCode >= 300)
                {
                    Debug.LogWarning($"Dibeblos Headquarter kept the run queued: " +
                        $"HTTP {request.responseCode} {request.error}");
                    yield break;
                }
            }

            if (!RunSubmissionQueue.MarkSent(item.id))
                yield break;
            if (item.id == notifyWhenSentId)
                onSent?.Invoke();
        }
    }
}
