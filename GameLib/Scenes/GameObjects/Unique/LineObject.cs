using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Unique
{
    public class LineObject : SpriteObject
    {
        public void SetFromPoints(Vector2 start, Vector2 end, float thickness = 4f)
        {
            Vector2 dir = end - start;
            float length = dir.Length;
            float angleDeg = MathHelper.RadiansToDegrees(MathF.Atan2(dir.Y, dir.X));

            Vector2 center = (start + end) / 2f;

            GetTransform().LocalPosition = new Vector3(center.X, center.Y, 0f);
            GetTransform().LocalRotation = new Vector3(0f, 0f, angleDeg);
            GetComponent<Sprite>().SetTexture("images/Box.png");
            // 画像は 1x1 の正方形前提
            GetComponent<Sprite>().SetSize(new Vector2(length, thickness));
        }
    }
}
