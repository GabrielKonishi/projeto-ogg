using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class WebBuild
{
    public static void Run()
    {
        GameStateCheck.Run();
        var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "Builds/WebGL",
            BuildTarget.WebGL, BuildOptions.Development);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"WebGL build failed with {report.summary.totalErrors} errors.");
    }
}
