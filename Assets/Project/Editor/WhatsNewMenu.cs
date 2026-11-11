using UnityEditor;
using UnityEngine;

public static class WhatsNewMenu
{
    [MenuItem("Space Dibeblos/Show What's new again")]
    public static void ShowAgain()
    {
        PlayerPrefs.DeleteKey(WhatsNew.SeenVersionKey);
        PlayerPrefs.Save();
        Debug.Log("What's new will open the next time the Menu scene starts.");
    }
}
