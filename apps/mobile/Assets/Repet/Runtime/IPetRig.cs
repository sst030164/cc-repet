using UnityEngine;

namespace Repet.P0
{
    /// <summary>
    /// 表示方式（6DoF / 3DoF / 静止）ごとの表示・配置部分。ペットの行動（ProvisionalPet）と入力（PetInput）は共通。
    /// </summary>
    public interface IPetRig
    {
        Camera Camera { get; }

        /// <summary>ペットの配置・縮尺・向きの基準。未配置なら null。</summary>
        Transform PetAnchor { get; }

        string ModeLabel { get; }

        /// <summary>利用者向けの案内（追跡状態・操作方法）。</summary>
        string Status { get; }

        string ResetLabel { get; }

        /// <summary>ペット以外の場所をタップしたとき。</summary>
        void HandleTap(Vector2 screenPosition);

        void ResetPet();
    }
}
