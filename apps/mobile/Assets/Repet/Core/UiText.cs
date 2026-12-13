namespace Repet.Core
{
    /// <summary>
    /// 表示文言の言語。WebGL では端末の日本語フォントを使えず IMGUI の日本語が表示されないため、
    /// P0 では英語を使う（日本語フォントの同梱は D43 で決める）。
    /// </summary>
    public static class UiText
    {
        public static bool UseEnglish { get; set; }

        public static string Pick(string japanese, string english)
        {
            return UseEnglish ? english : japanese;
        }
    }
}
