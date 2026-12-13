using System.IO;
using System.Linq;
using Repet.P0;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.XR.ARCore;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Management;

namespace Repet.P0.EditorTools
{
    /// <summary>
    /// P0 試作のプロジェクト設定・素材・シーンをコードから生成する（GUI 操作を前提としない。cc-muse と同じ方針）。
    /// 何度実行しても同じ結果になる。生成物は Assets/Repet/Generated（Git 管理外）。
    /// 実行: unity-run -batchmode -nographics -quit -projectPath ... -logFile ... -executeMethod Repet.P0.EditorTools.P0ProjectSetup.Run
    /// </summary>
    public static class P0ProjectSetup
    {
        public const string GeneratedDir = "Assets/Repet/Generated";
        public const string ScenePath = GeneratedDir + "/P0Main.unity";
        private const string XrSettingsPath = GeneratedDir + "/XRGeneralSettingsPerBuildTarget.asset";
        private const string ApplicationId = "com.sst030164.repet.p0";
        private const string Log = "[P0ProjectSetup]";

        public static void Run()
        {
            Directory.CreateDirectory(GeneratedDir);
            ConfigurePlayer();
            ConfigureXr();
            CreateScene();
            AssetDatabase.SaveAssets();
            Debug.Log($"{Log} done");
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "sst030164";
            PlayerSettings.productName = "Re:Pet P0";
            PlayerSettings.bundleVersion = "0.0.1";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ApplicationId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, ApplicationId);

            // ARCore は 64bit 必須のため IL2CPP・ARM64 のみ
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            // Android 10（API 29）以上。OPPO A73 は Android 10 で出荷
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)29;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });

            PlayerSettings.iOS.cameraUsageDescription = "ペットを表示するためにカメラを使用します";
            PlayerSettings.iOS.targetOSVersionString = "15.0";

            SetActiveInputHandlingBoth();
            Debug.Log($"{Log} player settings applied");
        }

        /// <summary>
        /// 旧 Input Manager（タップ・ジャイロ）と Input System（AR の姿勢）を併用する。
        /// 公開 API がないため ProjectSettings をシリアライズ経由で変更する（0=旧, 1=新, 2=両方）。
        /// </summary>
        private static void SetActiveInputHandlingBoth()
        {
            Object settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault();
            if (settings == null)
            {
                Debug.LogError($"{Log} ERROR: ProjectSettings.asset not found");
                return;
            }

            var serialized = new SerializedObject(settings);
            SerializedProperty property = serialized.FindProperty("activeInputHandler");
            if (property == null)
            {
                Debug.LogError($"{Log} ERROR: activeInputHandler not found");
                return;
            }

            property.intValue = 2;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureXr()
        {
            if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget)
                || perTarget == null)
            {
                perTarget = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(XrSettingsPath);
                if (perTarget == null)
                {
                    perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                    AssetDatabase.CreateAsset(perTarget, XrSettingsPath);
                }

                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
            }

            AssignLoader(perTarget, BuildTargetGroup.Android, "UnityEngine.XR.ARCore.ARCoreLoader");
            AssignLoader(perTarget, BuildTargetGroup.iOS, "UnityEngine.XR.ARKit.ARKitLoader");

            // ARCore 非対応端末（OPPO A73 など）でも起動し、3DoF に切り替えるため「任意」にする（ADR-0005）
            ARCoreSettings arcore = ARCoreSettings.GetOrCreateSettings();
            arcore.requirement = ARCoreSettings.Requirement.Optional;
            EditorUtility.SetDirty(arcore);
            EditorUtility.SetDirty(perTarget);
            Debug.Log($"{Log} XR settings applied (ARCore=Optional)");
        }

        private static void AssignLoader(XRGeneralSettingsPerBuildTarget perTarget, BuildTargetGroup group, string loaderType)
        {
            if (!perTarget.HasSettingsForBuildTarget(group))
            {
                var general = ScriptableObject.CreateInstance<XRGeneralSettings>();
                general.name = $"{group} Settings";
                var manager = ScriptableObject.CreateInstance<XRManagerSettings>();
                manager.name = $"{group} Providers";
                general.Manager = manager;
                AssetDatabase.AddObjectToAsset(general, perTarget);
                AssetDatabase.AddObjectToAsset(manager, perTarget);
                perTarget.SetSettingsForBuildTarget(group, general);
            }

            XRGeneralSettings settings = perTarget.SettingsForBuildTarget(group);
            settings.InitManagerOnStart = true;
            if (!XRPackageMetadataStore.AssignLoader(settings.Manager, loaderType, group))
            {
                Debug.LogError($"{Log} ERROR: failed to assign {loaderType} for {group}");
            }

            EditorUtility.SetDirty(settings);
            EditorUtility.SetDirty(settings.Manager);
        }

        private static void CreateScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.None;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var bootstrap = new GameObject("P0Bootstrap").AddComponent<P0Bootstrap>();
            bootstrap.petBodyMaterial = MaterialAsset("PetBody", "Standard", new Color(0.86f, 0.68f, 0.45f));
            bootstrap.petAccentMaterial = MaterialAsset("PetAccent", "Standard", new Color(0.35f, 0.24f, 0.16f));
            bootstrap.webcamMaterial = MaterialAsset("WebcamBackground", "Unlit/Texture", Color.white);
            bootstrap.planeMaterial = MaterialAsset("PlaneVisual", "Legacy Shaders/Transparent/Diffuse", new Color(1f, 1f, 1f, 0.25f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log($"{Log} scene saved: {ScenePath}");
        }

        private static Material MaterialAsset(string name, string shaderName, Color color)
        {
            string path = $"{GeneratedDir}/{name}.mat";
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogError($"{Log} ERROR: shader not found: {shaderName}");
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
