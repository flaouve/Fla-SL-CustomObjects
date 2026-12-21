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
                ZipCompiledSchematics = true
            };

            Config copy = new Config(original);

            Assert.IsTrue(original == copy);
            Assert.IsFalse(original != copy);

            copy.ZipCompiledSchematics = false;

            Assert.IsFalse(original == copy);
            Assert.IsTrue(original != copy);

            copy.CopyProperties(original);
            Assert.IsTrue(original == copy);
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
