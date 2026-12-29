using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds one APK per CPU architecture. Used by the GitHub Actions workflow and the Build menu.
/// Command line: -executeMethod AndroidBuild.BuildFromCommandLine -arch armv7|arm64 -customBuildPath path/to/game.apk
/// </summary>
public static class AndroidBuild
{
    [MenuItem("Build/Android/ARMv7 APK")]
    private static void BuildArmv7() => Build("armv7", "Builds/BlockAdventure-armv7.apk");

    [MenuItem("Build/Android/ARM64 APK")]
    private static void BuildArm64() => Build("arm64", "Builds/BlockAdventure-arm64.apk");

    public static void BuildFromCommandLine()
    {
        bool succeeded = Build(GetArgument("-arch"), GetArgument("-customBuildPath"));
        EditorApplication.Exit(succeeded ? 0 : 1);
    }

    private static bool Build(string arch, string outputPath)
    {
        AndroidArchitecture target = arch switch
        {
            "armv7" => AndroidArchitecture.ARMv7,
            "arm64" => AndroidArchitecture.ARM64,
            _ => throw new ArgumentException($"Unknown architecture '{arch}'. Use armv7 or arm64.")
        };

        AndroidArchitecture previousTarget = PlayerSettings.Android.targetArchitectures;
        ScriptingImplementation previousBackend = PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android);

        try
        {
            // ARM64 needs IL2CPP, so both APKs use it and behave the same.
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = target;
            EditorUserBuildSettings.buildAppBundle = false;

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath)));

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = outputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android
            });

            Debug.Log($"[AndroidBuild] {arch}: {report.summary.result}, {report.summary.totalErrors} errors, {outputPath}");
            return report.summary.result == BuildResult.Succeeded;
        }
        finally
        {
            // Leave the project settings as they were.
            PlayerSettings.Android.targetArchitectures = previousTarget;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, previousBackend);
        }
    }

    private static string GetArgument(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, name);

        if (index < 0 || index + 1 >= args.Length)
        {
            throw new ArgumentException($"Missing command line argument {name}.");
        }

        return args[index + 1];
    }
}
