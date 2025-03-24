using Steamworks;
using System;
using System.Collections.Generic;
using System.Collections;
using GameLib_CS.GameLib.Manager;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using OpenTK.Mathematics;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    abstract class DialogManager : Panel
    {
        private Dialog _dialog;
        
        private CoroutineManager _cm = new CoroutineManager();
        private Image _backGround;
        public Image GetBackGround() => _backGround;
        public bool IsTalking = false;
        public bool IsPeriod = true;
        public override void Load()
        {
            base.Load();
            _backGround = AddChild<Image>("backGround");
        }

        /// <summary>
        /// 指定した Dialog の型を作成し、DialogManager にセットする
        /// </summary>
        public void SetDialog<T>(string name) where T : Dialog, new()
        {
            _dialog = AddChild<T>(name); // Dialog またはその派生クラスを追加
            _dialog.SetActive(false);
        }
        public void SetBackGround(string path)
        {
            _backGround.SetTexture(path);
        }
        public override void Update()
        {
            base.Update();
            _cm.Update(SDLTimer.DeltaTime);
        }
        public void SetPeriod(bool Is)
        {
            IsPeriod = Is;
        }
        public override void SetActive(bool enable)
        {
            RunDialogEffect(0.5f, 0f, 1f);
            _cm.DelayExecute(base.SetActive, enable, 0.5f);

        }
        /// <summary>
        /// ダイアログmanagerを起動する
        /// </summary>
        public virtual void RunDialog()
        {
            _dialog.SetActive(true);
            SetActive(true);
            RunDialogEffect(0.5f, 0f, 1f);
            _cm.StartCoroutine(Conversation());
        }
        public IEnumerator RunDialogEffect(float duration, float start, float end)
        {
            float elapsedTime = 0f;
            while(elapsedTime < duration)
            {
                elapsedTime += SDLTimer.DeltaTime;
                float t = elapsedTime / duration;
                float currentScale = MathHelper.Lerp(start, end, t);
                _backGround.GetRectTransform().LocalScale = new Vector2(1f, currentScale);
                yield return null;
            }
            _backGround.GetRectTransform().LocalScale = new Vector2(1f, end);

        }
        public virtual IEnumerator Conversation()
        {
            yield return new WaitForSeconds(0.1f);
        }
        /// <summary>
        /// `Talk` を実行し、会話が終わるまで待機するコルーチン
        /// </summary>
        public IEnumerator TalkCoroutine(string message, int talkID, int iconFrame=-1)
        {
            IsTalking = true;
            _dialog.Talk(message, talkID, iconFrame); // 会話を開始

            while (!_dialog.GetPeriodTalk()) // `_isTalking` が `false` になるまで待機
            {
                yield return null;
            }
            IsTalking = false;
        }
    }
}
