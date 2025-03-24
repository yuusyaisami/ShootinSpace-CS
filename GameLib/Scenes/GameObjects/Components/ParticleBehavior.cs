using GameLib_CS.GameLib.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    public class ParticleBehavior : Component
    {
        private Vector2 _velocity;
        private float _lifespan = 1.0f;
        private float _elapsed = 0f;

        public ParticleBehavior SetVelocity(Vector2 velocity)
        {
            _velocity = velocity;
            return this;
        }

        public ParticleBehavior SetLifespan(float time)
        {
            _lifespan = time;
            return this;
        }

        public override void Update()
        {
            base.Update();

            // 移動処理
            GetOwner().GetTransform().LocalPosition = new Vector3(GetOwner().GetTransform().LocalPosition.X + _velocity.X * SDLTimer.DeltaTime, GetOwner().GetTransform().LocalPosition.Y + _velocity.Y * SDLTimer.DeltaTime, 0f);

            // 寿命カウント
            _elapsed += SDLTimer.DeltaTime;
            if (_elapsed >= _lifespan)
            {
                GetOwner().Destroy();
            }
        }
    }

}
