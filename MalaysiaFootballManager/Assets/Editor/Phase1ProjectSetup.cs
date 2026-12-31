using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MalaysiaFootballManager.EditorTools
{
    [InitializeOnLoad]
    public static class Phase1ProjectSetup
    {
        const string SetupKey = "MFM_PHASE1_SETUP_6000_3";

        static Phase1ProjectSetup()
        {
            EditorApplication.delayCall += ApplyIfNeeded;
        }

        [MenuItem("Malaysia Football Manager/Apply Phase 1 Android Settings")]
        public static void ApplyFromMenu()
        {
            Apply();
            EditorPrefs.SetBool(SetupKey, true);
        }

        static void ApplyIfNeeded()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            if (EditorPrefs.GetBool(SetupKey, false))
            {
                return;
            }

            Apply();
            EditorPrefs.SetBool(SetupKey, true);
        }

        static void Apply()
        {
            PlayerSettings.companyName = "Malaysia Football Manager";
            PlayerSettings.productName = "Malaysia Football Manager";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.malaysiafootballmanager.game");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.colorSpace = ColorSpace.Linear;

            var android = NamedBuildTarget.Android;
            EditorUserBuildSettings.SwitchActiveBuildTarget(android, BuildTarget.Android);

            var mobileRp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            if (mobileRp != null)
            {
                GraphicsSettings.defaultRenderPipeline = mobileRp;
                QualitySettings.renderPipeline = mobileRp;
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Malaysia Football Manager Phase 1 Android/URP settings applied.");
        }
    }
}
