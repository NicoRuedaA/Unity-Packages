using NUnit.Framework;
using UnityCommunity.UnitySingleton;

namespace NicoRueda.Tools.Tests
{
    public class SingletonTests
    {
        private class TestPureSingleton : Singleton<TestPureSingleton>
        {
            public int InitCount { get; private set; }

            protected override void OnInitialized()
            {
                InitCount++;
            }
        }

        [Test]
        public void PureSingleton_Instance_ReturnsSameInitializedInstance()
        {
            TestPureSingleton first = TestPureSingleton.Instance;
            TestPureSingleton second = TestPureSingleton.Instance;

            Assert.IsNotNull(first);
            Assert.AreSame(first, second);
            Assert.IsTrue(first.IsInitialized);
            Assert.AreEqual(1, first.InitCount);
        }

        [Test]
        public void PureSingleton_InitializeSingleton_IsIdempotent()
        {
            TestPureSingleton instance = TestPureSingleton.Instance;
            int before = instance.InitCount;

            instance.InitializeSingleton();

            Assert.AreEqual(before, instance.InitCount);
        }
    }
}
