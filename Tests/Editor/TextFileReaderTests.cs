using NUnit.Framework;
using UnityEngine;

namespace NicoRueda.Tools.Tests
{
    public class TextFileReaderTests
    {
        [Test]
        public void ParseLines_SplitsUnixAndWindowsLineEndings()
        {
            string[] result = TextFileReader.ParseLines("Line1\r\nLine2\nLine3\r\n\r\nLine4");

            Assert.AreEqual(4, result.Length);
            Assert.AreEqual("Line1", result[0]);
            Assert.AreEqual("Line2", result[1]);
            Assert.AreEqual("Line3", result[2]);
            Assert.AreEqual("Line4", result[3]);
        }

        [Test]
        public void ParseLines_EmptyOrNull_ReturnsEmptyArray()
        {
            Assert.IsEmpty(TextFileReader.ParseLines(null));
            Assert.IsEmpty(TextFileReader.ParseLines(string.Empty));
        }

        [Test]
        public void SetFile_PopulatesLinesFromTextAsset()
        {
            GameObject go = new GameObject("TextFileReaderTest");
            try
            {
                TextFileReader reader = go.AddComponent<TextFileReader>();
                TextAsset asset = new TextAsset("Alpha\nBeta\nGamma");

                reader.SetFile(asset);

                Assert.AreEqual(3, reader.Lines.Count);
                Assert.AreEqual("Beta", reader.Lines[1]);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
