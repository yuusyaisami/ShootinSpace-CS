using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.BackGrounds;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.Obstacles;
using GameLib_CS.Shooting.Scenes.TitleScene.GameObjects;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects
{
    internal class IntroductionField : GameObject
    {
        private Map _map;
        private BackGround _back;
        private BackGround _backAlphaFilter;
        private BackGround _dosei;
        private Player _player;
        private CoroutineManager _coroutineManager = new CoroutineManager();
        private BackStarRainManager _rainManager;
        //private EnemySpawner _enemySpawner;

        public override void Load()
        {
            base.Load();
            
            _map = AddChild<Map>("map");
            _back = AddChild<BackGround>("Back");
            _back.SetLayer(-10);
            _backAlphaFilter = AddChild<BackGround>("backAlphaFilter");
            _backAlphaFilter.SetTexture("images/haikei2.png");
            _backAlphaFilter.SetColor(new Color4(1f, 1f, 1f, 1f));
            _backAlphaFilter.SetParallax(0.25f);
            _backAlphaFilter.SetSizeFactor(12, 12);
            _back.SetLayer(-9);
            

            _back.SetTexture("images/BackGround1.png");
            _back.SetColor(new OpenTK.Mathematics.Color4(0.8f, 0.8f, 0.8f, 1f));
            _back.SetSizeFactor(6, 1.75f);
            _dosei = AddChild<BackGround>("Dosei");

            _dosei.SetTexture("images/dosei_BG.png");
            //_dosei.SetSizeFactor(0.5f, 0.6f);
            //_dosei.GetTransform().LocalPosition = new OpenTK.Mathematics.Vector3(500f, 100f, 0f);
            _dosei.SetParallax(0.75f);
            _dosei.SetNumOverride(3);
            _dosei.SetNumTexture(1);
            _dosei.SetLayer(-8);

            _player = AddChild<Player>("player");
            _rainManager = AddChild<BackStarRainManager>("starRain")
     .SetSpawnInterval(0.02f)
     .SetSpawnArea(1920, 1080)
     .SetSizeRange(3f, 10f)
     .SetSpeedRange(100f, 200f)
     .SetLifetime(5f)
     .SetMaxStars(300)
     .SetDirection(new Vector3(0, -1, 0))
     .SetColorRange(
         new Color4(0.6f, 0.6f, 1.0f, 0.3f),
         new Color4(0.9f, 0.9f, 1.0f, 0.6f)
     )
     .SetLineEffect(false)
     ;
            _rainManager.SetActive(false);


            //_enemySpawner = AddChild<EnemySpawner>("EnemySpawner");

        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }

        public void SetSmoothBackColor(Color4 targetColor, float duration = 1f, Func<float, float> easing = null)
        {
            easing ??= Easing.EaseInBack;
            _coroutineManager.StartCoroutine(SmoothColorCoroutine(targetColor, duration, easing));
        }
        public void SetActiveRainManager(bool active)
        {
            _rainManager.SetActive(active);
            _rainManager.PlayEffect();
        }
        public BackStarRainManager GetRainManager()
        {
            return _rainManager;
        }

        private IEnumerator SmoothColorCoroutine(Color4 targetColor, float duration, Func<float, float> easing)
        {
            Color4 startColor = _back.GetColor(); // 最初の色を取得
            float time = 0f;

            while (time < duration)
            {
                time += SDLTimer.DeltaTime;
                float t = Math.Clamp(time / duration, 0f, 1f);
                float easedT = easing(t);

                Color4 current = new Color4(
                    MathHelper.Lerp(startColor.R, targetColor.R, easedT),
                    MathHelper.Lerp(startColor.G, targetColor.G, easedT),
                    MathHelper.Lerp(startColor.B, targetColor.B, easedT),
                    MathHelper.Lerp(startColor.A, targetColor.A, easedT)
                );

                _back.SetColor(current);
                _dosei.SetColor(current);

                yield return null;
            }

            // 最終色を正確に設定
            _back.SetColor(targetColor);
            _dosei.SetColor(targetColor);
        }

    }
}
