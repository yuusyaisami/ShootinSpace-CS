using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Graphics.ES11;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OpenTK.Mathematics;
using System.Collections;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using System.Timers;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    internal class CircleEffect : GameObject
    {
        public Sprite _sprite;
        private ContinuousRotate _rotate;
        public float _startScale = 5f, _endScale = 8f;
        public Color4 _startColor = Color4.White, _endColor = Color4.White;
        public float _radius;
        public void SetScale(float startScale, float endScale)
        {
            _startScale = startScale;
            _endScale = endScale;
            GetTransform().LocalScale = new Vector2(startScale);
            GetTransform().LocalPosition = new Vector3(0f, 0f, 10f);
        } 
        public void SetColors(Color4 startColor, Color4 endColor)
        {
            _startColor = startColor;
            _sprite.SetColor(startColor);
            _endColor = endColor;
        }
        public void SetAlpha(float alpha, float alpha2)
        {
            _startColor.A = alpha;
            _endColor.A = alpha2;
            _sprite.SetAlpha(alpha);
        }
        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _sprite.SetTexture("images/hadou4.png");
            _rotate = AddComponent<ContinuousRotate>();
            
            _rotate.SetSpeedZ(270);
            
        }
        public void SetTexture(string path)
        {
            _sprite.SetTexture(path);
        }
        public override void SetActive(bool active)
        {
            base.SetActive(active);
           
        }
        public void Play()
        {
            StartCoroutine(StartEffect());
        }
        public IEnumerator StartEffect()
        {
            _rotate.SmoothStart(2);
            float elapsedTime = 0f;
            while(elapsedTime < 2f)
            {
                float t = elapsedTime / 2f;
                _sprite.SetColor(new Color4(_sprite.GetColor().R, _sprite.GetColor().G, _sprite.GetColor().B, t));
                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }
            elapsedTime = 0f;
            while (true)
            {
                while (elapsedTime < 2f)
                {
                    float t = elapsedTime / 2f;
                    float easing = Easing.EaseOutQuad(t);
                    float scale = MathHelper.Lerp(_startScale, _endScale, easing);
                    float colorR = MathHelper.Lerp(_startColor.R, _endColor.R, easing);
                    float colorG = MathHelper.Lerp(_startColor.G, _endColor.G, easing);
                    float colorB = MathHelper.Lerp(_startColor.B, _endColor.B, easing);

                    GetTransform().LocalScale = new Vector2(scale, scale);
                    _sprite.SetColor(new Color4(colorR, colorG, colorB, 1f));
                    elapsedTime += SDLTimer.DeltaTime;
                    yield return null;
                }
                elapsedTime = 0f;
                while (elapsedTime < 2f)
                {
                    float t = elapsedTime / 2f;
                    float easing = Easing.EaseOutQuad(t);
                    float scale = MathHelper.Lerp(_endScale, _startScale, easing);
                    float colorR = MathHelper.Lerp(_endColor.R, _startColor.R, easing);
                    float colorG = MathHelper.Lerp(_endColor.G, _startColor.G, easing);
                    float colorB = MathHelper.Lerp(_endColor.B, _startColor.B, easing);

                    GetTransform().LocalScale = new Vector2(scale, scale);
                    _sprite.SetColor(new Color4(colorR, colorG, colorB, 1f));
                    elapsedTime += SDLTimer.DeltaTime;
                    yield return null;
                }
                elapsedTime = 0f;
            }
        }
        
    }
}
