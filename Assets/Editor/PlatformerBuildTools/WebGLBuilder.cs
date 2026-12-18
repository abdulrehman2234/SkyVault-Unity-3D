using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace StylizedPlatformer.EditorTools
{
    /// <summary>
    /// One-click WebGL build used for GitHub Pages and itch.io.
    /// Menu: SkyVault > Build WebGL.
    /// CLI:   Unity.exe -batchmode -quit -projectPath . -buildTarget WebGL
    ///                 -executeMethod StylizedPlatformer.EditorTools.WebGLBuilder.BuildWebGL
    /// </summary>
    public static class WebGLBuilder
    {
        public const string OutputDir = "Builds/WebGL";
        public const string TemplateName = "SkyVault";

        [MenuItem("SkyVault/Build WebGL")]
        public static void BuildWebGL()
        {
            ConfigureWebSettings();

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                throw new InvalidOperationException(
                    "WebGL Build Support is not installed for this Unity Editor. " +
                    "In Unity Hub: Installs > 6000.3.26f1 > Add modules > WebGL Build Support.");
            }

            var scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled && File.Exists(s.path))
                .Select(s => s.path)
                .ToArray();
            if (scenes.Length == 0)
                throw new InvalidOperationException("No enabled scenes found in EditorBuildSettings.");

            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            string outputPath = Path.GetFullPath(Path.Combine(projectRoot, OutputDir));
            // Remove stale hashed files from earlier builds so the deployed folder is clean.
            if (Directory.Exists(outputPath)) Directory.Delete(outputPath, true);
            Directory.CreateDirectory(outputPath);

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            Debug.Log($"[SkyVault] Starting WebGL build -> {outputPath} ({scenes.Length} scenes)");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result != BuildResult.Succeeded)
            {
                throw new Exception(
                    $"WebGL build failed: {summary.result} ({summary.totalErrors} errors, {summary.totalWarnings} warnings). " +
                    $"See the Editor log for details.");
            }

            double megabytes = summary.totalSize / (1024.0 * 1024.0);
            Debug.Log($"[SkyVault] WebGL build succeeded: {summary.totalSize} bytes ({megabytes:F1} MB) " +
                      $"in {summary.totalTime.TotalSeconds:F0}s, {summary.totalErrors} errors, {summary.totalWarnings} warnings.");
        }

        /// <summary>Batch-mode entry point: logs failures and exits non-zero.</summary>
        public static void BuildWebGLBatch()
        {
            try
            {
                BuildWebGL();
            }
            catch (Exception e)
            {
                Debug.LogError("[SkyVault] " + e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        public static void ConfigureWebSettings()
        {
            // Keep all web settings in one place and write them through the typed API.
            PlayerSettings.productName = "SkyVault";
            PlayerSettings.companyName = "SkyVault";

            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;
            PlayerSettings.runInBackground = true;

            // Brotli + JS decompression fallback works on hosts without custom response headers
            // (GitHub Pages and itch.io both serve the files as static assets).
            // Use the typed API here: setting the serialized enum by index was not reliable.
            string templateDir = Path.Combine(Application.dataPath, "WebGLTemplates", TemplateName);
            string template = Directory.Exists(templateDir) ? "PROJECT:" + TemplateName : "APPLICATION:Default";
            PlayerSettings.WebGL.template = template;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.nameFilesAsHashes = false;
            PlayerSettings.WebGL.threadsSupport = false; // threads need COOP/COEP headers; keep off
            PlayerSettings.WebGL.powerPreference = WebGLPowerPreference.HighPerformance;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;

            AssetDatabase.SaveAssets();
            Debug.Log($"[SkyVault] Web player settings applied (template={PlayerSettings.WebGL.template}, " +
                      $"compression={PlayerSettings.WebGL.compressionFormat}, fallback={PlayerSettings.WebGL.decompressionFallback}, " +
                      $"threads={PlayerSettings.WebGL.threadsSupport}).");
        }
    }
}
