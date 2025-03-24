using GameLib_CS.GameLib.Scenes.GameObjects;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.Obstacles
{
    internal class Map : GameObject
    {
        private Wall _upWall;
        private Wall _downWall;
        private Wall _rightWall;
        private Wall _leftWall;
        public override void Load()
        {
            base.Load();
            _upWall = AddChild<Wall>("upWall");
            _downWall = AddChild<Wall>("downWall");
            _rightWall = AddChild<Wall>("rightWall");
            _leftWall = AddChild<Wall>("leftWall");

            SettingWall();
        }
        public void SettingWall()
        {
            _upWall.SetSize(new Vector2(1920f,500f));
            _downWall.SetSize(new Vector2(1920f, 500f)); 
            _rightWall.SetSize(new Vector2(500f, 1080f));
            _leftWall.SetSize(new Vector2(500f, 1080f));                                 

            _upWall.GetTransform().LocalPosition = new Vector3(0f, 1080f / 2f + _upWall.GetSize().Y / 2f, 0f);
            _downWall.GetTransform().LocalPosition = new Vector3(0f, -1080f / 2f - _downWall.GetSize().Y / 2f, 0f);
            _rightWall.GetTransform().LocalPosition = new Vector3(1920f/2f + _rightWall.GetSize().X / 2f, 0f, 0f);
            _leftWall.GetTransform().LocalPosition = new Vector3(-1920f / 2f - _leftWall.GetSize().X / 2f, 0f, 0f);
        }
    }
}
