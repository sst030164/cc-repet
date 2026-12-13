using Repet.Core;
using UnityEngine;

namespace Repet.P0
{
    /// <summary>
    /// 簡易 AR（3DoF）と静止表示。カメラ映像を背景に表示し、ジャイロで視点の向きだけを追従する（ADR-0005）。
    /// 床の認識・接地・回り込みはできない。
    /// </summary>
    public sealed class OverlayRig : MonoBehaviour, IPetRig
    {
        private const float BackgroundDistance = 20f;
        private static readonly Vector3 PetPosition = new Vector3(0f, -1.1f, 1.6f);

        /// <summary>ジャイロがないときのカメラの見下ろし角（度）。ペット（床の高さ -1.1）が画面中央付近に来る角度。</summary>
        private const float NoGyroPitch = 28f;

        private P0Bootstrap assets;
        private Camera viewCamera;
        private Transform background;
        private WebCamTexture webcam;
        private Transform anchor;
        private bool useCamera;
        private bool gyroAvailable;
        private bool yawCaptured;
        private float yawOffset;
        private float startedAt;

        public Camera Camera => viewCamera;

        public Transform PetAnchor => anchor;

        public string ModeLabel => useCamera
            ? UiText.Pick("簡易 AR（3DoF）", "Simple AR (3DoF)")
            : UiText.Pick("カメラなし表示", "3D viewer");

        public string ResetLabel => UiText.Pick("正面に戻す", "Reset view");

        public string Status
        {
            get
            {
                if (!useCamera)
                {
                    return UiText.Pick(
                        "カメラを使えないため、背景なしで表示しています",
                        "Click: pet / Drag: rotate / Wheel: zoom (no AR on the web)");
                }

                return gyroAvailable
                    ? "タップ: なでる／2本指: 大きさと向き（床には置けません）"
                    : "ジャイロがないため、向きの追従は無効です";
            }
        }

        public static OverlayRig Create(P0Bootstrap assets, bool useCamera)
        {
            var root = new GameObject("Overlay Rig");
            var rig = root.AddComponent<OverlayRig>();
            rig.assets = assets;
            rig.useCamera = useCamera;

            var cameraGo = new GameObject("Overlay Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.SetParent(root.transform, false);
            rig.viewCamera = cameraGo.AddComponent<Camera>();
            rig.viewCamera.clearFlags = CameraClearFlags.SolidColor;
            rig.viewCamera.backgroundColor = new Color(0.55f, 0.6f, 0.65f);
            rig.viewCamera.nearClipPlane = 0.05f;
            rig.viewCamera.farClipPlane = BackgroundDistance + 5f;

            if (useCamera)
            {
                rig.webcam = StartBackCamera();
                var material = new Material(assets.webcamMaterial) { mainTexture = rig.webcam };
                GameObject quad = PrimitiveMesh.Create(PrimitiveType.Quad, "Camera Background", cameraGo.transform, material);
                quad.transform.localPosition = new Vector3(0f, 0f, BackgroundDistance);
                rig.background = quad.transform;
            }

            rig.anchor = new GameObject("PetAnchor").transform;
            rig.anchor.SetParent(root.transform, false);
            rig.anchor.localPosition = PetPosition;
            rig.anchor.localRotation = Quaternion.Euler(0f, 180f, 0f);
            ProvisionalPet.Create(rig.anchor, assets.petBodyMaterial, assets.petAccentMaterial);

#if UNITY_WEBGL
            // WebGL（3D ビューワー）ではジャイロを使わない（ブラウザのセンサー接続エラーを避ける）
            rig.gyroAvailable = false;
#else
            rig.gyroAvailable = SystemInfo.supportsGyroscope;
#endif
            if (rig.gyroAvailable)
            {
                Input.gyro.enabled = true;
            }
            else
            {
                rig.viewCamera.transform.localRotation = Quaternion.Euler(NoGyroPitch, 0f, 0f);
            }

            rig.startedAt = Time.time;
            return rig;
        }

        public void HandleTap(Vector2 screenPosition)
        {
            // 3DoF では床がないため、ペット以外のタップでは何もしない
        }

        public void ResetPet()
        {
            yawCaptured = false;
            anchor.localPosition = PetPosition;
            anchor.localRotation = Quaternion.Euler(0f, 180f, 0f);
            anchor.localScale = Vector3.one;
        }

        private void Update()
        {
            if (gyroAvailable)
            {
                Quaternion device = OverlayMath.AttitudeToCameraRotation(Input.gyro.attitude);
                // 起動直後のジャイロ値は不安定なため、少し待ってから正面を記録する
                if (!yawCaptured && Time.time - startedAt > 0.5f)
                {
                    yawOffset = OverlayMath.Yaw(device);
                    yawCaptured = true;
                }

                if (yawCaptured)
                {
                    viewCamera.transform.localRotation = Quaternion.Euler(0f, -yawOffset, 0f) * device;
                }
            }

            if (webcam != null && webcam.isPlaying && webcam.width > 16)
            {
                float height = 2f * BackgroundDistance * Mathf.Tan(viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
                float width = height * viewCamera.aspect;
                Vector2 scale = OverlayMath.CoverScale(
                    width, height, webcam.width, webcam.height, webcam.videoRotationAngle, webcam.videoVerticallyMirrored);
                background.localScale = new Vector3(scale.x, scale.y, 1f);
                background.localRotation = Quaternion.Euler(0f, 0f, -webcam.videoRotationAngle);
            }
        }

        private void OnDestroy()
        {
            if (webcam != null)
            {
                webcam.Stop();
            }
        }

        private static WebCamTexture StartBackCamera()
        {
            string deviceName = null;
            foreach (WebCamDevice device in WebCamTexture.devices)
            {
                if (!device.isFrontFacing)
                {
                    deviceName = device.name;
                    break;
                }
            }

            var texture = deviceName != null
                ? new WebCamTexture(deviceName, 1280, 720, 30)
                : new WebCamTexture(1280, 720, 30);
            texture.Play();
            return texture;
        }
    }
}
