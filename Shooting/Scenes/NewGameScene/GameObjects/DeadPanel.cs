using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Utility;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects
{
    internal class DeadPanel : PanelObject
    {
        EffectButton _retry;
        EffectButton _title;
        public override void Load()
        {
            base.Load();
            _retry = AddUIChild<EffectButton>("retry");
            _retry.SetLabelText("Retry");
            _retry.SetSize(new OpenTK.Mathematics.Vector2(300, 100));
            _retry.SetAllOnColor(Color4.DarkRed);
            _retry.OnEnterColor = Color4.Red;
            _retry.GetRichText().GetRectTransform().LocalPosition = new OpenTK.Mathematics.Vector3(0f , 10f, 0f);
            _title = AddUIChild<EffectButton>("title");
            _title.SetSize(new OpenTK.Mathematics.Vector2(300, 100));
            _title.SetAllOnColor(Color4.DarkRed);
            _title.OnEnterColor = Color4.Red;
            _title.GetRichText().GetRectTransform().LocalPosition = new OpenTK.Mathematics.Vector3(0f, 10f, 0f);
            _title.SetLabelText("Title");
            _retry.GetRectTransform().LocalPosition = new OpenTK.Mathematics.Vector3(1920f/2 - _retry.GetSize().X/2, 400f, 0f);
            _title.GetRectTransform().LocalPosition = new OpenTK.Mathematics.Vector3(1920f / 2 - _retry.GetSize().X / 2, 550f, 0f);

            _retry.SetOnReleasedClick(SetGameScene);
            _title.SetOnReleasedClick(SetTitleScene);
        }
        public void SetTitleScene()
        {
            //StartCoroutine(OnEffect("titleScene"));
        }
        public override void SetActive(bool enable)
        {
            
            
            base.SetActive(enable);
        }
        public void AllUpdate(bool Is)
        {
            foreach (var obj in GetScene().GetAllGameObjects())
            {
                obj.SetActive(false);
            }
            SEManager.Instance.FadeOutSE("Game1", 2000);
            PostProcessRenderer.Instance.SetEnabled(true);
            PostProcessRenderer.Instance.SmoothSetEffect(PostProcessRenderer.EffectType.NightVision, 0f, 0.5f, 1f, Easing.EaseInBack);
            PostProcessRenderer.Instance.SmoothSetTintColor(Color4.White, Color4.IndianRed, 1f, Easing.EaseInBack);
        }
        public void SetGameScene()
        {
            StartCoroutine(OnEffect("introductionGameScene"));
        }
        public IEnumerator OnEffect(string sceneName)
        {
            float elapsedTime = 0f;
            GetScene().IncludePostProcessUI = false;
            while (elapsedTime < 1f)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / 1f;
                float easing = Easing.EaseInCirc(t);
                WindowManager.SetClearColor(Color4.White);
                PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.Fade, (1 - easing));
                //PostProcessRenderer.Instance.SetFade(PostProcessRenderer.FadeType.CircularFade, easing);

                yield return null;
            }
            PostProcessRenderer.Instance.SetEnabled(false);
            PostProcessRenderer.Instance.SetEffect(PostProcessRenderer.EffectType.None, 0f);
            PostProcessRenderer.Instance.SetFade(PostProcessRenderer.FadeType.None, 0f);
            PostProcessRenderer.Instance.SetTintColor(Color4.White);
            SceneManager.Instance.SetActiveScene(sceneName);
        }

    }
}
