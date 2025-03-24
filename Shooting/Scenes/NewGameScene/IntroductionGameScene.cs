using GameLib_CS.GameLib.Scenes;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.CommonObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects;
using GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects;

namespace GameLib_CS.Shooting.Scenes.NewGameScene
{
    public class IntroductionGameScene : BattleScene
    {
        private Camera _mainCamera;
        private IntroductionField _introductionField;
        public override void Load()
        {
            base.Load();
            InitFactory();
            _mainCamera = AddGameObject<Camera>("mainCamera");
            AddGameObject<IntroductionGameSceneFlow>("flow");
            _introductionField = AddGameObject<IntroductionField>("introductionField");
            AddGameObject<GameStatePanel>("gameStatePanel");

        }
    }
}