using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.GameLib.Utility.Easings2D
{
    public class LemniscateEasing : IEasing2D
    {
        private float _a, _b;

        public LemniscateEasing(float a, float b)
        {
            _a = a;
            _b = b;
        }

        public Vector2 Ease(float t, Vector2 start, Vector2 end)
        {
            float easedT = Easing.EaseInCirc(t);
            float x = _a * MathF.Sin(easedT * MathF.PI * 2);
            float y = _b * MathF.Sin(easedT * MathF.PI * 2) * MathF.Cos(easedT * MathF.PI * 2);

            Vector2 lemniscateOffset = new Vector2(x, y);
            return Vector2.Lerp(start, end, easedT) + lemniscateOffset;
        }
    }


}
