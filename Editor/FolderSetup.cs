using System.IO;
using UnityEditor;
using UnityEngine;

namespace NicoRueda.Tools.Editor
{
    /// <summary>
    /// Creates standard project folder structures inside Assets/.
    /// </summary>
    public static class FolderSetup
    {
        public static void CreateDirectories(string root, params string[] directories)
        {
            foreach (string dir in directories)
            {
                string fullPath = Path.Combine(Application.dataPath, root, dir);
                Directory.CreateDirectory(fullPath);
            }
            AssetDatabase.Refresh();
        }
    }
}
