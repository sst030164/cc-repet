using UnityEngine;

namespace Repet.Core
{
    /// <summary>3DoF 簡易 AR の計算（ジャイロ姿勢の変換、カメラ背景の拡大）。</summary>
    public static class OverlayMath
    {
        /// <summary>
        /// Input.gyro.attitude（右手系・デバイス基準）を Unity のカメラ回転（左手系）に変換する。
        /// 端末を縦持ちで地面と水平に置いたとき、カメラは真下を向く。
        /// </summary>
        public static Quaternion AttitudeToCameraRotation(Quaternion attitude)
        {
            var converted = new Quaternion(attitude.x, attitude.y, -attitude.z, -attitude.w);
            return Quaternion.Euler(90f, 0f, 0f) * converted;
        }

        /// <summary>回転のうち水平方向（Y 軸まわり）の角度（度）。</summary>
        public static float Yaw(Quaternion rotation)
        {
            Vector3 forward = rotation * Vector3.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 1e-6f)
            {
                // 真上・真下を向いているときは up ベクトルから求める
                forward = rotation * Vector3.up;
                forward.y = 0f;
            }

            return Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
        }

        /// <summary>
        /// カメラ映像を画面いっぱいに覆う（はみ出しは切り捨て）ための板のスケールを返す。
        /// </summary>
        /// <param name="viewWidth">板の位置での視野の幅（ワールド単位）</param>
        /// <param name="viewHeight">板の位置での視野の高さ（ワールド単位）</param>
        /// <param name="textureWidth">カメラ映像の幅（px）</param>
        /// <param name="textureHeight">カメラ映像の高さ（px）</param>
        /// <param name="rotationDegrees">映像の回転（WebCamTexture.videoRotationAngle）</param>
        /// <param name="verticallyMirrored">上下反転（WebCamTexture.videoVerticallyMirrored）</param>
        /// <returns>回転前の板のローカルスケール（x, y）。上下反転時は y が負。</returns>
        public static Vector2 CoverScale(
            float viewWidth, float viewHeight, int textureWidth, int textureHeight,
            int rotationDegrees, bool verticallyMirrored)
        {
            if (viewWidth <= 0f || viewHeight <= 0f || textureWidth <= 0 || textureHeight <= 0)
            {
                return Vector2.one;
            }

            bool quarterTurn = (((rotationDegrees % 180) + 180) % 180) == 90;
            float displayAspect = quarterTurn
                ? (float)textureHeight / textureWidth
                : (float)textureWidth / textureHeight;

            float displayWidth;
            float displayHeight;
            if (viewWidth / viewHeight > displayAspect)
            {
                displayWidth = viewWidth;
                displayHeight = viewWidth / displayAspect;
            }
            else
            {
                displayHeight = viewHeight;
                displayWidth = viewHeight * displayAspect;
            }

            var scale = quarterTurn
                ? new Vector2(displayHeight, displayWidth)
                : new Vector2(displayWidth, displayHeight);
            if (verticallyMirrored)
            {
                scale.y = -scale.y;
            }

            return scale;
        }
    }
}
