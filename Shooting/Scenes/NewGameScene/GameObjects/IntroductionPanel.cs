using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Utility;
using System.Collections;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.BackGrounds;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using static System.Net.Mime.MediaTypeNames;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;
using GameLib_CS.Shooting.Scenes.CommonObjects;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects
{
    internal class IntroductionPanel : PanelObject
    {
        private float _fadeInEffectTime = 2f;
        private float _textFadeInTime = 1f;
        private float _textFadeOutTime = 1f;
        private PlayerObject _playerObject;
        private EarthObject _earthObject;
        private SpriteObject _enemyEarthObject;
        private SpriteObject _spaceIn;
        private SpriteObject _back2;
        private RichText _label;

        private ShootingDialogManager _dialogManager;
        BackGround _back;
        public override void Load()
        {
            base.Load();
            //GetScene().IncludePostProcessUI = true;
            _earthObject = AddChild<EarthObject>("earth");
            _earthObject.GetTransform().LocalPosition = new Vector3(-300, -400, 0f);

            _back = AddChild<BackGround>("back");
            _back2 = AddChild<SpriteObject>("back2");
            _back2.SetTexture("images/ginnga.png");
            _back2.SetSize(1920f*3f, 1080f*3f);
            _back2.SetLayer(-2);

            _playerObject = AddChild<PlayerObject>("playerObject");


            _spaceIn = AddChild<SpriteObject>("spaceIn");
            _spaceIn.SetTexture("images/space.png");
            _spaceIn.SetSize(1920f, 1080f);
            _spaceIn.GetTransform().LocalScale = new Vector2(2.25f, 3.6f);
            _spaceIn.GetTransform().LocalPosition = new Vector3(0f, 100f, 0f);
            _spaceIn.SetActive(false);

            _label = AddUIChild<RichText>("label");
            _label.GetRectTransform().LocalPosition = new Vector3(1920 / 2f, 1080 / 2, 0f);
            _label.GetRectTransform().Anchor = GameLib.Scenes._Renderer.Anchor.Center;
            _label.AddComponent<TypewriterEffect>();
            _label.SetSize(new Vector2(1920*2f, 1080f*4f));

            _enemyEarthObject = AddChild<SpriteObject>("enemyEarthObject");
            _enemyEarthObject.SetTexture("images/makai_BG.png");
            _enemyEarthObject.GetTransform().LocalPosition = new Vector3(0f, 800f, 0f);
            _enemyEarthObject.GetTransform().LocalScale = new Vector2(5f, 5f);
            _enemyEarthObject.SetLayer(-1);
            _enemyEarthObject.SetActive(false);

            _back.SetParallax(1.75f, 200f, 0);
            _back.SetTexture("images/BackGround1.png");
            _back.SetNumTexture(2);

            _dialogManager = AddUIChild<ShootingDialogManager>("dialog");

            PostProcessRenderer.Instance.SetTintColor(new Color4(0.6f, 0.6f, 0.9f, 0.8f));
            PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.Fade, 0f);

        }
        public override void Start()
        {
            base.Start();
            StartCoroutine(Flow());
        }
        public IEnumerator FadeInEffect(float start, float end, float duration)
        {
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / _fadeInEffectTime;
                float easing = Easing.EaseInExpo(t);
                float fade = MathHelper.Lerp(start, end, easing);
                PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.Fade, fade);
                yield return null;
            }
            //PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.Blur, 0.3f);
        }
        public IEnumerator Flow()
        {
            

            // テキスト①
            yield return StartCoroutine(TextFade(_textFadeInTime, 0f, 1f, "遠い名もない銀河系に"));
            yield return new WaitForSeconds(3f); // 表示時間（任意で調整）
            yield return StartCoroutine(TextFade(_textFadeOutTime, 1f, 0f));
            yield return new WaitForSeconds(1f);

            // 画面をフェードイン（FadeInEffect終了まで待機）
            yield return StartCoroutine(FadeInEffect(0f, 1f, 2f));
            yield return StartCoroutine(MovePlayer(7f));
            yield return StartCoroutine(TurnPlayer(7f));
            // テキスト②
            yield return StartCoroutine(TextFade(_textFadeInTime, 0f, 1f, "小さな調査船は漂っていた。"));
            yield return new WaitForSeconds(3f);
            yield return StartCoroutine(TextFade(_textFadeOutTime, 1f, 0f));

            yield return StartCoroutine(SmoothPostEffectColor(3f, new Color4(0.9f, 0.9f, 0.9f, 0.9f)));
            yield return new WaitForSeconds(3.58f);
            PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.Fade, 0f);
            _earthObject.SetActive(false);
            _spaceIn.SetActive(true);
            _back.SetActive(false);
            _enemyEarthObject.SetActive(true);

            yield return StartCoroutine(TextFade(_textFadeInTime, 0f, 1f, "永遠の旅が 始まる"));
            yield return new WaitForSeconds(3f);
            yield return StartCoroutine(TextFade(_textFadeOutTime, 1f, 0f));

            yield return StartCoroutine(FadeInEffect(0f, 1f, 2f));
            StartCoroutine(SmoothPostEffectColor(3f, new Color4(0.8f, 0.8f, 0.8f, 0.9f)));
            yield return new WaitForSeconds(2f);
            _dialogManager.InitIntro1();
            _dialogManager.RunDialog();
            _dialogManager.IsPeriod = false;
            while (!_dialogManager.IsPeriod) yield return null;
            StartCoroutine(MoveCamera(new Vector2(0f, 800f), 2f));
            yield return new WaitForSeconds(3f);
            _dialogManager.InitIntro2();
            _dialogManager.RunDialog();
            _dialogManager.IsPeriod = false;
            while (!_dialogManager.IsPeriod) yield return null;
            GetScene().IncludePostProcessUI = true;
            yield return StartCoroutine(FadeInEffect(1f, 0f, 2f));
            yield return new WaitForSeconds(3f);
            SceneManager.Instance.SetActiveScene("introductionGameScene");

        }
        public IEnumerator MoveCamera(Vector2 targetPos, float duration)
        {
            float elapsedTime = 0f;
            Camera mainCamera = GetScene().GetCamera("mainCamera");
            while(elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / duration;

                float currentX = MathHelper.Lerp(mainCamera.GetTransform().LocalPosition.X, targetPos.X, t);
                float currentY = MathHelper.Lerp(mainCamera.GetTransform().LocalPosition.Y, targetPos.Y, t);
                mainCamera.GetTransform().LocalPosition = new Vector3(currentX, currentY, mainCamera.GetTransform().LocalPosition.Z);
                yield return new WaitForSeconds(0.1f);
            }
        }

        public IEnumerator SmoothPostEffectColor(float duration, Color4 color)
        {
            float elapsedTime = 0f;
            Color4 original = PostProcessRenderer.Instance.GetColor();
            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / duration;
                float easing = Easing.EaseInExpo(t);
                float currentR = MathHelper.Lerp(original.R, color.R, easing);
                float currentG = MathHelper.Lerp(original.G, color.G, easing);
                float currentB = MathHelper.Lerp(original.B, color.B, easing);
                float currentA = MathHelper.Lerp(original.A, color.A, easing);
                PostProcessRenderer.Instance.SetTintColor(new Color4(currentR, currentG, currentB, currentA));
                yield return null;
            }

            // 確実に最終アルファ値を設定
            PostProcessRenderer.Instance.SetTintColor(color);
        }
        public IEnumerator TurnPlayer(float duration)
        {
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / duration;
                float easing = Easing.Linear(t);
                float currentR = MathHelper.Lerp(0, 360, easing);
                _playerObject.GetTransform().LocalRotation = new Vector3(0f, 0f, currentR);
                yield return null;
            }
        }
        public IEnumerator MovePlayer(float duration)
        {
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / duration;
                float easing = Easing.EaseSlowFastSlowFast(t);
                float currentX = MathHelper.Lerp(-700f, 0f, easing);
                float currentY = MathHelper.Lerp(100f, 0f, easing);
                float currentZ = MathHelper.Lerp(200, -950f, easing);
                _playerObject.GetTransform().LocalPosition = new Vector3(currentX, currentY, currentZ);
                yield return null;
            }
        }

        public IEnumerator TextFade(float duration, float startAlpha, float endAlpha, string text = "")
        {
            float elapsedTime = 0f;

            if (!string.IsNullOrEmpty(text))
                _label.SetText(text);

            while (elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / duration;
                float easing = Easing.EaseInExpo(t);
                float currentAlpha = MathHelper.Lerp(startAlpha, endAlpha, easing);
                _label.SetColors(new Color4(1f, 1f, 1f, currentAlpha));
                yield return null;
            }

            // 確実に最終アルファ値を設定
            _label.SetColors(new Color4(1f, 1f, 1f, endAlpha));
        }

    }
}
