namespace Repet.Core
{
    /// <summary>AR ランタイムの利用可否（ARSessionState を端末非依存に写したもの）。</summary>
    public enum ArAvailability
    {
        Unknown,
        Unsupported,
        NeedsInstall,
        Supported,
    }

    /// <summary>ペットの表示方式（ADR-0005）。</summary>
    public enum PetViewMode
    {
        /// <summary>床に置く AR（ARCore / ARKit、6DoF）。</summary>
        WorldTracking6DoF,
        /// <summary>カメラ映像にジャイロで向きを合わせて重ねる簡易 AR（3DoF）。</summary>
        Overlay3DoF,
        /// <summary>カメラも使えない場合の静止表示（Editor・権限拒否時）。</summary>
        Static,
    }

    public static class ViewModeSelector
    {
        /// <summary>
        /// 表示方式を選ぶ。AR が使えれば 6DoF、カメラがあれば 3DoF、どちらもなければ静止表示。
        /// ジャイロがなくても 3DoF は成立する（向きの追従だけが無効になる）。
        /// </summary>
        public static PetViewMode Select(ArAvailability availability, bool hasCamera)
        {
            if (availability == ArAvailability.Supported)
            {
                return PetViewMode.WorldTracking6DoF;
            }

            return hasCamera ? PetViewMode.Overlay3DoF : PetViewMode.Static;
        }
    }
}
