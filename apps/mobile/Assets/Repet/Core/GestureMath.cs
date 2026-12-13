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

        /// <summary>2 本指を結ぶ線分の回転角（度）。画面上で反時計回りが正。</summary>
        public static float TwistDegrees(Vector2 a0, Vector2 b0, Vector2 a1, Vector2 b1)
        {
            return Vector2.SignedAngle(b0 - a0, b1 - a1);
        }
    }
}
