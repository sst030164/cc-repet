using System;

namespace Repet.Core
{
    public enum PetState
    {
        Idle,
        Walk,
        Sit,
        React,
    }

    /// <summary>
    /// 仮モデル用の最小の行動状態機械（P0 の試作。D16 の正式設計ではない）。
    /// 表示・入力・AR に依存しないため、AR と 3DoF の両方で共有する。
    /// </summary>
    public sealed class PetBrain
    {
        public const float ReactDuration = 1.2f;

        private readonly Random random;
        private float remaining;

        public PetBrain(int seed)
        {
            random = new Random(seed);
            Enter(PetState.Idle);
        }

        public PetState State { get; private set; }

        /// <summary>現在の状態に入ってからの経過時間（秒）。</summary>
        public float Elapsed { get; private set; }

        /// <summary>歩行を許可するか（追跡喪失中などは false）。</summary>
        public bool CanWalk { get; set; } = true;

        /// <summary>時間を進める。状態が変わった場合 true。</summary>
        public bool Tick(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return false;
            }

            Elapsed += deltaTime;
            if (State == PetState.Walk && !CanWalk)
            {
                Enter(PetState.Idle);
                return true;
            }

            remaining -= deltaTime;
            if (remaining > 0f)
            {
                return false;
            }

            switch (State)
            {
                case PetState.Idle:
                    Enter(CanWalk && random.NextDouble() < 0.6 ? PetState.Walk : PetState.Sit);
                    break;
                default:
                    Enter(PetState.Idle);
                    break;
            }

            return true;
        }

        /// <summary>タップ・撫でられたときの反応。</summary>
        public void Poke()
        {
            Enter(PetState.React);
        }

        private void Enter(PetState state)
        {
            State = state;
            Elapsed = 0f;
            remaining = state switch
            {
                PetState.Idle => Range(2f, 4f),
                PetState.Walk => Range(1.5f, 3f),
                PetState.Sit => Range(3f, 5f),
                PetState.React => ReactDuration,
                _ => 1f,
            };
        }

        private float Range(float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }
    }
}
