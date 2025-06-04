using GameLib_CS.GameLib.Manager;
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
            SEManager.Instance.LoadSE("enemyShoot", "Sounds/EnemyShoot.wav");
            SEManager.Instance.LoadSE("Dead", "sounds/Dead.wav");
            SEManager.Instance.SetVolume("Dead", 25);
            SEManager.Instance.LoadSE("powerUP", "Sounds/PowerUP.wav");
            SEManager.Instance.LoadSE("hitDamage", "Sounds/HitDamage.wav");
            SEManager.Instance.SetVolume("hitDamage", 50);
            SEManager.Instance.SetVolume("powerUP", 50);
            SEManager.Instance.LoadSE("Shoot", "sounds/Shoot2.wav");
            SEManager.Instance.SetVolume("Shoot", 25);
            SEManager.Instance.LoadSE("Boss1", "Sounds/Kuso.wav");
            SEManager.Instance.SetVolume("Boss1", 30);
            SEManager.Instance.LoadSE("Game1", "Sounds/Game1.wav");
            SEManager.Instance.SetVolume("Game1", 30);
            InitFactory();
            _mainCamera = AddGameObject<Camera>("mainCamera");
            AddGameObject<IntroductionGameSceneFlow>("flow");
            _introductionField = AddGameObject<IntroductionField>("introductionField");
            AddGameObject<GameStatePanel>("gameStatePanel");

        }
        public override void OnEnter()
        {
            base.OnEnter();
            //SEManager.Instance.PlaySE("Game1");
        }
    }
}