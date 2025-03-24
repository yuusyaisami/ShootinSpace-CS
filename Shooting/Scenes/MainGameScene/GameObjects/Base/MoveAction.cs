using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Utility;
using System;
using OpenTK.Mathematics;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    public class MoveAction : IAction
    {
        private Vector2 _target;
        private float _duration;
        private Func<float, float> _easing;

        public MoveAction(Vector2 target, float duration, Func<float, float> easing = null)
        {
            _target = target;
            _duration = duration;
            _easing = easing ?? Easing.Linear;
        }

        public IEnumerator Execute(Enemy enemy)
        {
            Vector3 startPos = enemy.GetTransform().LocalPosition;
            float elapsed = 0f;

            while (elapsed < _duration)
            {
                elapsed += SDLTimer.DeltaTime;
                float t = MathF.Min(elapsed / _duration, 1f);
                enemy.GetTransform().LocalPosition = Vector3.Lerp(startPos, new Vector3(_target.X, _target.Y, 0f), _easing(t));
                yield return null;
            }

            enemy.GetTransform().LocalPosition = new Vector3(_target.X, _target.Y, 0f);
        }
    }

}
