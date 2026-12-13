using UnityEngine;

namespace Repet.Core
{
    /// <summary>2 本指の操作（ピンチ・回転）の計算。入力 API に依存しない。</summary>
    public static class GestureMath
    {
        public const float MinScale = 0.3f;
        public const float MaxScale = 2.0f;

        /// <summary>ピンチ開始時の指の距離・スケールと現在の距離から、新しいスケールを返す。</summary>
        public static float PinchScale(float startDistance, float currentDistance, float startScale)
        {
            if (startDistance < 1e-3f)
            {
                return Mathf.Clamp(startScale, MinScale, MaxScale);
            }

            return Mathf.Clamp(startScale * currentDistance / startDistance, MinScale, MaxScale);
        }

        /// <summary>マウスの横ドラッグ量（px）から回転角（度）を求める。画面幅いっぱいで 1 回転。</summary>
        public static float DragYawDegrees(float deltaX, float screenWidth)
        {
            if (screenWidth <= 0f)
            {
                return 0f;
            }

            return -360f * deltaX / screenWidth;
        }

        /// <summary>マウスホイールの量から新しいスケールを求める（1 目盛りで約 10%）。</summary>
        public static float WheelScale(float currentScale, float wheelDelta)
        {
            return Mathf.Clamp(currentScale * Mathf.Pow(1.1f, wheelDelta), MinScale, MaxScale);
        }

        /// <summary>押してから離すまでの移動量がこの値（px）未満ならタップとみなす。</summary>
        public static bool IsTap(Vector2 down, Vector2 up, float thresholdPixels)
        {
            return (up - down).sqrMagnitude < thresholdPixels * thresholdPixels;
        }

        /// <summary>2 本指を結ぶ線分の回転角（度）。画面上で反時計回りが正。</summary>
        public static float TwistDegrees(Vector2 a0, Vector2 b0, Vector2 a1, Vector2 b1)
        {
            return Vector2.SignedAngle(b0 - a0, b1 - a1);
        }
    }
}
