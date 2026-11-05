using System;
using UnityEditor;
using UnityEngine;

public static class UnlockEverythingMenu
{
    private const string UnlockPath = "Space Dibeblos/Unlock everything";
    private const string LockPath = "Space Dibeblos/Lock everything";

    [MenuItem(UnlockPath)]
    public static void UnlockEverything()
    {
        EditSave(setup => setup.UnlockEverything());
        Debug.Log($"Everything unlocked: all heroes, all items, {GameSetup.UnlockEverythingUpgrades} upgrades.");
    }

    [MenuItem(LockPath)]
    public static void LockEverything()
    {
        EditSave(setup => setup.LockEverything());
        Debug.Log("Everything locked: starting heroes and items, no upgrades, no levels, no boss kills.");
    }

    [MenuItem(UnlockPath, true)]
    [MenuItem(LockPath, true)]
    private static bool NotPlaying() => !EditorApplication.isPlaying;

    private static void EditSave(Action<GameSetup> change)
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameHistory history = ScriptableObject.CreateInstance<GameHistory>();
        ProgressPersistence.Load(setup, history);
        change(setup);
        ProgressPersistence.SaveProgression(setup);
        UnityEngine.Object.DestroyImmediate(setup);
        UnityEngine.Object.DestroyImmediate(history);
    }
}
