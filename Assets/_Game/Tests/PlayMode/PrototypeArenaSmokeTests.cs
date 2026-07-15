using System.Collections;
using System.Collections.Generic;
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
                AdvanceMatchToHiding();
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
        public IEnumerator HiderMovementFollowsOrbitCameraHeading()
        {
            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                InputSystem.Update();
                SceneManager.LoadScene("02_PrototypeArena");
                yield return null;
                AdvanceMatchToHiding();

                GameObject hider = GameObject.Find("Hider");
                MonoBehaviour orbit = FindBehaviour(Camera.main.gameObject, "ThirdPersonOrbitCamera");
                FieldInfo yawField = orbit.GetType().GetField(
                    "_yaw",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(yawField);
                yawField.SetValue(orbit, 90f);
                yield return null;
                Assert.Greater(Camera.main.transform.forward.x, 0.8f);

                Vector3 start = hider.transform.position;
                yield return HoldKeys(keyboard, 12, Key.W);
                Vector3 movement = hider.transform.position - start;
                movement.y = 0f;
                Assert.Greater(movement.x, 0.05f);
                Assert.Greater(
                    Mathf.Abs(movement.x),
                    Mathf.Abs(movement.z) * 2f,
                    $"Expected camera-relative +X movement, received {movement}.");
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }

        [UnityTest]
        public IEnumerator LobbyRoleAndCameraSwitchesKeepOpponentVisibleAndMovementLocked()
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
            GameObject offlineHiderTarget = FindSceneGameObject("OfflineHiderTarget");
            Assert.IsNotNull(roles);
            Assert.IsNotNull(offlineHiderTarget);
            Assert.IsFalse(offlineHiderTarget.activeSelf);
            Assert.IsFalse(hiderController.enabled);
            Assert.IsFalse(seekerController.enabled);
            Assert.IsTrue(thirdPersonCamera.enabled);
            Assert.IsFalse(firstPersonCamera.enabled);

            Press(keyboard.vKey);
            yield return null;
            Release(keyboard.vKey);
            Assert.IsFalse(thirdPersonCamera.enabled);
            Assert.IsTrue(firstPersonCamera.enabled);
            Assert.IsFalse((bool)hiderController.GetType().GetField(
                "_faceMovement",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(hiderController));

            Press(keyboard.vKey);
            yield return null;
            Release(keyboard.vKey);
            Assert.IsTrue(thirdPersonCamera.enabled);
            Assert.IsFalse(firstPersonCamera.enabled);
            yield return null;

            Press(keyboard.rKey);
            yield return null;
            Release(keyboard.rKey);

            Transform seekerSpawn = GameObject.Find("SeekerSpawn").transform;
            Assert.Less(PlanarDistance(player.transform.position, seekerSpawn.position), 0.05f);
            Assert.IsFalse(hiderController.enabled);
            Assert.IsFalse(seekerController.enabled);
            Assert.IsFalse(thirdPersonCamera.enabled);
            Assert.IsTrue(firstPersonCamera.enabled);
            Assert.IsTrue(offlineHiderTarget.activeSelf);
            Renderer targetRenderer = offlineHiderTarget.GetComponent<Renderer>();
            Assert.IsTrue(targetRenderer.enabled);
            Assert.IsTrue(Physics.Linecast(
                Camera.main.transform.position,
                targetRenderer.bounds.center,
                out RaycastHit visibilityHit));
            Assert.AreEqual(offlineHiderTarget, visibilityHit.collider.gameObject);
            yield return null;

            Press(keyboard.vKey);
            yield return null;
            Release(keyboard.vKey);
            Assert.IsTrue(thirdPersonCamera.enabled);
            Assert.IsFalse(firstPersonCamera.enabled);
            Assert.IsTrue((bool)seekerController.GetType().GetField(
                "_faceMovement",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(seekerController));

            MonoBehaviour reveal = FindSceneBehaviour("RoleRevealOverlay");
            PropertyInfo isVisible = reveal.GetType().GetProperty("IsVisible");
            Assert.IsTrue((bool)isVisible.GetValue(reveal));
        }

        [Test]
        public void MatchStateMachineCompletesTenRoundsWithoutStateLeak()
        {
            System.Type stateMachineType = System.Type.GetType(
                "Chameleon.Gameplay.Match.OfflineMatchStateMachine, Assembly-CSharp");
            Assert.IsNotNull(stateMachineType);
            object stateMachine = System.Activator.CreateInstance(
                stateMachineType,
                new object[] { 0.01f, 0.01f, 0.01f, 0.01f });
            MethodInfo startRound = stateMachineType.GetMethod("StartRound");
            MethodInfo tick = stateMachineType.GetMethod("Tick");
            PropertyInfo phase = stateMachineType.GetProperty("Phase");
            PropertyInfo winner = stateMachineType.GetProperty("Winner");
            PropertyInfo roundNumber = stateMachineType.GetProperty("RoundNumber");

            for (int round = 1; round <= 10; round++)
            {
                Assert.IsTrue((bool)startRound.Invoke(stateMachine, null));
                tick.Invoke(stateMachine, new object[] { 1f });
                Assert.AreEqual("Rematch", phase.GetValue(stateMachine).ToString());
                Assert.AreEqual("Hider", winner.GetValue(stateMachine).ToString());
                Assert.AreEqual(round, (int)roundNumber.GetValue(stateMachine));
            }
        }

        [UnityTest]
        public IEnumerator MatchPhasesApplyMovementRulesAndWinner()
        {
            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.Update();
            SceneManager.LoadScene("02_PrototypeArena");
            yield return null;
            yield return null;

            GameObject player = GameObject.Find("Hider");
            MonoBehaviour hiderController = FindBehaviour(player, "HiderController");
            MonoBehaviour match = FindSceneBehaviour("OfflineMatchController");
            Assert.IsFalse(hiderController.enabled, "Movement must be locked in Lobby.");

            Press(keyboard.enterKey);
            yield return null;
            Release(keyboard.enterKey);
            PropertyInfo phase = match.GetType().GetProperty("Phase");
            Assert.AreEqual("RoleReveal", phase.GetValue(match).ToString());
            Assert.IsFalse(hiderController.enabled, "Movement must be locked during RoleReveal.");

            FieldInfo stateMachineField = match.GetType().GetField(
                "_stateMachine",
                BindingFlags.Instance | BindingFlags.NonPublic);
            object stateMachine = stateMachineField.GetValue(match);
            stateMachine.GetType().GetMethod("Tick").Invoke(stateMachine, new object[] { 2.1f });
            Assert.AreEqual("Hiding", phase.GetValue(match).ToString());
            Assert.IsTrue(hiderController.enabled, "Hider must move during Hiding.");

            MethodInfo completeRound = match.GetType().GetMethod("CompleteRound");
            System.Type roleType = completeRound.GetParameters()[0].ParameterType;
            completeRound.Invoke(match, new[] { System.Enum.Parse(roleType, "Seeker") });
            Assert.AreEqual("PostMatch", phase.GetValue(match).ToString());
            Assert.IsFalse(hiderController.enabled, "Movement must be locked after the match.");

            stateMachine.GetType().GetMethod("Tick").Invoke(stateMachine, new object[] { 3.1f });
            Assert.AreEqual("Rematch", phase.GetValue(match).ToString());
            Assert.IsFalse(hiderController.enabled, "Movement stays locked while awaiting rematch.");
        }

        [UnityTest]
        public IEnumerator ArenaSurfacesExposeEightStableMaterialIds()
        {
            SceneManager.LoadScene("02_PrototypeArena");
            yield return null;

            Dictionary<ushort, string> materialById = new Dictionary<ushort, string>();
            Dictionary<ushort, Color> colorById = new Dictionary<ushort, Color>();
            int surfaceCount = 0;
            foreach (MonoBehaviour behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (behaviour.GetType().Name != "CamouflageSurface")
                {
                    continue;
                }

                surfaceCount++;
                ushort surfaceId = (ushort)behaviour.GetType().GetProperty("SurfaceId").GetValue(behaviour);
                Color baseColor = (Color)behaviour.GetType().GetProperty("BaseColor").GetValue(behaviour);
                string materialName = behaviour.GetComponent<Renderer>().sharedMaterial.name;
                Assert.That(surfaceId, Is.InRange((ushort)1, (ushort)8));

                if (materialById.TryGetValue(surfaceId, out string existingMaterial))
                {
                    Assert.AreEqual(existingMaterial, materialName);
                    Assert.Less(Vector4.Distance(colorById[surfaceId], baseColor), 0.001f);
                }
                else
                {
                    materialById.Add(surfaceId, materialName);
                    colorById.Add(surfaceId, baseColor);
                }
            }

            Assert.GreaterOrEqual(surfaceCount, 20);
            Assert.AreEqual(8, materialById.Count);
        }

        [UnityTest]
        public IEnumerator SurfaceSamplingValidatesPhaseRoleDistanceAndCooldown()
        {
            SceneManager.LoadScene("02_PrototypeArena");
            yield return null;
            yield return null;

            MonoBehaviour sampler = FindSceneBehaviour("CamouflageSampler");
            GameObject target = GameObject.Find("GrayboxProp_01");
            MonoBehaviour surface = FindBehaviour(target, "CamouflageSurface");
            Collider targetCollider = target.GetComponent<Collider>();
            float top = targetCollider.bounds.extents.y;
            Ray nearRay = new Ray(targetCollider.bounds.center + Vector3.up * (top + 2f), Vector3.down);
            Ray farRay = new Ray(targetCollider.bounds.center + Vector3.up * (top + 6f), Vector3.down);
            MethodInfo trySample = sampler.GetType().GetMethod("TrySample");

            Assert.IsFalse((bool)trySample.Invoke(sampler, new object[] { nearRay }), "Lobby must block sampling.");
            AdvanceMatchToHiding();
            GameObject blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.name = "SamplingLineOfSightBlocker";
            blocker.transform.position = targetCollider.bounds.center + Vector3.up * (top + 1f);
            blocker.transform.localScale = Vector3.one * 0.5f;
            Physics.SyncTransforms();
            Assert.IsFalse(
                (bool)trySample.Invoke(sampler, new object[] { nearRay }),
                "The first collider must block sampling even when it is outside the surface layer mask.");
            Object.Destroy(blocker);
            yield return null;
            Assert.IsFalse((bool)trySample.Invoke(sampler, new object[] { farRay }), "Surface beyond 4m must fail.");
            Assert.IsTrue((bool)trySample.Invoke(sampler, new object[] { nearRay }));
            ushort expectedId = (ushort)surface.GetType().GetProperty("SurfaceId").GetValue(surface);
            ushort sampledId = (ushort)sampler.GetType().GetProperty("SampledSurfaceId").GetValue(sampler);
            Assert.AreEqual(expectedId, sampledId);
            Assert.IsFalse((bool)trySample.Invoke(sampler, new object[] { nearRay }), "Cooldown must block spam.");

            MonoBehaviour roles = FindBehaviour(GameObject.Find("Hider"), "OfflineRoleController");
            MethodInfo applyRole = roles.GetType().GetMethod("ApplyRole");
            System.Type roleType = applyRole.GetParameters()[0].ParameterType;
            applyRole.Invoke(roles, new[] { System.Enum.Parse(roleType, "Seeker") });
            sampler.GetType().GetField("_nextSampleAt", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(sampler, 0f);
            Assert.IsFalse((bool)trySample.Invoke(sampler, new object[] { nearRay }), "Seeker must not sample.");
        }

        [UnityTest]
        public IEnumerator BodyZonesApplyIndependentSurfaceIdsWithoutMaterialInstances()
        {
            SceneManager.LoadScene("02_PrototypeArena");
            yield return null;
            yield return null;
            AdvanceMatchToHiding();

            MonoBehaviour sampler = FindSceneBehaviour("CamouflageSampler");
            MonoBehaviour body = FindSceneBehaviour("CamouflageBodyController");
            Assert.IsNotNull(sampler);
            Assert.IsNotNull(body);

            string[] zoneNames = { "Head", "Torso", "LeftArm", "RightArm", "LeftLeg", "RightLeg" };
            Renderer[] renderers = new Renderer[zoneNames.Length];
            Material[] sharedMaterials = new Material[zoneNames.Length];
            for (int i = 0; i < zoneNames.Length; i++)
            {
                GameObject zone = FindSceneGameObject(zoneNames[i]);
                Assert.IsNotNull(zone, $"Missing body zone {zoneNames[i]}.");
                renderers[i] = zone.GetComponent<Renderer>();
                Assert.IsNotNull(renderers[i]);
                sharedMaterials[i] = renderers[i].sharedMaterial;
            }

            MethodInfo trySample = sampler.GetType().GetMethod("TrySample");
            MethodInfo tryApply = body.GetType().GetMethod("TryApplySample");
            MethodInfo getSurfaceId = body.GetType().GetMethod("GetSurfaceId");
            System.Type zoneType = tryApply.GetParameters()[0].ParameterType;
            object head = System.Enum.Parse(zoneType, "Head");
            object torso = System.Enum.Parse(zoneType, "Torso");

            GameObject firstTarget = GameObject.Find("GrayboxProp_01");
            MonoBehaviour firstSurface = FindBehaviour(firstTarget, "CamouflageSurface");
            Assert.IsTrue((bool)trySample.Invoke(sampler, new object[] { CreateNearSurfaceRay(firstTarget) }));
            Assert.IsTrue((bool)tryApply.Invoke(body, new[] { head }));
            ushort firstId = (ushort)firstSurface.GetType().GetProperty("SurfaceId").GetValue(firstSurface);
            Assert.AreEqual(firstId, (ushort)getSurfaceId.Invoke(body, new[] { head }));
            Assert.AreEqual(0, (ushort)getSurfaceId.Invoke(body, new[] { torso }));

            sampler.GetType().GetField("_nextSampleAt", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(sampler, 0f);
            GameObject secondTarget = GameObject.Find("GrayboxProp_02");
            MonoBehaviour secondSurface = FindBehaviour(secondTarget, "CamouflageSurface");
            Assert.IsTrue((bool)trySample.Invoke(sampler, new object[] { CreateNearSurfaceRay(secondTarget) }));
            Assert.IsTrue((bool)tryApply.Invoke(body, new[] { torso }));
            ushort secondId = (ushort)secondSurface.GetType().GetProperty("SurfaceId").GetValue(secondSurface);
            Assert.AreEqual(firstId, (ushort)getSurfaceId.Invoke(body, new[] { head }));
            Assert.AreEqual(secondId, (ushort)getSurfaceId.Invoke(body, new[] { torso }));

            int baseColorId = Shader.PropertyToID("_BaseColor");
            MaterialPropertyBlock headBlock = new MaterialPropertyBlock();
            MaterialPropertyBlock torsoBlock = new MaterialPropertyBlock();
            renderers[0].GetPropertyBlock(headBlock);
            renderers[1].GetPropertyBlock(torsoBlock);
            Color firstColor = (Color)firstSurface.GetType().GetProperty("BaseColor").GetValue(firstSurface);
            Color secondColor = (Color)secondSurface.GetType().GetProperty("BaseColor").GetValue(secondSurface);
            Assert.Less(Vector4.Distance(firstColor, headBlock.GetColor(baseColorId)), 0.001f);
            Assert.Less(Vector4.Distance(secondColor, torsoBlock.GetColor(baseColorId)), 0.001f);

            Assert.IsTrue((bool)tryApply.Invoke(body, new[] { head }), "Repeated application must remain valid.");
            for (int i = 0; i < renderers.Length; i++)
            {
                Assert.AreSame(sharedMaterials[i], renderers[i].sharedMaterial, $"{zoneNames[i]} created a material instance.");
            }

            body.GetType().GetMethod("ResetCamouflage").Invoke(body, null);
            for (int i = 0; i < zoneNames.Length; i++)
            {
                object zone = System.Enum.Parse(zoneType, zoneNames[i]);
                Assert.AreEqual(0, (ushort)getSurfaceId.Invoke(body, new[] { zone }));
                MaterialPropertyBlock resetBlock = new MaterialPropertyBlock();
                renderers[i].GetPropertyBlock(resetBlock);
                Assert.IsTrue(resetBlock.isEmpty, $"{zoneNames[i]} retained camouflage properties after reset.");
                Assert.AreSame(sharedMaterials[i], renderers[i].sharedMaterial);
            }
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

        private static Ray CreateNearSurfaceRay(GameObject target)
        {
            Collider collider = target.GetComponent<Collider>();
            return new Ray(
                collider.bounds.center + Vector3.up * (collider.bounds.extents.y + 2f),
                Vector3.down);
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

        private static GameObject FindSceneGameObject(string objectName)
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == objectName)
                    {
                        return child.gameObject;
                    }
                }
            }
            return null;
        }

        private static void AdvanceMatchToHiding()
        {
            MonoBehaviour match = FindSceneBehaviour("OfflineMatchController");
            Assert.IsNotNull(match);
            Assert.IsTrue((bool)match.GetType().GetMethod("StartRound").Invoke(match, null));
            FieldInfo stateMachineField = match.GetType().GetField(
                "_stateMachine",
                BindingFlags.Instance | BindingFlags.NonPublic);
            object stateMachine = stateMachineField.GetValue(match);
            stateMachine.GetType().GetMethod("Tick").Invoke(stateMachine, new object[] { 2.1f });
        }

    }
}
