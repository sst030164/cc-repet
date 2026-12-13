using UnityEngine;

namespace Repet.P0
{
    /// <summary>
    /// 検証用の最小 HUD（IMGUI）。表示方式・案内・FPS とリセットボタン。
    /// 製品 UI ではない（D17 で UI 実装方式を決める）。
    /// </summary>
    public sealed class StatusHud : MonoBehaviour
    {
        public IPetRig Rig { get; set; }

        public float BottomFraction { get; set; } = 0.14f;

        private float smoothedDelta = 1f / 30f;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;

        private void Update()
        {
            smoothedDelta = Mathf.Lerp(smoothedDelta, Time.unscaledDeltaTime, 0.05f);
        }

        private void OnGUI()
        {
            if (Rig == null)
            {
                GUI.Label(new Rect(20, 40, Screen.width - 40, 200), Repet.Core.UiText.Pick("準備しています…", "Loading..."), Style());
                return;
            }

            float w = Screen.width;
            float h = Screen.height;
            float pad = w * 0.04f;
            float topHeight = h * 0.13f;
            GUI.Box(new Rect(0, 0, w, topHeight), GUIContent.none);
            string text = $"{Rig.ModeLabel}　{1f / smoothedDelta:0} fps\n{Rig.Status}";
            GUI.Label(new Rect(pad, h * 0.035f, w - pad * 2, topHeight), text, Style());

            float buttonHeight = h * BottomFraction * 0.6f;
            var buttonRect = new Rect(pad, h - buttonHeight - h * 0.03f, w - pad * 2, buttonHeight);
            if (GUI.Button(buttonRect, Rig.ResetLabel, ButtonStyle()))
            {
                Rig.ResetPet();
            }
        }

        private GUIStyle Style()
        {
            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = Mathf.RoundToInt(Screen.height * 0.02f),
                    wordWrap = true,
                };
                labelStyle.normal.textColor = Color.white;
            }

            return labelStyle;
        }

        private GUIStyle ButtonStyle()
        {
            if (buttonStyle == null)
            {
                buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(Screen.height * 0.024f) };
            }

            return buttonStyle;
        }
    }
}
