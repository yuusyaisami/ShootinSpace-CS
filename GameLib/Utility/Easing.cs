using System;

namespace GameLib_CS.GameLib.Utility
{
    /// <summary>
    /// イージング関数を提供する静的クラス
    /// </summary>
    public static class Easing
    {
        // ==========================
        // 線形補間 (Linear)
        // ==========================
        /// <summary>
        /// 線形補間 (リニア補間)。一定の速度で変化する
        /// </summary>
        public static float Linear(float t) => t;

        // ==========================
        // 二次補間 (Quad)
        // ==========================
        /// <summary>
        /// 加速するような二次補間
        /// </summary>
        public static float EaseInQuad(float t) => t * t;

        /// <summary>
        /// 減速するような二次補間
        /// </summary>
        public static float EaseOutQuad(float t) => 1 - (1 - t) * (1 - t);

        /// <summary>
        /// 加速して減速する二次補間
        /// </summary>
        public static float EaseInOutQuad(float t) =>
            t < 0.5f ? 2 * t * t : 1 - MathF.Pow(-2 * t + 2, 2) / 2;

        // ==========================
        // 三次補間 (Cubic)
        // ==========================
        /// <summary>
        /// 加速する三次補間
        /// </summary>
        public static float EaseInCubic(float t) => t * t * t;

        /// <summary>
        /// 減速する三次補間
        /// </summary>
        public static float EaseOutCubic(float t) => 1 - MathF.Pow(1 - t, 3);

        /// <summary>
        /// 加速して減速する三次補間
        /// </summary>
        public static float EaseInOutCubic(float t) =>
            t < 0.5f ? 4 * t * t * t : 1 - MathF.Pow(-2 * t + 2, 3) / 2;

        // ==========================
        // 指数関数的補間 (Expo)
        // ==========================
        /// <summary>
        /// 最初はゆっくり、後半急激に加速する指数関数的補間
        /// </summary>
        public static float EaseInExpo(float t) => t == 0 ? 0 : MathF.Pow(2, 10 * t - 10);

        /// <summary>
        /// 最初は急激に変化し、終盤ゆっくり減速する指数関数的補間
        /// </summary>
        public static float EaseOutExpo(float t) => t == 1 ? 1 : 1 - MathF.Pow(2, -10 * t);

        /// <summary>
        /// 指数関数的に加速して減速する
        /// </summary>
        public static float EaseInOutExpo(float t) =>
            t == 0 ? 0 : t == 1 ? 1 :
            t < 0.5f ? MathF.Pow(2, 20 * t - 10) / 2
                     : (2 - MathF.Pow(2, -20 * t + 10)) / 2;

        // ==========================
        // バック補間 (Back)
        // ==========================
        private const float c1 = 1.70158f;
        private const float c2 = c1 * 1.525f;

        /// <summary>
        /// 少し後ろに引いた後、加速する補間
        /// </summary>
        public static float EaseInBack(float t) => c2 * t * t * t - c1 * t * t;

        /// <summary>
        /// オーバーシュートしてから収束する補間
        /// </summary>
        public static float EaseOutBack(float t) =>
            1 + c2 * MathF.Pow(t - 1, 3) + c1 * MathF.Pow(t - 1, 2);

        /// <summary>
        /// バック効果を持つ加速・減速
        /// </summary>
        public static float EaseInOutBack(float t) =>
            t < 0.5f ? (MathF.Pow(2 * t, 2) * ((c2 + 1) * 2 * t - c2)) / 2
                     : (MathF.Pow(2 * t - 2, 2) * ((c2 + 1) * (t * 2 - 2) + c2) + 2) / 2;

        // ==========================
        // 弾性 (Elastic)
        // ==========================
        private const float c3 = (2 * MathF.PI) / 3;

        public static float EaseInElastic(float t) =>
            t == 0 ? 0 : t == 1 ? 1 : -MathF.Pow(2, 10 * t - 10) * MathF.Sin((t * 10 - 10.75f) * c3);

        public static float EaseOutElastic(float t) =>
            t == 0 ? 0 : t == 1 ? 1 : MathF.Pow(2, -10 * t) * MathF.Sin((t * 10 - 0.75f) * c3) + 1;

        public static float EaseInOutElastic(float t) =>
            t == 0 ? 0 : t == 1 ? 1 :
            t < 0.5f ? -(MathF.Pow(2, 20 * t - 10) * MathF.Sin((20 * t - 11.125f) * c3)) / 2
                     : (MathF.Pow(2, -20 * t + 10) * MathF.Sin((20 * t - 11.125f) * c3)) / 2 + 1;

        // ==========================
        // 円補間 (Circ)
        // ==========================
        public static float EaseInCirc(float t) => 1 - MathF.Sqrt(1 - MathF.Pow(t, 2));
        public static float EaseOutCirc(float t) => MathF.Sqrt(1 - MathF.Pow(t - 1, 2));
        public static float EaseInOutCirc(float t) =>
            t < 0.5f ? (1 - MathF.Sqrt(1 - MathF.Pow(2 * t, 2))) / 2
                     : (MathF.Sqrt(1 - MathF.Pow(-2 * t + 2, 2)) + 1) / 2;

        // ==========================
        // バウンド (Bounce)
        // ==========================
        public static float EaseInBounce(float t) => 1 - EaseOutBounce(1 - t);
        public static float EaseOutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            return t < 1 / d1 ? n1 * t * t
                 : t < 2 / d1 ? n1 * (t -= 1.5f / d1) * t + 0.75f
                 : t < 2.5 / d1 ? n1 * (t -= 2.25f / d1) * t + 0.9375f
                 : n1 * (t -= 2.625f / d1) * t + 0.984375f;
        }
        public static float EaseInOutBounce(float t) =>
            t < 0.5f ? (1 - EaseOutBounce(1 - 2 * t)) / 2
                     : (1 + EaseOutBounce(2 * t - 1)) / 2;

        // ==========================
        // パーリンノイズ風補間 (Perlin) - 応用
        // ==========================
        public static float EaseInPerlin(float t) => MathF.Sin(t * MathF.PI * (0.5f + 0.5f * MathF.Sin(10 * t)));
        public static float EaseOutPerlin(float t) => 1 - EaseInPerlin(1 - t);
        public static float EaseInOutPerlin(float t) =>
            t < 0.5f ? EaseInPerlin(2 * t) / 2
                     : (2 - EaseInPerlin(2 - 2 * t)) / 2;
        /// <summary>
        /// 最初は遅く、次に速くなり、再び遅くなった後、また速くなる波状イージング
        /// </summary>
        public static float EaseInOutDoubleWave(float t)
        {
            return 0.5f - 0.5f * MathF.Cos(t * MathF.PI * (3 - 2 * t));
        }
        /// <summary>
        /// 最初遅く、次に速くなり、再び遅くなった後、最後にもう一度速くなるイージング (単調増加)
        /// </summary>
        public static float EaseSlowFastSlowFast(float t)
        {
            // (3t² - 2t³) は滑らかなS字カーブ。sin波を掛けることで2回加速するが必ず前進する
            return (3f * t * t - 2f * t * t * t) + 0.1f * MathF.Sin(4f * MathF.PI * t) * (1f - t);
        }

    }
}
