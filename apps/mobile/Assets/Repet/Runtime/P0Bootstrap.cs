using System.Collections;
using Repet.Core;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace Repet.P0
{
    /// <summary>
    /// P0 試作の起動処理。AR の利用可否とカメラ権限から表示方式を選び（ADR-0005）、表示・入力・HUD を組み立てる。
    /// シーンと参照する素材は Editor の P0ProjectSetup が生成する。
    /// </summary>
    public sealed class P0Bootstrap : MonoBehaviour
    {
        public Material petBodyMaterial;
        public Material petAccentMaterial;
        public Material webcamMaterial;
        public Material planeMaterial;

        public PetViewMode Mode { get; private set; }

        private IEnumerator Start()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
#if UNITY_WEBGL
            // WebGL は 3D ビューワー・デモ用（ADR-0009）。AR とカメラは使わない
            UiText.UseEnglish = true;
#endif
            var hud = gameObject.AddComponent<StatusHud>();

            ArAvailability availability = ArAvailability.Unsupported;
            yield return CheckAr(result => availability = result);

            bool hasCamera = false;
            if (availability != ArAvailability.Supported)
            {
                yield return RequestCamera(granted => hasCamera = granted);
                hasCamera = hasCamera && WebCamTexture.devices.Length > 0;
            }

            Mode = ViewModeSelector.Select(availability, hasCamera);
            Debug.Log($"[Repet.P0] availability={availability} hasCamera={hasCamera} mode={Mode}");

            IPetRig rig = Mode == PetViewMode.WorldTracking6DoF
                ? WorldTrackingRig.Create(this)
                : OverlayRig.Create(this, Mode == PetViewMode.Overlay3DoF);

            var input = gameObject.AddComponent<PetInput>();
            input.Rig = rig;
            input.HudBottomFraction = hud.BottomFraction;
            hud.Rig = rig;
        }

        private static IEnumerator CheckAr(System.Action<ArAvailability> done)
        {
#if UNITY_EDITOR || UNITY_WEBGL
            done(ArAvailability.Unsupported);
            yield break;
#else
            if (ARSession.state == ARSessionState.None || ARSession.state == ARSessionState.CheckingAvailability)
            {
                yield return ARSession.CheckAvailability();
            }

            if (ARSession.state == ARSessionState.NeedsInstall)
            {
                // ARCore 対応端末で未導入の場合は導入を促す。断られたら 3DoF にする。
                yield return ARSession.Install();
            }

            ArAvailability result = ARSession.state switch
            {
                ARSessionState.Ready or ARSessionState.SessionInitializing or ARSessionState.SessionTracking => ArAvailability.Supported,
                ARSessionState.NeedsInstall => ArAvailability.NeedsInstall,
                _ => ArAvailability.Unsupported,
            };
            done(result);
#endif
        }

        private static IEnumerator RequestCamera(System.Action<bool> done)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                done(true);
                yield break;
            }

            bool answered = false;
            bool granted = false;
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => { granted = true; answered = true; };
            callbacks.PermissionDenied += _ => answered = true;
            Permission.RequestUserPermission(Permission.Camera, callbacks);
            float waited = 0f;
            while (!answered && waited < 60f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }

            done(granted);
#elif UNITY_WEBGL && !UNITY_EDITOR
            done(false);
            yield break;
#elif UNITY_IOS && !UNITY_EDITOR
            yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
            done(Application.HasUserAuthorization(UserAuthorization.WebCam));
#else
            done(WebCamTexture.devices.Length > 0);
            yield break;
#endif
        }
    }
}
