using System.IO;
using Chameleon.Core;
using Chameleon.Gameplay.Camouflage;
using Chameleon.Gameplay.Characters;
using Chameleon.Gameplay.Match;
using Chameleon.Gameplay.Roles;
using Chameleon.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Chameleon.Editor
{
    [InitializeOnLoad]
    public static class ChameleonProjectBootstrap
    {
        private const string SceneFolder = "Assets/_Game/Scenes";
        private const string MaterialFolder = "Assets/_Game/Art/Materials";
        private const string PrefabFolder = "Assets/_Game/Prefabs";

        private static readonly string[] RequiredFolders =
        {
            "Assets/_Game/Art", "Assets/_Game/Audio", "Assets/_Game/Config",
            "Assets/_Game/Core", "Assets/_Game/Gameplay", "Assets/_Game/Networking",
            "Assets/_Game/Prefabs", "Assets/_Game/Rendering", "Assets/_Game/Scenes",
            "Assets/_Game/Tests", "Assets/_Game/UI", MaterialFolder
        };

        private static readonly string[] SceneNames =
        {
            "00_Boot", "01_MainMenu", "02_PrototypeArena", "03_CamouflageLab", "04_NetworkLab"
        };

        static ChameleonProjectBootstrap()
        {
            EditorApplication.delayCall += BootstrapIfNeeded;
        }

        [MenuItem("Chameleon/Bootstrap Sprint 1")]
        public static void EnsureProjectAssets()
        {
            EnsureFolders();
            EnsureLayers();
            ConfigureProjectSettings();
            ConfigureRenderPipeline();
            RelocateGeneratedRenderAssets();
            Material[] materials = CreateMaterials();
            CreateBootScene();
            CreateSimpleScene("01_MainMenu", "MAIN MENU PLACEHOLDER");
            CreateArenaScene(materials);
            CreateSimpleScene("03_CamouflageLab", "CAMOUFLAGE LAB - SPRINT 1 PLACEHOLDER");
            CreateSimpleScene("04_NetworkLab", "NETWORK LAB - OFFLINE ONLY");
            ConfigureBuildScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Project Chameleon Sprint 1 bootstrap completed.");
        }

        [MenuItem("Chameleon/Build Week 7 Body Camouflage Prototype")]
        public static void EnsureWeekSevenAssets()
        {
            EnsureFolders();
            EnsureLayers();
            ConfigureProjectSettings();
            ConfigureRenderPipeline();
            RelocateGeneratedRenderAssets();
            CreateArenaScene(CreateMaterials());
            ConfigureBuildScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Project Chameleon Week 7 body camouflage prototype completed.");
        }

        private static void BootstrapIfNeeded()
        {
            if (!File.Exists($"{SceneFolder}/02_PrototypeArena.unity"))
            {
                EnsureProjectAssets();
            }
        }

        private static void EnsureFolders()
        {
            foreach (string folder in RequiredFolders)
            {
                Directory.CreateDirectory(folder);
            }
        }

        private static void ConfigureProjectSettings()
        {
            EditorSettings.serializationMode = SerializationMode.ForceText;
            EditorSettings.externalVersionControl = "Visible Meta Files";
            PlayerSettings.companyName = "Chameleon Team";
            PlayerSettings.productName = "Project Chameleon";
            PlayerSettings.bundleVersion = "0.0.5";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.chameleon.prototype");
        }

        private static void EnsureLayers()
        {
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            SetLayer(layers, 8, "Player");
            SetLayer(layers, 9, "Ground");
            SetLayer(layers, 10, "Environment");
            tagManager.ApplyModifiedProperties();
        }

        private static void ConfigureRenderPipeline()
        {
            const string pipelinePath = "Assets/_Game/Rendering/ChameleonURP.asset";
            const string rendererPath = "Assets/_Game/Rendering/ChameleonRenderer.asset";
            UniversalRenderPipelineAsset pipeline =
                AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            UniversalRendererData renderer =
                AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.name = "ChameleonRenderer";
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }

            if (pipeline == null)
            {
                pipeline = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                pipeline.name = "ChameleonURP";
                AssetDatabase.CreateAsset(pipeline, pipelinePath);
            }

            SerializedObject pipelineSettings = new SerializedObject(pipeline);
            SerializedProperty rendererList = pipelineSettings.FindProperty("m_RendererDataList");
            rendererList.arraySize = 1;
            rendererList.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            pipelineSettings.FindProperty("m_DefaultRendererIndex").intValue = 0;
            pipelineSettings.ApplyModifiedPropertiesWithoutUndo();

            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
        }

        private static void RelocateGeneratedRenderAssets()
        {
            MoveAssetIfNeeded(
                "Assets/DefaultVolumeProfile.asset",
                "Assets/_Game/Rendering/DefaultVolumeProfile.asset");
            MoveAssetIfNeeded(
                "Assets/UniversalRenderPipelineGlobalSettings.asset",
                "Assets/_Game/Rendering/UniversalRenderPipelineGlobalSettings.asset");
        }

        private static void MoveAssetIfNeeded(string sourcePath, string destinationPath)
        {
            if (AssetDatabase.LoadMainAssetAtPath(sourcePath) == null ||
                AssetDatabase.LoadMainAssetAtPath(destinationPath) != null)
            {
                return;
            }

            string error = AssetDatabase.MoveAsset(sourcePath, destinationPath);
            if (!string.IsNullOrEmpty(error))
            {
                throw new IOException($"Unable to move {sourcePath}: {error}");
            }
        }

        private static void SetLayer(SerializedProperty layers, int index, string layerName)
        {
            SerializedProperty layer = layers.GetArrayElementAtIndex(index);
            if (string.IsNullOrEmpty(layer.stringValue))
            {
                layer.stringValue = layerName;
            }
        }

        private static Material[] CreateMaterials()
        {
            Color[] colors =
            {
                new Color(0.22f, 0.47f, 0.64f), new Color(0.73f, 0.28f, 0.25f),
                new Color(0.25f, 0.58f, 0.35f), new Color(0.82f, 0.62f, 0.20f),
                new Color(0.48f, 0.32f, 0.62f), new Color(0.18f, 0.66f, 0.65f),
                new Color(0.68f, 0.42f, 0.20f), new Color(0.65f, 0.68f, 0.72f)
            };
            Material[] materials = new Material[colors.Length];
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            for (int i = 0; i < colors.Length; i++)
            {
                string path = $"{MaterialFolder}/Graybox_{i + 1:00}.mat";
                materials[i] = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (materials[i] == null)
                {
                    materials[i] = new Material(shader) { color = colors[i] };
                    AssetDatabase.CreateAsset(materials[i], path);
                }
            }
            return materials;
        }

        private static void CreateBootScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("BootLoader").AddComponent<BootLoader>();
            EditorSceneManager.SaveScene(scene, $"{SceneFolder}/00_Boot.unity");
        }

        private static void CreateSimpleScene(string sceneName, string label)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            GameObject marker = new GameObject(label);
            marker.transform.position = Vector3.zero;
            EditorSceneManager.SaveScene(scene, $"{SceneFolder}/{sceneName}.unity");
        }

        private static void CreateArenaScene(Material[] materials)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateLight();
            CreateBlock("Floor", new Vector3(0f, -0.5f, 0f), new Vector3(30f, 1f, 24f), materials[7], 9);
            CreateBlock("Wall_North", new Vector3(0f, 2.5f, 12f), new Vector3(30f, 6f, 1f), materials[0]);
            CreateBlock("Wall_South", new Vector3(0f, 2.5f, -12f), new Vector3(30f, 6f, 1f), materials[0]);
            CreateBlock("Wall_East", new Vector3(15f, 2.5f, 0f), new Vector3(1f, 6f, 24f), materials[0]);
            CreateBlock("Wall_West", new Vector3(-15f, 2.5f, 0f), new Vector3(1f, 6f, 24f), materials[0]);
            CreateBlock("Corridor_Left", new Vector3(-5f, 1.5f, 3f), new Vector3(0.6f, 4f, 11f), materials[5]);
            CreateBlock("Corridor_Right", new Vector3(1f, 1.5f, 3f), new Vector3(0.6f, 4f, 11f), materials[5]);

            for (int i = 0; i < 8; i++)
            {
                CreateBlock($"Stair_{i + 1:00}", new Vector3(7f, i * 0.3f, -6f + i * 0.55f),
                    new Vector3(4f, 0.3f + i * 0.6f, 0.55f), materials[3]);
            }
            CreateBlock("UpperDeck", new Vector3(7f, 2.25f, 1f), new Vector3(8f, 0.5f, 6f), materials[4]);

            for (int i = 0; i < 10; i++)
            {
                float x = -11f + (i % 5) * 4.5f;
                float z = -8f + (i / 5) * 16f;
                Vector3 scale = new Vector3(1.4f + (i % 3) * 0.45f, 1.2f + (i % 2), 1.4f);
                CreateBlock($"GrayboxProp_{i + 1:00}", new Vector3(x, scale.y * 0.5f, z), scale, materials[i % materials.Length]);
            }

            GameObject hider = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            hider.name = "Hider";
            hider.layer = 8;
            hider.transform.position = new Vector3(0f, 1.1f, -8f);
            Object.DestroyImmediate(hider.GetComponent<CapsuleCollider>());
            CharacterController characterController = hider.AddComponent<CharacterController>();
            characterController.height = 2f;
            characterController.radius = 0.45f;
            characterController.stepOffset = 0.35f;
            characterController.slopeLimit = 50f;
            HiderController controller = hider.AddComponent<HiderController>();
            SeekerController seekerController = hider.AddComponent<SeekerController>();
            seekerController.enabled = false;
            Renderer rootRenderer = hider.GetComponent<Renderer>();
            rootRenderer.sharedMaterial = materials[2];
            rootRenderer.enabled = false;

            Renderer head = CreateBodyZone(
                "Head", PrimitiveType.Sphere, hider.transform, new Vector3(0f, 0.72f, 0f),
                new Vector3(0.55f, 0.55f, 0.55f), materials[2]);
            Renderer torso = CreateBodyZone(
                "Torso", PrimitiveType.Cube, hider.transform, new Vector3(0f, 0.15f, 0f),
                new Vector3(0.75f, 0.85f, 0.45f), materials[2]);
            Renderer leftArm = CreateBodyZone(
                "LeftArm", PrimitiveType.Cube, hider.transform, new Vector3(-0.58f, 0.2f, 0f),
                new Vector3(0.25f, 0.75f, 0.25f), materials[2]);
            Renderer rightArm = CreateBodyZone(
                "RightArm", PrimitiveType.Cube, hider.transform, new Vector3(0.58f, 0.2f, 0f),
                new Vector3(0.25f, 0.75f, 0.25f), materials[2]);
            Renderer leftLeg = CreateBodyZone(
                "LeftLeg", PrimitiveType.Cube, hider.transform, new Vector3(-0.22f, -0.65f, 0f),
                new Vector3(0.3f, 0.75f, 0.3f), materials[2]);
            Renderer rightLeg = CreateBodyZone(
                "RightLeg", PrimitiveType.Cube, hider.transform, new Vector3(0.22f, -0.65f, 0f),
                new Vector3(0.3f, 0.75f, 0.3f), materials[2]);
            HiderCamouflageAppearance appearance = hider.AddComponent<HiderCamouflageAppearance>();
            appearance.Configure(head, torso, leftArm, rightArm, leftLeg, rightLeg);

            PrefabUtility.SaveAsPrefabAssetAndConnect(
                hider,
                $"{PrefabFolder}/Hider.prefab",
                InteractionMode.AutomatedAction);

            Transform hiderSpawn = CreateSpawn("HiderSpawn", new Vector3(0f, 1.1f, -8f), 0f);
            Transform seekerSpawn = CreateSpawn("SeekerSpawn", new Vector3(0f, 1.1f, 8f), 180f);

            GameObject cameraObject = new GameObject("PlayerCamera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.nearClipPlane = 0.05f;
            cameraObject.AddComponent<AudioListener>();
            ThirdPersonOrbitCamera orbit = cameraObject.AddComponent<ThirdPersonOrbitCamera>();
            orbit.SetCollisionMask(~(1 << 8));
            FirstPersonCamera firstPerson = cameraObject.AddComponent<FirstPersonCamera>();
            firstPerson.enabled = false;
            controller.SetCamera(cameraObject.transform);
            seekerController.SetCamera(cameraObject.transform);

            GameObject offlineHiderTarget = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            offlineHiderTarget.name = "OfflineHiderTarget";
            offlineHiderTarget.layer = 8;
            offlineHiderTarget.transform.SetPositionAndRotation(hiderSpawn.position, hiderSpawn.rotation);
            offlineHiderTarget.GetComponent<Renderer>().sharedMaterial = materials[2];
            offlineHiderTarget.SetActive(false);

            RoleRevealOverlay roleReveal = new GameObject("RoleRevealOverlay").AddComponent<RoleRevealOverlay>();
            OfflineRoleController roles = hider.AddComponent<OfflineRoleController>();
            roles.Configure(
                hiderSpawn,
                seekerSpawn,
                controller,
                seekerController,
                orbit,
                firstPerson,
                roleReveal,
                offlineHiderTarget);
            orbit.Configure(hider.transform, roles);
            firstPerson.Configure(hider.transform, roles);

            PrototypeDebugOverlay overlay = new GameObject("PrototypeDebugOverlay").AddComponent<PrototypeDebugOverlay>();
            overlay.Configure(controller, seekerController, roles);

            MatchHudOverlay matchHud = new GameObject("MatchHudOverlay").AddComponent<MatchHudOverlay>();
            OfflineMatchController match = new GameObject("OfflineMatch").AddComponent<OfflineMatchController>();
            match.Configure(roles, matchHud);
            matchHud.Configure(match);

            GameObject camouflageObject = new GameObject("CamouflageSampling");
            CamouflageSampler sampler = camouflageObject.AddComponent<CamouflageSampler>();
            sampler.Configure(cameraObject.transform, roles, match);
            CamouflageBodyController body = camouflageObject.AddComponent<CamouflageBodyController>();
            body.Configure(roles, match, sampler, appearance);
            CamouflageSampleOverlay sampleOverlay =
                new GameObject("CamouflageSampleOverlay").AddComponent<CamouflageSampleOverlay>();
            sampleOverlay.Configure(sampler, body);

            EditorSceneManager.SaveScene(scene, $"{SceneFolder}/02_PrototypeArena.unity");
        }

        private static Transform CreateSpawn(string name, Vector3 position, float yaw)
        {
            GameObject spawn = new GameObject(name);
            spawn.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            return spawn.transform;
        }

        private static void CreateLight()
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightObject.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
            RenderSettings.ambientIntensity = 1f;
        }

        private static Renderer CreateBodyZone(
            string name,
            PrimitiveType primitiveType,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material)
        {
            GameObject zone = GameObject.CreatePrimitive(primitiveType);
            zone.name = name;
            zone.layer = 8;
            Object.DestroyImmediate(zone.GetComponent<Collider>());
            zone.transform.SetParent(parent, false);
            zone.transform.localPosition = localPosition;
            zone.transform.localRotation = Quaternion.identity;
            zone.transform.localScale = localScale;
            Renderer renderer = zone.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }

        private static GameObject CreateBlock(
            string name,
            Vector3 position,
            Vector3 scale,
            Material material,
            int layer = 10)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.layer = layer;
            block.transform.SetPositionAndRotation(position, Quaternion.identity);
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
            ushort surfaceId = GetStableSurfaceId(material);
            SurfaceCategory category = GetSurfaceCategory(surfaceId);
            float metallic = category == SurfaceCategory.Metal ? 0.8f : 0.05f;
            float smoothness = category == SurfaceCategory.Glass ? 0.8f : 0.25f;
            block.AddComponent<CamouflageSurface>().Configure(
                surfaceId,
                material.color,
                category,
                metallic,
                smoothness);
            return block;
        }

        private static ushort GetStableSurfaceId(Material material)
        {
            int separator = material.name.LastIndexOf('_');
            if (separator < 0 || !ushort.TryParse(material.name.Substring(separator + 1), out ushort surfaceId))
            {
                throw new InvalidDataException($"Material {material.name} has no stable Graybox surface ID.");
            }

            return surfaceId;
        }

        private static SurfaceCategory GetSurfaceCategory(ushort surfaceId)
        {
            return surfaceId switch
            {
                1 => SurfaceCategory.Concrete,
                2 => SurfaceCategory.Metal,
                3 => SurfaceCategory.Plastic,
                4 => SurfaceCategory.Wood,
                5 => SurfaceCategory.Fabric,
                6 => SurfaceCategory.Glass,
                7 => SurfaceCategory.Stone,
                _ => SurfaceCategory.Painted
            };
        }

        public static void ConfigureBuildScenes()
        {
            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[SceneNames.Length];
            for (int i = 0; i < SceneNames.Length; i++)
            {
                scenes[i] = new EditorBuildSettingsScene($"{SceneFolder}/{SceneNames[i]}.unity", true);
            }
            EditorBuildSettings.scenes = scenes;
        }
    }
}
