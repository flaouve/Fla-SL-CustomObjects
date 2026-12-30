using System.IO;
using NUnit.Framework;

namespace FlaSLCustomObjects.Tests.EditMode
{
    public class ConfigTests
    {
        [Test]
        public void CopyConstructorAndEquality_WorkAsExpected()
        {
            Config original = new Config
            {
                OpenDirectoryAfterCompiling = true,
                ExportPath = Path.Combine(Path.GetTempPath(), "mer_export_test"),
                ZipCompiledSchematics = true,
                HideUnityObjects = false
            };

            Config copy = new Config(original);

            Assert.IsTrue(original == copy);
            Assert.IsFalse(original != copy);
            Assert.IsTrue(original.HasSameSettings(copy));

            copy.ZipCompiledSchematics = false;

            Assert.IsFalse(original == copy);
            Assert.IsTrue(original != copy);
            Assert.IsFalse(original.HasSameSettings(copy));

            copy.CopyProperties(original);
            Assert.IsTrue(original == copy);

            copy.HideUnityObjects = true;
            Assert.IsFalse(original == copy);
            Assert.IsFalse(original.HasSameSettings(copy));
        }

        [Test]
        public void EqualityWithNull_IsNullSafe()
        {
            Config config = new Config();
            Config nullConfig = null;

            Assert.IsFalse(config == null);
            Assert.IsFalse(null == config);
            Assert.IsTrue(config != null);
            Assert.IsTrue(nullConfig == null);
        }
    }
}
