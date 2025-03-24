using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.BackGrounds;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects
{
    internal class EarthObject : GameObject
    {
        Sprite _sprite;
        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/tikyuu_BG.png");
            _sprite.SetSize(new Vector2(1000, 1000));
            
        }
    }
}
