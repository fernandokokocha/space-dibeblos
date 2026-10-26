using System;
using NUnit.Framework;
using UnityEngine;

public class RunSubmissionTests
{
    [SetUp]
    public void SetUp()
    {
        PlayerPrefs.DeleteKey(RunSubmissionQueue.PlayerPrefsKey);
    }

    [TearDown]
    public void TearDown()
    {
        PlayerPrefs.DeleteKey(RunSubmissionQueue.PlayerPrefsKey);
    }

    [Test]
    public void FailedSend_RemainsQueuedAndIsFirstOnNextAttempt()
    {
        string firstId = RunSubmissionQueue.Enqueue(RunAt(1));
        RunSubmissionQueue.Item firstAttempt = RunSubmissionQueue.Peek();

        // A failed request does not acknowledge the item. A later run adds behind it.
        string secondId = RunSubmissionQueue.Enqueue(RunAt(2));
        RunSubmissionQueue.Item retry = RunSubmissionQueue.Peek();

        Assert.That(firstAttempt.id, Is.EqualTo(firstId));
        Assert.That(retry.id, Is.EqualTo(firstId));
        Assert.That(retry.json, Is.EqualTo(firstAttempt.json));
        Assert.That(secondId, Is.Not.EqualTo(firstId));
        Assert.That(RunSubmissionQueue.Count, Is.EqualTo(2));
    }

    [Test]
    public void AcceptedSend_RemovesOnlyTheAcknowledgedOldestRun()
    {
        string firstId = RunSubmissionQueue.Enqueue(RunAt(1));
        string secondId = RunSubmissionQueue.Enqueue(RunAt(2));

        Assert.That(RunSubmissionQueue.MarkSent(secondId), Is.False);
        Assert.That(RunSubmissionQueue.MarkSent(firstId), Is.True);

        Assert.That(RunSubmissionQueue.Count, Is.EqualTo(1));
        Assert.That(RunSubmissionQueue.Peek().id, Is.EqualTo(secondId));
    }

    [Test]
    public void QueuedJsonCarriesBuildCommitPlayerAndTelemetrySchemaVersions()
    {
        Run run = RunAt(3);
        RunSubmissionQueue.Enqueue(run);

        RunUploadDocument document = JsonUtility.FromJson<RunUploadDocument>(
            RunSubmissionQueue.Peek().json);

        Assert.That(document.build.version, Is.EqualTo("0.8.0-test"));
        Assert.That(document.build.commit, Is.EqualTo("0123456789abcdef"));
        Assert.That(document.playerId, Is.EqualTo("abcdef0123456789abcdef0123456789"));
        Assert.That(document.telemetry.version, Is.EqualTo(RunTelemetry.CurrentVersion));
    }

    [Test]
    public void QueuedJsonCarriesWeaponAndBothPassives()
    {
        Run run = new Run(DateTime.UtcNow, "Welder",
            new[] { Loadout.Beam, Loadout.ArmorPlate, Loadout.GlassCannon },
            4, 60, 1, false, "Blob");

        RunSubmissionQueue.Enqueue(run);
        RunUploadDocument document = JsonUtility.FromJson<RunUploadDocument>(
            RunSubmissionQueue.Peek().json);

        CollectionAssert.AreEqual(new[]
        {
            Loadout.Beam, Loadout.ArmorPlate, Loadout.GlassCannon
        }, document.items);
    }

    private static Run RunAt(int minute)
    {
        return new Run(new DateTime(2026, 10, 25, 12, minute, 0, DateTimeKind.Utc), "Druid",
            new[] { Loadout.DogLauncher }, 4, minute * 60, 1, false, "Blob", null,
            new RunTelemetry(),
            new BuildIdentity { version = "0.8.0-test", commit = "0123456789abcdef" },
            "abcdef0123456789abcdef0123456789");
    }
}
