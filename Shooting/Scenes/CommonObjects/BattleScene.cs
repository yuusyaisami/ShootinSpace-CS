using GameLib_CS.GameLib.Scenes;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.DataBase;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Enemies;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.CommonObjects
{

    public class BattleScene : Scene
    {
        public void InitFactory()
        {
            EnemyFactory.Instance.Register<Mobu1>("Mobu1");
            EnemyFactory.Instance.Register<Mobu2>("Mobu2");
            EnemyFactory.Instance.Register<Meteoroid1>("Meteoroid1");
            EnemyFactory.Instance.Register<Meteoroid2>("Meteoroid2");
            EnemyFactory.Instance.Register<TargetMeteoroid1>("TargetMeteoroid1");
            EnemyFactory.Instance.Register<Boss1>("Boss1");
            EnemyFactory.Instance.Register<Targeter>("Targeter");
            EnemyFactory.Instance.Register<BezierEnemy>("BezierEnemy");

            BulletFactory.Instance.Register<Normal1Bullet>("Normal1");
            BulletFactory.Instance.Register<Energy1Bullet>("Energy1");
            BulletFactory.Instance.Register<Meteoroid1Bullet>("Meteoroid1");

            ShootingDataBase.Instance.InitDataBase();
        }
    }
}
