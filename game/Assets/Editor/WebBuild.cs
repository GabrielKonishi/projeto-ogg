using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class WebBuild
{
    public static void Run()
    {
        GameStateCheck.Run();
        var args = Environment.GetCommandLineArgs();
        int outputIndex = Array.IndexOf(args, "-oggOutputPath");
        if (outputIndex >= 0 && (outputIndex + 1 >= args.Length || args[outputIndex + 1].StartsWith("-")))
            throw new ArgumentException("-oggOutputPath requires a path.");
        string output = outputIndex < 0 ? "Builds/WebGL" : args[outputIndex + 1];
        var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, output,
            BuildTarget.WebGL, BuildOptions.Development);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"WebGL build failed with {report.summary.totalErrors} errors.");
    }
}
