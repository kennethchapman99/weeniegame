#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using CheddarAndCocoa.Game;

namespace CheddarAndCocoa.EditorTools
{
    /// <summary>
    /// Batch-mode Apple TV (tvOS) Xcode project export for the Arena family player. Invoked by
    /// <c>scripts/install-to-appletv.sh</c> and the menu item below. Only ArenaScene is included so
    /// a cold start lands on mission select without keyboard/mouse.
    /// </summary>
    public static class ArenaTvOSBuild
    {
        public const string DefaultOutputRelativeToProject = "../builds/tvos/CheddarAndCocoa-AppleTV";
        public static string ArenaScenePath => TvPresentation.ArenaScenePath;
        public static string ApplePersonalTeamId => TvPresentation.ApplePersonalTeamId;
        public static string TvOSBundleId => TvPresentation.TvOSBundleId;

        [MenuItem("Cheddar & Cocoa/Build Arena Apple TV (Xcode)")]
        public static void BuildAppleTvXcodeProject()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.tvOS, BuildTarget.tvOS))
            {
                throw new Exception(
                    "Unity tvOS Build Support is not installed. In Unity Hub → Installs → your Unity 6 " +
                    "editor → Add Modules → Apple TV Build Support (and iOS Build Support if prompted).");
            }

            ApplyTelevisionPlayerSettings();

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputPath = Path.GetFullPath(Path.Combine(projectRoot, DefaultOutputRelativeToProject));
            if (Directory.Exists(outputPath))
                Directory.Delete(outputPath, recursive: true);
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ArenaScenePath },
                locationPathName = outputPath,
                target = BuildTarget.tvOS,
                options = BuildOptions.CompressWithLz4HC
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Debug.Log($"Apple TV build result: {summary.result}; output: {outputPath}; size: {summary.totalSize} bytes");

            if (summary.result != BuildResult.Succeeded)
                throw new Exception($"Apple TV build failed with result {summary.result}. See Unity log for details.");
        }

        /// <summary>
        /// Free Personal Team signing defaults. No Game Center / push / iCloud entitlements — those
        /// need a paid Apple Developer Program seat.
        /// </summary>
        public static void ApplyTelevisionPlayerSettings()
        {
            PlayerSettings.productName = "Cheddar and Cocoa";
            PlayerSettings.companyName = "Kenneth Chapman";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.tvOS.targetOSVersionString = "15.0";
            PlayerSettings.tvOS.sdkVersion = tvOSSdkVersion.Device;
            // Allow the Siri Remote as a basic controller; MFi/Xbox/PS pads still work.
            PlayerSettings.tvOS.requireExtendedGameController = false;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.tvOS, TvOSBundleId);
            PlayerSettings.iOS.appleDeveloperTeamID = ApplePersonalTeamId;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
        }
    }
}
#endif
