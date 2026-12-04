using System;
using UnityEditor;
using UnityEngine;

namespace NicoRueda.Tools.Editor
{
    /// <summary>
    /// Editor menu shortcuts for rapid Unity project bootstrapping.
    /// </summary>
    public static class ToolsMenu
    {
        private const string DefaultManifestGistId = "acc5bc0017ddb5ad5d13d44dbd07f964";

        [MenuItem("Tools/Setup/Create Default Folders")]
        public static void CreateDefaultFolders()
        {
            FolderSetup.CreateDirectories("_Project", "Scripts", "Art", "Scenes", "Prefabs");
        }

        [MenuItem("Tools/Setup/Load New Manifest")]
        private static async void LoadNewManifest()
        {
            try
            {
                await PackageInstaller.ReplaceManifestFromGistAsync(DefaultManifestGistId);
                Debug.Log("[NicoRueda.Tools] Packages/manifest.json updated successfully.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[NicoRueda.Tools] Failed to load manifest from Gist: {ex.Message}");
            }
        }

        [MenuItem("Tools/Setup/Packages/New Input System")]
        private static void AddNewInputSystem() => PackageInstaller.InstallUnityPackage("inputsystem");

        [MenuItem("Tools/Setup/Packages/Post Processing")]
        private static void AddPostProcessing() => PackageInstaller.InstallUnityPackage("postprocessing");

        [MenuItem("Tools/Setup/Packages/Cinemachine")]
        private static void AddCinemachine() => PackageInstaller.InstallUnityPackage("cinemachine");
    }
}
