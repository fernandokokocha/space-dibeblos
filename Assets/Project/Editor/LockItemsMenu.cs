using UnityEditor;
using UnityEngine;

public static class LockItemsMenu
{
    private const string GameSetupPath = "Assets/Project/ScriptableObjects/GameSetupData.asset";

    [MenuItem("Space Dibeblos/Lock all items")]
    public static void LockAllItems()
    {
        GameSetup setup = AssetDatabase.LoadAssetAtPath<GameSetup>(GameSetupPath);
        if (!setup)
        {
            Debug.LogError("Could not find GameSetupData; no items were harmed.");
            return;
        }

        Undo.RecordObject(setup, "Lock all items");
        setup.LockAllItems();
        EditorUtility.SetDirty(setup);
        ProgressPersistence.SaveProgression(setup);
        AssetDatabase.SaveAssets();
        Debug.Log("All items locked except Beam, Dog Launcher, and Dibeblos's Laser.");
    }
}
