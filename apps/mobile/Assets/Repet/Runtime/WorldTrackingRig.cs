using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace Repet.P0
{
    /// <summary>床に置く AR（6DoF）。ARCore / ARKit の平面検出とレイキャストでペットを配置する。</summary>
    public sealed class WorldTrackingRig : MonoBehaviour, IPetRig
    {
        private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();

        private P0Bootstrap assets;
        private ARRaycastManager raycaster;
        private ARPlaneManager planes;
        private Camera arCamera;
        private Transform anchor;
        private ProvisionalPet pet;

        public Camera Camera => arCamera;

        public Transform PetAnchor => anchor;

        public string ModeLabel => "床に置く AR（6DoF）";

        public string ResetLabel => "ペットをしまう";

        public bool IsTracking => ARSession.state == ARSessionState.SessionTracking;

        public string Status
        {
            get
            {
                if (!IsTracking)
                {
                    return TrackingMessage(ARSession.state, ARSession.notTrackingReason);
                }

                if (pet == null)
                {
                    return planes.trackables.count == 0
                        ? "端末をゆっくり動かして、床を映してください"
                        : "床をタップすると、ペットを置けます";
                }

                return "タップ: なでる／床をタップ: 移動／2本指: 大きさと向き";
            }
        }

        public static WorldTrackingRig Create(P0Bootstrap assets)
        {
            var sessionGo = new GameObject("AR Session");
            sessionGo.AddComponent<ARSession>();
            sessionGo.AddComponent<ARInputManager>();

            var originGo = new GameObject("XR Origin");
            originGo.SetActive(false);
            var origin = originGo.AddComponent<XROrigin>();

            var offset = new GameObject("Camera Offset");
            offset.transform.SetParent(originGo.transform, false);

            var cameraGo = new GameObject("AR Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.SetParent(offset.transform, false);
            var camera = cameraGo.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 30f;
            cameraGo.AddComponent<ARCameraManager>();
            cameraGo.AddComponent<ARCameraBackground>();
            var poseDriver = cameraGo.AddComponent<TrackedPoseDriver>();
            poseDriver.positionInput = new InputActionProperty(
                new InputAction("Device Position", binding: "<HandheldARInputDevice>/devicePosition"));
            poseDriver.rotationInput = new InputActionProperty(
                new InputAction("Device Rotation", binding: "<HandheldARInputDevice>/deviceRotation"));

            origin.Camera = camera;
            origin.CameraFloorOffsetObject = offset;

            var planeManager = originGo.AddComponent<ARPlaneManager>();
            planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
            planeManager.planePrefab = CreatePlaneTemplate(assets.planeMaterial);
            var raycastManager = originGo.AddComponent<ARRaycastManager>();

            var rig = originGo.AddComponent<WorldTrackingRig>();
            rig.assets = assets;
            rig.raycaster = raycastManager;
            rig.planes = planeManager;
            rig.arCamera = camera;
            originGo.SetActive(true);
            return rig;
        }

        public void HandleTap(Vector2 screenPosition)
        {
            if (!IsTracking || !raycaster.Raycast(screenPosition, Hits, TrackableType.PlaneWithinPolygon))
            {
                return;
            }

            Pose pose = Hits[0].pose;
            Vector3 toCamera = arCamera.transform.position - pose.position;
            toCamera.y = 0f;
            Quaternion facing = toCamera.sqrMagnitude > 1e-4f
                ? Quaternion.LookRotation(toCamera.normalized, Vector3.up)
                : Quaternion.identity;

            if (anchor == null)
            {
                anchor = new GameObject("PetAnchor").transform;
                anchor.SetPositionAndRotation(pose.position, facing);
                pet = ProvisionalPet.Create(anchor, assets.petBodyMaterial, assets.petAccentMaterial);
                return;
            }

            // 再配置: 縮尺は維持し、位置と向きを更新する
            anchor.SetPositionAndRotation(pose.position, facing);
            pet.transform.localPosition = Vector3.zero;
            pet.transform.localRotation = Quaternion.identity;
        }

        public void ResetPet()
        {
            if (anchor != null)
            {
                Destroy(anchor.gameObject);
            }

            anchor = null;
            pet = null;
        }

        private void Update()
        {
            if (pet != null)
            {
                // 追跡喪失中は移動を止める（マスター設計書 25章）
                pet.Paused = !IsTracking;
            }
        }

        private static GameObject CreatePlaneTemplate(Material material)
        {
            // 非アクティブな親の下に置き、テンプレート自体は動かさない。複製はアクティブになる。
            var holder = new GameObject("Templates");
            holder.SetActive(false);
            var template = new GameObject("Plane Template");
            template.transform.SetParent(holder.transform, false);
            template.AddComponent<ARPlane>();
            template.AddComponent<MeshFilter>();
            template.AddComponent<MeshRenderer>().sharedMaterial = material;
            template.AddComponent<ARPlaneMeshVisualizer>();
            return template;
        }

        private static string TrackingMessage(ARSessionState state, NotTrackingReason reason)
        {
            if (state != ARSessionState.SessionInitializing && state != ARSessionState.SessionTracking)
            {
                return "AR を準備しています…";
            }

            return reason switch
            {
                NotTrackingReason.ExcessiveMotion => "動きが速すぎます。ゆっくり動かしてください",
                NotTrackingReason.InsufficientLight => "暗すぎます。明るい場所で使ってください",
                NotTrackingReason.InsufficientFeatures => "模様のある床や机に向けてください",
                NotTrackingReason.Relocalizing => "位置を再認識しています…",
                NotTrackingReason.CameraUnavailable => "カメラを利用できません。権限を確認してください",
                _ => "周りを認識しています。端末をゆっくり動かしてください",
            };
        }
    }
}
