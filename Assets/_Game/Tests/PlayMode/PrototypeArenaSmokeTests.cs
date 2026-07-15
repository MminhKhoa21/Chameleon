using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chameleon.Tests.PlayMode
{
    public sealed class PrototypeArenaSmokeTests
    {
        [UnityTest]
        public IEnumerator ArenaLoadsWithControllableHiderAndCamera()
        {
            SceneManager.LoadScene("02_PrototypeArena");
            yield return null;

            GameObject hider = GameObject.Find("Hider");
            Assert.IsNotNull(hider);
            Assert.IsNotNull(hider.GetComponent<CharacterController>());
            Assert.IsNotNull(Camera.main);
            Assert.GreaterOrEqual(Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None).Length, 20);
        }
    }
}
