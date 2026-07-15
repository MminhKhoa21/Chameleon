using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chameleon.Tests.PlayMode
{
    public sealed class PrototypeArenaSmokeTests : InputTestFixture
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
            yield return null;
            Assert.Greater(Camera.main.transform.position.z, -11.5f, "Camera crossed the south arena wall.");
        }

        [UnityTest]
        public IEnumerator HiderWalkRunAndJumpRespondToInputSystem()
        {
            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                InputSystem.Update();
                SceneManager.LoadScene("02_PrototypeArena");
                yield return null;
                GameObject hider = GameObject.Find("Hider");
                MonoBehaviour controller = FindController(hider);
                Assert.IsNotNull(controller);
                Assert.IsTrue(controller.enabled);
                FieldInfo moveActionField = controller.GetType().GetField(
                    "_moveAction",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(moveActionField);
                InputAction moveAction = (InputAction)moveActionField.GetValue(controller);
                Assert.IsTrue(moveAction.enabled);
                bool includesTestKeyboard = false;
                string resolvedControls = string.Empty;
                foreach (InputControl control in moveAction.controls)
                {
                    includesTestKeyboard |= control.device == keyboard;
                    resolvedControls += $"{control.path} device={control.device.deviceId}; ";
                }
                Assert.IsTrue(
                    includesTestKeyboard,
                    $"Move action did not resolve test keyboard {keyboard.deviceId}. Controls: {resolvedControls}");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
                InputSystem.Update();
                Assert.IsTrue(keyboard.wKey.isPressed);
                Assert.Greater(moveAction.ReadValue<Vector2>().y, 0.5f);
                yield return null;
                Vector3 walkStart = hider.transform.position;
                yield return HoldKeys(keyboard, 12, Key.W);
                float walkDistance = PlanarDistance(walkStart, hider.transform.position);
                PropertyInfo speedProperty = controller.GetType().GetProperty("HorizontalSpeed");
                Assert.IsNotNull(speedProperty);
                float walkSpeed = (float)speedProperty.GetValue(controller);

                Vector3 runStart = hider.transform.position;
                yield return HoldKeys(keyboard, 12, Key.W, Key.LeftShift);
                float runDistance = PlanarDistance(runStart, hider.transform.position);
                float runSpeed = (float)speedProperty.GetValue(controller);
                Assert.Greater(walkDistance, 0.05f);
                Assert.Greater(runDistance, 0.01f);
                Assert.Greater(
                    runSpeed,
                    walkSpeed * 1.5f,
                    $"Run speed {runSpeed} did not exceed walk speed {walkSpeed}.");

                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                InputSystem.Update();
                CharacterController characterController = hider.GetComponent<CharacterController>();
                for (int frame = 0; frame < 20 && !characterController.isGrounded; frame++)
                {
                    yield return null;
                }
                Assert.IsTrue(characterController.isGrounded);
                float groundedHeight = hider.transform.position.y;
                Press(keyboard.spaceKey);
                yield return null;
                Release(keyboard.spaceKey);
                FieldInfo verticalVelocityField = controller.GetType().GetField(
                    "_verticalVelocity",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(verticalVelocityField);
                Assert.Greater((float)verticalVelocityField.GetValue(controller), 0f);
                yield return null;
                yield return null;
                Assert.Greater(hider.transform.position.y, groundedHeight + 0.02f);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }

        [UnityTest]
        public IEnumerator RoleSwitchMovesPlayerAndEnablesOnlyMatchingControls()
        {
            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.Update();
            SceneManager.LoadScene("02_PrototypeArena");
            yield return null;
            yield return null;

            GameObject player = GameObject.Find("Hider");
            MonoBehaviour roles = FindBehaviour(player, "OfflineRoleController");
            MonoBehaviour hiderController = FindBehaviour(player, "HiderController");
            MonoBehaviour seekerController = FindBehaviour(player, "SeekerController");
            MonoBehaviour thirdPersonCamera = FindBehaviour(Camera.main.gameObject, "ThirdPersonOrbitCamera");
            MonoBehaviour firstPersonCamera = FindBehaviour(Camera.main.gameObject, "FirstPersonCamera");
            Assert.IsNotNull(roles);
            Assert.IsTrue(hiderController.enabled);
            Assert.IsFalse(seekerController.enabled);
            Assert.IsTrue(thirdPersonCamera.enabled);
            Assert.IsFalse(firstPersonCamera.enabled);

            Press(keyboard.rKey);
            yield return null;
            Release(keyboard.rKey);

            Transform seekerSpawn = GameObject.Find("SeekerSpawn").transform;
            Assert.Less(PlanarDistance(player.transform.position, seekerSpawn.position), 0.05f);
            Assert.IsFalse(hiderController.enabled);
            Assert.IsTrue(seekerController.enabled);
            Assert.IsFalse(thirdPersonCamera.enabled);
            Assert.IsTrue(firstPersonCamera.enabled);

            MonoBehaviour reveal = FindSceneBehaviour("RoleRevealOverlay");
            PropertyInfo isVisible = reveal.GetType().GetProperty("IsVisible");
            Assert.IsTrue((bool)isVisible.GetValue(reveal));
        }

        private static IEnumerator HoldKeys(Keyboard keyboard, int frameCount, params Key[] keys)
        {
            for (int frame = 0; frame < frameCount; frame++)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
                InputSystem.Update();
                yield return null;
            }
        }

        private static float PlanarDistance(Vector3 from, Vector3 to)
        {
            from.y = 0f;
            to.y = 0f;
            return Vector3.Distance(from, to);
        }

        private static MonoBehaviour FindController(GameObject hider)
        {
            return FindBehaviour(hider, "HiderController");
        }

        private static MonoBehaviour FindBehaviour(GameObject gameObject, string typeName)
        {
            MonoBehaviour[] behaviours = gameObject.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour.GetType().Name == typeName)
                {
                    return behaviour;
                }
            }
            return null;
        }

        private static MonoBehaviour FindSceneBehaviour(string typeName)
        {
            foreach (MonoBehaviour behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (behaviour.GetType().Name == typeName)
                {
                    return behaviour;
                }
            }
            return null;
        }

    }
}
