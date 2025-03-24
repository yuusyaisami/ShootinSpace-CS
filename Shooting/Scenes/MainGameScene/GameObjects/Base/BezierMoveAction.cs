using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    public class BezierMoveAction : IAction
    {
        private Vector2 _startPoint;
        private Vector2 _controlPoint;
        private Vector2 _endPoint;
        private float _duration;
        private Func<float, float> _easing;

        public BezierMoveAction(Vector2 start, Vector2 control, Vector2 end, float duration, Func<float, float> easing = null)
        {
            _startPoint = start;
            _controlPoint = control;
            _endPoint = end;
            _duration = duration;
            _easing = easing ?? Easing.Linear;
        }

        public IEnumerator Execute(Enemy enemy)
        {
            float elapsedTime = 0f;
            _startPoint = new Vector2(enemy.GetTransform().LocalPosition.X, enemy.GetTransform().LocalPosition.Y);
            while (elapsedTime < _duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = MathF.Min(elapsedTime / _duration, 1.0f);
                float easedT = _easing(t);

                Vector2 newPos = CalculateBezierPoint(easedT, _startPoint, _controlPoint, _endPoint);
                enemy.GetTransform().LocalPosition = new Vector3(newPos.X, newPos.Y, enemy.GetTransform().LocalPosition.Z);

                yield return null;
            }

            enemy.GetTransform().LocalPosition = new Vector3(_endPoint.X, _endPoint.Y, enemy.GetTransform().LocalPosition.Z);
        }

        private Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2)
        {
            float u = 1 - t;
            return u * u * p0 + 2 * u * t * p1 + t * t * p2;
        }
    }
}
