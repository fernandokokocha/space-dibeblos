using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SoundAuditionMenu
{
    [MenuItem("Space Dibeblos/Sound Audition")]
    public static void Open()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Sound Audition");
        Camera camera = root.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.05f, 0.04f, 0.12f);
        root.AddComponent<AudioListener>();
        SoundAudition audition = root.AddComponent<SoundAudition>();
        audition.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Project/Sound/Music/dibeblos1.mp3");
        audition.events = new[]
        {
            SoundEffect.LevelUp, SoundEffect.ShrineLevelUp, SoundEffect.ShrineAppears,
            SoundEffect.ChestPickup, SoundEffect.HeroUnlock, SoundEffect.PlayerDeath
        };
        EditorApplication.EnterPlaymode();
    }
}
