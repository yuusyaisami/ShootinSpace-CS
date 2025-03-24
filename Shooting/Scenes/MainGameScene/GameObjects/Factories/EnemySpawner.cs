using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Utility;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using System.Collections;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories
{
    struct SpawnData
    {
        public float time;
        public float x;
        public string type;
    };
    internal class EnemySpawner : GameObject
    {
        private CoroutineManager _coroutineManager = new CoroutineManager();
        private RandomManager _rm = RandomManager.Instance;
        
        public override void Load()
        {
            base.Load();
        }
        public override void Start()
        {
            base.Start();
        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }
        public IEnumerator Spawn()
        {
            Enemy enemy;
            yield return new WaitForSeconds(1f);
            for(int i = 0; i < 5; i++)
            {
                yield return new WaitForSeconds(0.25f);
                enemy = EnemyFactory.Instance.CreateEnemy(this, "Mobu2");
                enemy.GetTransform().LocalPosition = new Vector3(1000f, i*200f - (5*200f)/2, 0f);
                enemy.MovePoint(new Vector2(700f * RandomManager.Instance.GetRandomFloat(0.8f, 1.2f), enemy.GetTransform().LocalPosition.Y), 2f, Easing.EaseInOutQuad);
            }
            yield return new WaitForSeconds(2.5f);
            foreach(var e in GetAllEnemies())
            {
                yield return new WaitForSeconds(0.1f);
                e.Shoot();
                e.FreeMove();
            }
            enemy = SpawnEnemy("Mobu1", true, new Vector2(1000f, (1080f/2f)-200f));
            enemy = SpawnEnemy("Mobu1", true, new Vector2(1000f, -(1080 / 2) + 200f));
            yield return new WaitForSeconds(1f);
            for(int i = 0; i < 10; i++)
            {
                yield return new WaitForSeconds(0.1f);
                enemy = SpawnEnemy("Mobu1", true, new Vector2(1000f, (1080f / 2f) - i * 200f));
            }
            yield return null;


        }
        public Enemy SpawnEnemy(string name, bool isFree = false, Vector2 pos = default)
        {
            if (pos == default) pos = new Vector2(1000f, RandomManager.Instance.GetRandomFloat(-1080/2f, 1080/2));
            
            Enemy enemy = EnemyFactory.Instance.CreateEnemy(this, name);
            enemy.GetTransform().LocalPosition = new Vector3(pos.X, pos.Y, 0f);
            if (isFree)enemy.FreeMove();
            return enemy;
        }


        public List<Enemy> GetAllEnemies()
        {
            List<Enemy> enemies = new List<Enemy>();
            foreach(var enemy in GetAllChild())
            {
                if(enemy is Enemy)
                {
                    enemies.Add((Enemy)enemy);
                }
            }
            return enemies;
        }
        public List<Bullet> GetAllBullets()
        {
            List<Bullet> blts = new List<Bullet>();
            foreach(var b in GetScene().GetAllGameObjects())
            {
                if(b is Bullet)
                {
                    Bullet bullet = (Bullet)b;
                    if (bullet.GetOwner() is not Player)
                        blts.Add(bullet);
                }
            }
            return blts;
        }
        public void DeadAllEnemies()
        {
            List<Enemy> allEnemies = GetAllEnemies();
            foreach(var enemy in allEnemies)
            {
                enemy.ForceDead();
            }
        }
        public void DeadAllBullets()
        {
            List<Bullet> bullets = GetAllBullets();
            foreach(var blt in bullets)
            {
                blt.ForceDead();
            }
        }
    }
}
