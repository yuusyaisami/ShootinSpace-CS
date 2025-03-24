using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;
namespace GameLib_CS.GameLib.Utility.Easings2D
{
    public class SinWaveEasing : IEasing2D
    {
        private float _amplitude;
        private int _frequency;

        public SinWaveEasing(float amplitude, int frequency)
        {
            _amplitude = amplitude;
            _frequency = frequency;
        }

        public Vector2 Ease(float t, Vector2 start, Vector2 end)
        {
            float easedT = Easing.EaseOutQuad(t);
            float x = start.X + (end.X - start.X) * easedT;
            float y = start.Y + (end.Y - start.Y) * easedT + _amplitude * MathF.Sin(_frequency * MathF.PI * easedT);
            return new Vector2(x, y);
        }
    }


}
