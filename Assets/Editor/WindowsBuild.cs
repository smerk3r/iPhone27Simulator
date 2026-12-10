using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WindowsBuild
{
    public static void Build()
    {
        string output = "Build/Windows/iPhone27Simulator.exe";
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var scene = EditorSceneManagerSetup();
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { scene },
            locationPathName = output,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Windows build failed: " + report.summary.result);
        Debug.Log("Build completed: " + output);
    }

    static string EditorSceneManagerSetup()
    {
        const string path = "Assets/Scenes/Main.unity";
        Directory.CreateDirectory("Assets/Scenes");
        var current = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
            UnityEditor.SceneManagement.NewSceneMode.Single);
        var go = new GameObject("SimulatorBootstrap");
        go.AddComponent<SimulatorBootstrap>();
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(current, path);
        return path;
    }
}
