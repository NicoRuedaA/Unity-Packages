using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEditor.PackageManager;
using UnityEngine;

namespace NicoRueda.Tools.Editor
{
    /// <summary>
    /// Utilities for syncing Packages/manifest.json from a GitHub Gist and installing UPM packages.
    /// </summary>
    public static class PackageInstaller
    {
        private static readonly HttpClient SharedHttpClient = new HttpClient();

        public static string GetGistUrl(string gistId, string user = "NicoRuedaA") =>
            $"https://gist.githubusercontent.com/{user}/{gistId}/raw";

        public static async Task<string> FetchContentsAsync(string url)
        {
            using HttpResponseMessage response = await SharedHttpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public static async Task ReplaceManifestFromGistAsync(string gistId, string user = "NicoRuedaA")
        {
            string url = GetGistUrl(gistId, user);
            string contents = await FetchContentsAsync(url);
            ReplaceManifestFile(contents);
        }

        public static void ReplaceManifestFile(string contents)
        {
            string manifestPath = Path.Combine(Application.dataPath, "../Packages/manifest.json");
            File.WriteAllText(manifestPath, contents);
            Client.Resolve();
        }

        public static void InstallUnityPackage(string packageName) =>
            Client.Add($"com.unity.{packageName}");
    }
}
