using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Scenes._Renderer;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.TitleScene.UIs;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;
using GameLib_CS.Shooting.Scenes.TitleScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.BackGrounds;
using System.Collections;
using SharpDX.DirectInput;
using GameLib_CS.GameLib.Utility;

namespace GameLib_CS.Shooting.Scenes.TitleScene.PanelObjects
{
    internal class MainTitlePanel : PanelObject
    {
        private StartTitle _startTitle;

        private MenuPanel _menuPanel;
        private RandomSpawn _randomSpawn;
        private BackGround _back;
        private Action _onStartGame;

        private RandomManager _rm = RandomManager.Instance;

        private float _minIntensity = 0.2f;
        private float _maxIntensity = 0.5f;

        private float _startChagneDuration = 3f;
        public override void Load()
        {
            base.Load();
            _startTitle = AddUIChild<StartTitle>("start");

            _menuPanel = AddUIChild<MenuPanel>("menu");
            _randomSpawn = AddChild<RandomSpawn>("randomSpawn");
            _back = AddChild<BackGround>("back");
        }
        public override void Start()
        {
            base.Start();

            _menuPanel.SetActive(false) ;
            _startTitle.SetStartBtnAction(ShowMenu);
            _menuPanel.SetOnStartNewGame(ClickStartNewGame);
            _randomSpawn.SetSize(1920f, 1080f, 1000f);
            _randomSpawn.AddPrefab<BackStar1>(1);
            _randomSpawn.AddPrefab<BackStar2>(0.1f);
            _randomSpawn.StartAutoSpawn(0.1f);

            _back.SetParallax(0.5f, 200f, -100);
            _back.SetTexture("images/BackGround2.png");
            _back.SetNumTexture(5);

            PostProcessRenderer.Instance.SetEnabled(true);
            StartCoroutine(OnRegularEffect(PostProcessRenderer.EffectType.Blur));
        }
        public IEnumerator OnRegularEffect(PostProcessRenderer.EffectType effect)
        {
            while (true)
            {
                yield return new WaitForSeconds(0.5f);
                PostProcessRenderer.Instance.SetEffect(effect, _rm.GetRandomFloat(_minIntensity, _maxIntensity));
                yield return null;
            }
        }
        public IEnumerator OnStartGameEffect()
        {
            float elapsedTime = 0f;
            GetScene().IncludePostProcessUI = true;
            while (elapsedTime < _startChagneDuration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / _startChagneDuration;
                float easing = Easing.EaseInCirc(t);
                WindowManager.SetClearColor(Color4.White);
                PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.Fade, (1 - easing));
                //PostProcessRenderer.Instance.SetFade(PostProcessRenderer.FadeType.CircularFade, easing);
                
                yield return null;
            }
            SceneManager.Instance.SetActiveScene("newGameScene");
        }
        public void ShowMenu()
        {
            _menuPanel.SetActive(true);
            SetEffectIntensity(0.5f, 0.7f);
        }
        private void SetEffectIntensity(float min, float max)
        {
            _minIntensity = min;
            _maxIntensity = max;
        }
        public void ClickStartNewGame()
        {
            StopAllCoroutines();
            StartCoroutine(OnStartGameEffect());
        }
        public void SetOnStartGame(Action onStartGame)
        {
            _onStartGame = onStartGame;
        }
    }
}
