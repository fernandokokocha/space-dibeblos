#if UNITY_EDITOR
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public class BuildCommitWriter : IPreprocessBuildWithReport
{
    private const string ResourceDirectory = "Assets/Project/Resources";
    private const string CommitPath = ResourceDirectory + "/BuildCommit.txt";

    static BuildCommitWriter()
    {
        WriteCommit();
    }

    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        WriteCommit();
    }

    private static void WriteCommit()
    {
        string commit = ReadGitCommit();
        if (string.IsNullOrWhiteSpace(commit))
            commit = "unknown";
        Directory.CreateDirectory(ResourceDirectory);
        if (!File.Exists(CommitPath) || File.ReadAllText(CommitPath).Trim() != commit)
        {
            File.WriteAllText(CommitPath, commit + "\n");
            AssetDatabase.ImportAsset(CommitPath, ImportAssetOptions.ForceUpdate);
        }
    }

    private static string ReadGitCommit()
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = "rev-parse HEAD",
                    WorkingDirectory = Directory.GetParent(Application.dataPath).FullName,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            process.Start();
            string output = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();
            return process.ExitCode == 0 ? output : null;
        }
        catch
        {
            return null;
        }
    }
}
#endif
