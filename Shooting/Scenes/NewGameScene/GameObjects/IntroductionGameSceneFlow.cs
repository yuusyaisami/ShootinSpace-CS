using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;
using GameLib_CS.Shooting.Scenes.CommonObjects;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.TitleScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Enemies;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects
{
    internal class IntroductionGameSceneFlow : PanelObject
    {
        Player _player;
        RandomSpawn _rs;

        RandomSpawn _rs2;
        RandomManager _rm = RandomManager.Instance;
        ShootingDialogManager _dialog;

        EnemySpawner _es;
        Boss1 _boss;

        public override void Load()
        {
            base.Load();
            _rs = AddChild<RandomSpawn>("randomSpawn");
            _es = AddChild<EnemySpawner>("enemySpawner");
            _dialog = AddUIChild<ShootingDialogManager>("shootingDialogManager");
            _dialog.SetActive(false);
        }
        public override void Start()
        {
            base.Start();
            _rs.AddPrefab<Meteoroid>(10);
            _rs.AddPrefab<FlowStarEffect1>(2);
            _rs.SetSize(2500f, 2000f, 1000f);
            _rs.SpawnObjects(200);
            _rs.GetTransform().LocalPosition = new Vector3(2200f, 0f, 1000f);
            _rs.SetSize(0f, 2000f, 200f);
            _player = (Player)GetScene().GetGameObjectDeep("player");
            StartCoroutine(FadeInEffect(0f, 1f, 2f));
            StartCoroutine(Flow());
            //StartCoroutine(DebugBoss());
            //StartCoroutine(DebugFourthRound());
        }
        public IEnumerator Flow()
        {
            _rs.StartAutoSpawn(0.2f);
            yield return new WaitForSeconds(4f);
            _dialog.InitIntro3();
            _dialog.RunDialog();
            _dialog.IsPeriod = false;
            while (!_dialog.IsPeriod) yield return null;
            _dialog.SetActive(false);

            StartCoroutine(FirstRound(20f, 0.5f));
            yield return new WaitForSeconds(14f);
            StartCoroutine(SecondRound(10f, 2f));
            yield return new WaitForSeconds(25f);
            StartCoroutine(ThirdRound(20f, 0.5f));
            yield return new WaitForSeconds(37f);
            StartCoroutine(FourthRound());
            yield return new WaitForSeconds(21f);
            _es.DeadAllBullets();
            _es.DeadAllEnemies();
            _boss = (Boss1)_es.SpawnEnemy("Boss1", false, new Vector2(1200, 0));
            _boss.SetPhase(0);

            _boss.PlayAnimation1();
            yield return new WaitForSeconds(7f);
            yield return new WaitForSeconds(0.5f);
            StartCoroutine(BossRound());
            yield return null;

        }
        public IEnumerator DebugFourthRound()
        {
            StartCoroutine(FourthRound());
            yield return new WaitForSeconds(38f);
        }
        public IEnumerator DebugBoss()
        {
            _boss = (Boss1)_es.SpawnEnemy("Boss1", false, new Vector2(1200, 0));
            _boss.SetPhase(0);
            _boss.PlayAnimation1();
            yield return new WaitForSeconds(4f);
            StartCoroutine(BossRound());
        }
        public IEnumerator FirstRound(float duration, float Interval)
        {
            float elapsedTime = 0f;
           
            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime * SDLTimer.CurrentFPS * Interval;
                float t = elapsedTime / duration;

                _es.SpawnEnemy("Meteoroid1", false, new Vector2(1200, _rm.GetRandomFloat(-600, 500)));
                yield return new WaitForSeconds(Interval);
            }
        }
        public IEnumerator SecondRound(float duration, float interval)
        {
            float elapsedTime = 0f;
            StartCoroutine(FirstRound(duration, 0.75f));
            while(elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime * SDLTimer.CurrentFPS * interval;
                _es.SpawnEnemy("Meteoroid2", true, new Vector2(1200, _rm.GetRandomFloat(-600, 500)));
                yield return new WaitForSeconds(interval);
            }
            StartCoroutine(FirstRound(3, 0.25f));
            yield return new WaitForSeconds(3f);
            _es.DeadAllEnemies();
            _es.DeadAllBullets();
            for (int i = -2; i < 3; i++)
            {
                Targeter t = (Targeter)_es.SpawnEnemy("Targeter", false, new Vector2(1200, _rm.GetRandomFloat(-600, 500)));
                if(i == 0) t.RegisterDropItem(new DropItemData(ItemType.PowerUp, 10, Color4.HotPink));
                t.EnqueueBezierMove(new Vector2(800, -i * 100), new Vector2(800, i * 100), 3f, Easing.EaseOutQuad)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(1, 0f)
                    .EnqueueMove(new Vector2(800, -i * 100), 3f, Easing.EaseInQuad)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(1, 0f)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(1, 0f)
                    .EnqueueBezierMove(new Vector2(i * 100 + 600, 0f), new Vector2(i * 100 + 600, 0), 3f, Easing.EaseOutQuad)
                    .EnqueueShoot(0, 1f)
                    .EnqueueBezierMove(new Vector2(800, -i * 100), new Vector2(800, i * 100), 3f, Easing.EaseOutQuad)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(1, 0f)
                    .EnqueueMove(new Vector2(800, -i * 100), 3f, Easing.EaseInQuad)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(1, 0f)
                    .EnqueueBezierMove(new Vector2(i * 100 + 600, 0f), new Vector2(i * 100 + 600, 0), 3f, Easing.EaseOutQuad)
                    .EnqueueShoot(0, 1f)
                    .EnqueueShoot(1, 0f)
                    .EnqueueBezierMove(new Vector2(800, 0), new Vector2(-1200, i * 100), 10f, Easing.EaseOutQuad);
                yield return new WaitForSeconds(0.1f);
            }
        }

        public IEnumerator ThirdRound(float duration, float interval)
        {
            float elapsedTime = 0f;
            int c = -1;
            Meteoroid2 d;
            while (c < 2)
            {
                elapsedTime += SDLTimer.DeltaTime * SDLTimer.CurrentFPS * interval;
                d = (Meteoroid2)_es.SpawnEnemy("Meteoroid2", false, new Vector2(1200, _rm.GetRandomFloat(-600, 500)));
                d.EnqueueMove(500f, c++ * 400f, 2f, Easing.EaseInCirc)
                    .EnqueueWait(1f)
                    .EnqueueShoot()
                    .EnqueueFree();
               
                yield return new WaitForSeconds(interval);
            }
            yield return new WaitForSeconds(duration / 3f);
            StartCoroutine(FirstRound(duration / 2f, 0.5f));
            d = (Meteoroid2)_es.SpawnEnemy("Meteoroid2", false, new Vector2(1200, 400));
            d.EnqueueMove(600f, 200f, 2f, Easing.EaseInCirc)
                    .EnqueueWait(1f)
                    .EnqueueShoot()
                    .EnqueueWait(5f)
                    .EnqueueFree();
            d = (Meteoroid2)_es.SpawnEnemy("Meteoroid2", false, new Vector2(1200, -400));
            d.EnqueueMove(600f, -200f, 2f, Easing.EaseInCirc)
                    .EnqueueWait(1f)
                    .EnqueueShoot()
                    .EnqueueWait(5f)
                    .EnqueueFree();
            yield return new WaitForSeconds(duration/3f);

            TargetMeteoroid1 tm = (TargetMeteoroid1)_es.SpawnEnemy("TargetMeteoroid1", false, new Vector2(1200, 0));
            tm.EnqueueBezierMove(new Vector2(700, 400), new Vector2(600f, 0f), 2f, Easing.EaseInCirc)
                .EnqueueRotate(360, 0.5f, Easing.EaseInBack)
                .EnqueueShoot(0, 0.1f)
                .EnqueueShoot(1, 0.1f)
                .EnqueueShoot(0, 0.1f)
                .EnqueueShoot(1, 0.1f)
                .EnqueueShoot(0, 0.1f)
                .EnqueueShoot(1, 0.2f)
                .EnqueueRotate(0, 0.5f, Easing.Linear)
                .EnqueueWait(3f)
                .EnqueueBezierMove(new Vector2(500, 0), new Vector2(700f, 200f), 2f, Easing.EaseInCirc)
                .EnqueueRotate(360, 0.5f, Easing.EaseInBack)
                .EnqueueShoot(0, 0.1f)
                .EnqueueShoot(1, 0.1f)
                .EnqueueShoot(0, 0.1f)
                .EnqueueShoot(1, 0.1f)
                .EnqueueShoot(0, 0.1f)
                .EnqueueRotate(0, 0.5f, Easing.Linear)
                .EnqueueWait(1f)
                .EnqueueBezierMove(new Vector2(800, 0), new Vector2(700f, -200f), 2f, Easing.EaseInCirc)
                .EnqueueRotate(360, 0.5f, Easing.EaseInBack)
                .EnqueueShoot(0, 0.1f)
                .EnqueueShoot(1, 0.1f)
                .EnqueueShoot(0, 0.1f)
                .EnqueueShoot(1, 0.1f)
                .EnqueueShoot(0, 0.1f)
                .EnqueueRotate(0, 0.5f, Easing.Linear)
                .EnqueueWait(1f)
                .EnqueueBezierMove(new Vector2(800, 0), new Vector2(-1200f, _player.GetTransform().LocalPosition.Y), 7f, Easing.EaseInCirc);
            yield return new WaitForSeconds(7f);
            d = (Meteoroid2)_es.SpawnEnemy("Meteoroid2", false, new Vector2(1200, -400));
            d.EnqueueMove(600f, 0f, 2f, Easing.EaseInElastic)
                    .EnqueueWait(1f)
                    .EnqueueShoot()
                    .EnqueueWait(5f)
                    .EnqueueFree();
            yield return new WaitForSeconds(4f);
            d = (Meteoroid2)_es.SpawnEnemy("Meteoroid2", false, new Vector2(1200, 0));
            d.EnqueueMove(600f, 250f, 2f, Easing.EaseInElastic)
                    .EnqueueWait(1f)
                    .EnqueueShoot()
                    .EnqueueWait(5f)
                    .EnqueueFree();
            yield return new WaitForSeconds(4f);
            d = (Meteoroid2)_es.SpawnEnemy("Meteoroid2", false, new Vector2(1200, 0));
            d.EnqueueMove(600f, -250f, 2f, Easing.EaseInElastic)
                    .EnqueueWait(1f)
                    .EnqueueShoot()
                    .EnqueueWait(5f)
                    .EnqueueFree();
            yield return new WaitForSeconds(5f);
            _es.DeadAllEnemies();
            _es.DeadAllBullets();
            yield return new WaitForSeconds(1f);
            
        }   

        public IEnumerator FourthRound()
        {

            for(int i =0; i < 10; i++)
            {
                Mobu1 mobu = (Mobu1)_es.SpawnEnemy("Mobu1", false, new Vector2(1200, 100));
                
                Vector2 center = new Vector2(600 + i * 10f, i * 20f -(i - 10)*20f);

                float radius = 150f;
                float angleOffset = -90f; // 真上から開始（度数法）
                int[] starOrder = { 0, 2, 4, 1, 3, 0 }; // 5頂点で五芒星を描く

                Vector2[] starPoints = new Vector2[5];
                for (int j = 0; j < 5; j++)
                {
                    float angleDeg = angleOffset + j * 72f; // 360 / 5
                    float rad = MathHelper.DegreesToRadians(angleDeg);
                    starPoints[j] = center + new Vector2(MathF.Cos(rad), MathF.Sin(rad)) * radius;
                }
                for(int c = 0; c < 1; c++)
                {
                    for (int j = 0; j < starOrder.Length - 1; j++)
                    {
                        Vector2 from = starPoints[starOrder[j]];
                        Vector2 to = starPoints[starOrder[j + 1]];
                        Vector2 control = (from + to) / 2 + new Vector2(0, 30); // 軽く膨らませた制御点

                        mobu.EnqueueBezierMove(control, to, 1f, Easing.EaseOutQuad)
                            .EnqueueShoot(0, 0.2f)
                            .EnqueueShoot(1, 0f);
                    }
                }
                
                mobu.EnqueueMove(new Vector2(1200f, 100 * (i - 10)), 10f, Easing.EaseOutQuad);
                yield return new WaitForSeconds(0.4f);

            }
            yield return new WaitForSeconds(5f);
            StartCoroutine(FirstRound(5f, 0.25f));

        }
        public IEnumerator BossRound()
        {
            _boss.SetPhase(1);
            while (true)
            {
                if (!_boss.GetComponent<Health>().IsAlive)
                {
                    break;
                }
                yield return null;
            }
            SEManager.Instance.FadeOutSE("Boss1", 2000);
            SEManager.Instance.LoadSE("DeadBoss", "Sounds/DeadBoss.wav");
            SEManager.Instance.PlaySE("DeadBoss");
            
            _es.DeadAllEnemies();
            _es.DeadAllBullets();
            SEManager.Instance.FadeOutSE("DeadBoss", 2000);
            yield return new WaitForSeconds(2);
            
            GameStatePanel gameStatePanel = (GameStatePanel)GetScene().GetGameObjectDeep("gameStatePanel");
            gameStatePanel.DeadBoss();
        }


        public IEnumerator FadeInEffect(float start, float end, float duration)
        {
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / duration;
                float easing = Easing.EaseInExpo(t);
                float fade = MathHelper.Lerp(start, end, easing);
                PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.Fade, fade);
                yield return null;
            }
            //PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.Blur, 0.3f);
        }
    }
}
