using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets
{
    internal class Energy1Bullet : Bullet
    {
        SpriteAnimation _animation;
        public override void Load()
        {
            base.Load();
            GetComponent<Sprite>().SetTexture("images/Enery.png");
            GetComponent<Sprite>().SetSize(new OpenTK.Mathematics.Vector2(50f, 50f));
            GetComponent<Sprite>().SetColor(Color4.Aqua);
            GetComponent<Collider>().SetRadius(50f / 2f);
            _animation = AddComponent<SpriteAnimation>();
            _animation.SetMatrix(1, 11);
            SetEntityType(EntityType.Energy);
        }
        public void SetColor(Color4 color)
        {
            GetComponent<Sprite>().SetColor(color);
        }
        public override void Start()
        {
            base.Start();
            _animation.SetPlaySpeed(0.25f);
            _animation.Play(0, 3, true);
        }
    }
}
