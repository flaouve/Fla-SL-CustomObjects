using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace FlaSLCustomObjects.Tests.EditMode.Blocks
{
    public class TextComponentTests : BlockTestBase
    {
        [Test]
        public void CompileAndDecompile_WrapsAndParsesRichTextTags()
        {
            GameObject sourceGo = Track(SchematicBlock.Create<GameObject>("Assets/Resources/Blocks/Text.prefab"));
            sourceGo.transform.SetParent(ParentObject.transform);
            TMP_Text tmp = sourceGo.GetComponent<TMP_Text>();
            tmp.text = "Hello MER";
            tmp.fontSize = 14f;
            tmp.color = new Color(1f, 0f, 0f, 1f);
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.rectTransform.sizeDelta = new Vector2(12f, 4f);

            TextComponent source = sourceGo.GetComponent<TextComponent>();
            SchematicBlockData data = new SchematicBlockData();
            source.Compile(data);

            string compiledText = data.Properties["Text"].ToString();
            StringAssert.Contains("<align=left>", compiledText);
            StringAssert.Contains("<color=#FF0000FF>", compiledText);
            StringAssert.Contains("<size=14>", compiledText);
            StringAssert.Contains("Hello MER", compiledText);

            GameObject decompiledGo = null;
            source.Decompile(ref decompiledGo, RoundTripJson(data), ParentObject.transform);
            Track(decompiledGo);

            TMP_Text restored = decompiledGo.GetComponent<TMP_Text>();
            Assert.AreEqual("Hello MER", restored.text);
            Assert.AreEqual(14f, restored.fontSize, 0.01f);
            Assert.AreEqual(TextAlignmentOptions.Left, restored.alignment);
            Assert.AreEqual(new Vector2(12f, 4f), restored.rectTransform.sizeDelta);
        }
    }
}
