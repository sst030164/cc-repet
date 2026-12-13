using Repet.Core;
using UnityEngine;

namespace Repet.P0
{
    /// <summary>
    /// タップ（なでる・配置）と 2 本指（縮尺・回転）。表示方式に依存しない共通の入力。
    /// P0 では旧 Input Manager を使う（Active Input Handling = Both）。
    /// </summary>
    public sealed class PetInput : MonoBehaviour
    {
        public IPetRig Rig { get; set; }

        /// <summary>画面下部の HUD ボタン領域（高さの割合）。ここへのタップは無視する。</summary>
        public float HudBottomFraction { get; set; } = 0.14f;

        private bool twoFinger;
        private float pinchStartDistance;
        private float pinchStartScale;
        private float twistStartYaw;
        private Vector2 startA;
        private Vector2 startB;

        private void Update()
        {
            if (Rig == null)
            {
                return;
            }

            if (Input.touchCount >= 2)
            {
                HandleTwoFinger(Input.GetTouch(0), Input.GetTouch(1));
                return;
            }

            if (twoFinger)
            {
                // 2 本指の操作のあとは、全部の指が離れるまでタップとして扱わない
                if (Input.touchCount == 0)
                {
                    twoFinger = false;
                }

                return;
            }

            if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Ended)
            {
                HandleTap(Input.GetTouch(0).position);
            }
#if UNITY_EDITOR
            else if (Input.touchCount == 0 && Input.GetMouseButtonUp(0))
            {
                HandleTap(Input.mousePosition);
            }
#endif
        }

        private void HandleTwoFinger(Touch a, Touch b)
        {
            Transform anchor = Rig.PetAnchor;
            if (anchor == null)
            {
                return;
            }

            if (!twoFinger || a.phase == TouchPhase.Began || b.phase == TouchPhase.Began)
            {
                twoFinger = true;
                startA = a.position;
                startB = b.position;
                pinchStartDistance = Vector2.Distance(startA, startB);
                pinchStartScale = anchor.localScale.x;
                twistStartYaw = anchor.localEulerAngles.y;
                return;
            }

            float scale = GestureMath.PinchScale(pinchStartDistance, Vector2.Distance(a.position, b.position), pinchStartScale);
            anchor.localScale = Vector3.one * scale;
            float twist = GestureMath.TwistDegrees(startA, startB, a.position, b.position);
            anchor.localRotation = Quaternion.Euler(0f, twistStartYaw - twist, 0f);
        }

        private void HandleTap(Vector2 screenPosition)
        {
            if (screenPosition.y < Screen.height * HudBottomFraction)
            {
                return;
            }

            Camera camera = Rig.Camera;
            if (camera != null && Physics.Raycast(camera.ScreenPointToRay(screenPosition), out RaycastHit hit, 20f))
            {
                var pet = hit.collider.GetComponentInParent<ProvisionalPet>();
                if (pet != null)
                {
                    pet.Poke();
                    return;
                }
            }

            Rig.HandleTap(screenPosition);
        }
    }
}
