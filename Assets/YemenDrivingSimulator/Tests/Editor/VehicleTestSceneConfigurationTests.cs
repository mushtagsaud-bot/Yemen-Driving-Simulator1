using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YemenDrivingSimulator.Prototype;

namespace YemenDrivingSimulator.Tests
{
    public sealed class VehicleTestSceneConfigurationTests
    {
        private const string ScenePath = "Assets/YemenDrivingSimulator/Scenes/VehicleTestScene.unity";

        [Test]
        public void TestSceneIsEnabledInBuildSettingsAndContainsBootstrap()
        {
            bool includedInBuild = EditorBuildSettings.scenes.Any(
                scene => scene.enabled && scene.path == ScenePath);
            Assert.That(includedInBuild, Is.True, "VehicleTestScene must be included in build settings.");

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                bool hasBootstrap = scene.GetRootGameObjects().Any(
                    root => root.GetComponent<VehicleTestSceneBootstrapper>() != null);
                Assert.That(hasBootstrap, Is.True, "VehicleTestScene must contain its runtime setup component.");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
