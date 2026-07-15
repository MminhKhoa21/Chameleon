using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Chameleon.Editor
{
    public static class ChameleonBuild
    {
        private const string OutputPath = "Builds/Windows/Chameleon_Prototype_0.0.4.exe";

        [MenuItem("Chameleon/Build/Windows Prototype 0.0.4")]
        public static void BuildWindows()
        {
            ChameleonProjectBootstrap.ConfigureBuildScenes();
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath) ?? "Builds/Windows");
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = Array.ConvertAll(EditorBuildSettings.scenes, scene => scene.path),
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException(
                    $"Windows build failed with {report.summary.totalErrors} errors and {report.summary.totalWarnings} warnings.");
            }
            Debug.Log($"Windows build succeeded: {OutputPath} ({report.summary.totalSize} bytes)");
        }
    }
}
