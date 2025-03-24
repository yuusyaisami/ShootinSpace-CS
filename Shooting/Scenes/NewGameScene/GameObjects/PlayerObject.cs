using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects
{
    internal class PlayerObject : GameObject
    {
        Sprite _sprite;
        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/Flayer.png");
            _sprite.SetSize(new Vector2(100f, 100f));
            SpriteAnimation _anim = AddComponent<SpriteAnimation>();
            _anim.SetMatrix(1, 2);
            _anim.SetMatrixUV(0);
        }
    }
}
