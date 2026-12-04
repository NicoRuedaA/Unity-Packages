using System;
using System.Collections.Generic;
using UnityEngine;

namespace NicoRueda.Tools
{
    /// <summary>
    /// Lightweight component that parses a Unity <see cref="TextAsset"/> into individual lines
    /// both at edit-time (via <see cref="OnValidate"/>) and at runtime.
    /// </summary>
    public class TextFileReader : MonoBehaviour
    {
        private static readonly string[] LineSeparators = { "\r\n", "\n", "\r" };

        [Header("Dependencies")]
        [SerializeField] private TextAsset file;

        [Header("Parsed Output")]
        [SerializeField] private string[] lines = Array.Empty<string>();

        /// <summary>
        /// Read-only list of non-empty lines parsed from the assigned <see cref="TextAsset"/>.
        /// </summary>
        public IReadOnlyList<string> Lines => lines ?? Array.Empty<string>();

        private void OnValidate()
        {
            lines = ParseLines(file != null ? file.text : null);
        }

        /// <summary>
        /// Assigns a new <see cref="TextAsset"/> and parses its contents immediately.
        /// </summary>
        public void SetFile(TextAsset textAsset)
        {
            file = textAsset;
            lines = ParseLines(file != null ? file.text : null);
        }

        /// <summary>
        /// Splits raw text into non-empty lines across Windows, macOS, and Linux line endings.
        /// </summary>
        public static string[] ParseLines(string rawText)
        {
            if (string.IsNullOrEmpty(rawText))
            {
                return Array.Empty<string>();
            }

            return rawText.Split(LineSeparators, StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
