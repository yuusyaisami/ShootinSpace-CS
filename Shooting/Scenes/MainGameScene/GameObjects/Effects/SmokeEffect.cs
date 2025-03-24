using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Effects
{
    internal class SmokeEffect : GameObject
    {
        public Sprite _sprite;
        public SpriteAnimation _animation;
        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _animation = AddComponent<SpriteAnimation>();
            _sprite.SetTexture("images/Bakuhatu.png");
            _animation.SetMatrix(1, 6);

            _animation.SetPlaySpeed(0.25f);
        }
        public void Play()
        {
            _animation.Play(0, 6, false);
            _animation.SetOnEndAnimation(Dead);
        }
        public void Dead()
        {
            _animation.Stop();
            Destroy();
        }
    }
}
