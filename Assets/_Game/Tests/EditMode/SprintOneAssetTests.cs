using NUnit.Framework;
using UnityEditor;
using UnityEngine.Rendering;

namespace Chameleon.Tests.EditMode
{
    public sealed class SprintOneAssetTests
    {
        [TestCase("00_Boot")]
        [TestCase("01_MainMenu")]
        [TestCase("02_PrototypeArena")]
        [TestCase("03_CamouflageLab")]
        [TestCase("04_NetworkLab")]
        public void RequiredSceneExists(string sceneName)
        {
            string path = $"Assets/_Game/Scenes/{sceneName}.unity";
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(path), path);
        }

        [Test]
        public void ArenaContainsAtLeastEightGrayboxMaterials()
        {
            string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/_Game/Art/Materials" });
            Assert.GreaterOrEqual(materialGuids.Length, 8);
        }

        [Test]
        public void UniversalRenderPipelineIsAssigned()
        {
            Assert.IsNotNull(GraphicsSettings.defaultRenderPipeline);
        }
    }
}
