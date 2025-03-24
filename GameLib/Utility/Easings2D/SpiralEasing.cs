using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Utility.Easings2D
{
    public class SpiralEasing : IEasing2D
    {
        private float _maxRadius;
        private int _rotations;

        public SpiralEasing(float maxRadius, int rotations)
        {
            _maxRadius = maxRadius;
            _rotations = rotations;
        }

        public Vector2 Ease(float t, Vector2 start, Vector2 end)
        {
            float easedT = Easing.EaseInOutCubic(t);
            float theta = _rotations * MathF.PI * 2 * easedT;
            float radius = _maxRadius * (1 - easedT);

            Vector2 spiralOffset = new Vector2(radius * MathF.Cos(theta), radius * MathF.Sin(theta));
            return Vector2.Lerp(start, end, easedT) + spiralOffset;
        }
    }


}
