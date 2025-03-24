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
    public class RotateAction : IAction
    {
        private float _targetAngle;
        private float _duration;
        private Func<float, float> _easing;

        public RotateAction(float targetAngle, float duration, Func<float, float> easing = null)
        {
            _targetAngle = targetAngle;
            _duration = duration;
            _easing = easing ?? Easing.Linear;
        }

        public IEnumerator Execute(Enemy enemy)
        {
            float startAngle = enemy.GetTransform().LocalRotation.Z;
            float elapsed = 0f;

            while (elapsed < _duration)
            {
                elapsed += SDLTimer.DeltaTime;
                float t = MathF.Min(elapsed / _duration, 1f);
                float angle = MathHelper.Lerp(startAngle, _targetAngle, _easing(t));
                enemy.GetTransform().LocalRotation = new Vector3(0f, 0f, angle);
                yield return null;
            }

            enemy.GetTransform().LocalRotation = new Vector3(0f, 0f, _targetAngle);
        }
    }

}
