using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.TitleScene.GameObjects
{
    public class BackStarRainManager : GameObject
    {
        private float _spawnInterval = 0.05f;
        private int _maxStars = 200;

        private Vector2 _spawnArea = new Vector2(1920, 1080);
        private Vector2 _starSizeRange = new Vector2(5f, 20f);
        private Vector2 _speedRange = new Vector2(80f, 200f);
        private float _lifetime = 5f;

        private Vector3 _direction = new Vector3(0, -1, 0);

        private Color4 _minColor = new Color4(1f, 1f, 1f, 1f);
        private Color4 _maxColor = new Color4(1f, 1f, 1f, 1f);

        private bool _useLineEffect = false;

        private CoroutineManager _coroutineManager = new CoroutineManager();
        private RandomManager _rm = RandomManager.Instance;
        private int _starCounter = 0;

        public override void Load()
        {
            base.Load();
        }
        public void PlayEffect()
        {
            _coroutineManager.StartCoroutine(SpawnLoop());
        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }

        private IEnumerator SpawnLoop()
        {
            while (true)
            {
                CreateStar();

                yield return new WaitForSeconds(_spawnInterval);
            }
        }

        private void CreateStar()
        {
            float x = _rm.GetRandomFloat(-_spawnArea.X / 2f, _spawnArea.X / 2f);
            float y = _spawnArea.Y / 2f + 50f;
            float size = _rm.GetRandomFloat(_starSizeRange.X, _starSizeRange.Y);
            float speed = _rm.GetRandomFloat(_speedRange.X, _speedRange.Y);
            float alpha = _rm.GetRandomFloat(_minColor.A, _maxColor.A);

            float r = _rm.GetRandomFloat(_minColor.R, _maxColor.R);
            float g = _rm.GetRandomFloat(_minColor.G, _maxColor.G);
            float b = _rm.GetRandomFloat(_minColor.B, _maxColor.B);

            Color4 color = new Color4(r, g, b, alpha);

            var star = GetScene().AddGameObject<SpriteObject>($"star{_starCounter++}");
            star.GetTransform().LocalPosition = new Vector3(x, y, -10);

            star.AddComponent<Sprite>().SetTexture("images/Star.png");
            star.AddComponent<SpriteAnimation>().SetMatrix(1, 7).Play(1, 4, true);

            star.AddComponent<StarMovement>()
                .SetVelocity(_direction)
                .SetSpeed(speed)
                .SetLifetime(_lifetime)
                .SetSize(new Vector2(size))
                .SetBrightnessRange(0.8f, 1f)
                .SetFadeEasing(Easing.EaseInOutQuad)
                .SetColor(color)
               ;

            star.GetComponent<StarMovement>().ApplySetting();

            // Optional: 尾を描く
            if (_useLineEffect)
            {
                var line = GetScene().AddGameObject<LineObject>($"line{_starCounter}");
                Vector3 from = star.GetTransform().LocalPosition;
                Vector3 to = from + (_direction.Normalized() * -30f); // 星の後方
                line.SetFromPoints(from.Xy, to.Xy, 3f);
                line.SetColor(color);
                line.AddComponent<AutoDestroy>().SetLifetime(_lifetime);
            }
        }

        // ============ Setter =============

        public BackStarRainManager SetSpawnInterval(float interval)
        {
            _spawnInterval = interval;
            return this;
        }

        public BackStarRainManager SetSpawnArea(float width, float height)
        {
            _spawnArea = new Vector2(width, height);
            return this;
        }

        public BackStarRainManager SetSizeRange(float min, float max)
        {
            _starSizeRange = new Vector2(min, max);
            return this;
        }

        public BackStarRainManager SetSpeedRange(float min, float max)
        {
            _speedRange = new Vector2(min, max);
            return this;
        }

        public BackStarRainManager SetMaxStars(int max)
        {
            _maxStars = max;
            return this;
        }

        public BackStarRainManager SetLifetime(float time)
        {
            _lifetime = time;
            return this;
        }

        public BackStarRainManager SetDirection(Vector3 dir)
        {
            _direction = dir.Normalized();
            return this;
        }

        public BackStarRainManager SetColorRange(Color4 min, Color4 max)
        {
            _minColor = min;
            _maxColor = max;
            return this;
        }

        public BackStarRainManager SetLineEffect(bool enable)
        {
            _useLineEffect = enable;
            return this;
        }
    }
}
