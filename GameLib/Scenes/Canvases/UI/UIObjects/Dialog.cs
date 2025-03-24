using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using OpenTK.Mathematics;
using System.Collections;
using OpenTK.Platform.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    /// <summary>
    /// Dialogを生成するための基底クラス(これのみでは使えない)
    /// </summary>
    abstract class Dialog : UIObject
    {
        public List<(Image icon, GradationImage gradation)> talker = new List<(Image icon, GradationImage gradation)>();
        
        private RichText _text;
        private CoroutineManager _cm = new CoroutineManager();

        private InputAction _enterAction = InputManager.Instance.GetAction("Select");

        private int _numTalker = 1;
        private bool _endTalk = false;
        private bool _periodTalk = false;

        private float _disableAlpha = 0.5f;

        public override void Load()
        {
            base.Load();

            AddTalker(AddChild<Image>("icon1"), AddChild<GradationImage>("tIcon1"));
            talker[0].icon.AddComponent<ImageAnimation>();
            talker[0].gradation.SetColor(Color4.White);

            AddTalker(AddChild<Image>("icon2"), AddChild<GradationImage>("tIcon2"));
            talker[1].icon.AddComponent<ImageAnimation>();
            talker[1].gradation.SetColor(Color4.White);

            _text = AddChild<RichText>("richText");
            _text.AddComponent<TypewriterEffect>().SetOnEndEffect(OnEndTalk);
            

        }
        public void AddTalker(Image icon,  GradationImage gradation)
        {
            talker.Add((icon, gradation));
        }
        public void SetTalkerPosition(int id, Vector2 pos, Vector2 posGradation)
        {
            talker[id].icon.GetRectTransform().LocalPosition = new Vector3(pos.X, pos.Y, 0f);
            talker[id].gradation.GetRectTransform().LocalPosition = new Vector3(posGradation.X, posGradation.Y, 0f);
        }
        public void SetTalkerSize(int id, Vector2 size, Vector2 sizeGradation)
        {
            talker[id].icon.SetSize(size);
            talker[id].gradation.SetSize(sizeGradation);
        }
        public (Image icon, GradationImage gradation) GetTalker(int talkerID)
        {
            return talker[talkerID];
        }
        public void SetText(string text)
        {
            _text.SetText(text);
            _text.AddComponent<TypewriterEffect>().StartAnimation();
        }
        public void SetTextPos(Vector2 pos, Vector2 size)
        {
            _text.GetRectTransform().LocalPosition = new Vector3(pos.X, pos.Y, 0f);
            _text.SetSize(size);
        }
        public void Talk(string text, int talkerID=-1, int iconFrame=-1)
        {
            
            _endTalk = false;
            _periodTalk = false; 
            SetText(text);
            EnableTalker(true, talkerID);
            AllEnableTalker(false, talkerID);
            SetIconFrame(talkerID, iconFrame);
        }
        public bool GetPeriodTalk()
        {
            return _periodTalk;
        }


        public void SetIconFrame(int talkerID, int iconFrame)
        {
            if (iconFrame < 0) return;
            talker[talkerID].icon.GetComponent<ImageAnimation>().SetFrameUV(iconFrame);
        }
        public void EnableTalker(bool enable, int talkerID)
        {
            if(talkerID < 0 || talkerID >= talker.Count) return;
            if (enable && talker[talkerID].gradation.GetAlpha() != 1.0f)
            {
                talker[talkerID].icon.SetActive(true);
                talker[talkerID].gradation.FadeAlpha(_disableAlpha, 1.0f, 0.5f);
            }
            else if (!enable && talker[talkerID].gradation.GetAlpha() != _disableAlpha)
            {
                talker[talkerID].icon.SetActive(false);
                talker[talkerID].gradation.FadeAlpha(1.0f, _disableAlpha, 0.5f);
            }
        }
        /// <summary>
        /// exceptTalker以外のエナブルを変える
        /// </summary>
        /// <param name="enable"></param>
        /// <param name="ExceptTalkerID"></param>
        public void AllEnableTalker(bool enable, int exceptTalkerID)
        {
            if (exceptTalkerID < 0 || exceptTalkerID >= talker.Count) return;
            for (int i = 0; i < talker.Count; i++)
            {
                if (exceptTalkerID == i) continue;
                EnableTalker(enable, i);
            }
        }
        public override void Update()
        {
            base.Update();
            if (_enterAction.IsReleased)
            {
                if (_endTalk)
                {
                    _periodTalk = true;
                }
                else
                {
                    _text.GetComponent<TypewriterEffect>().ForceEndAnimation();
                }
            }
        }
        private void OnEndTalk()
        {
            _endTalk = true ;
        }

        public RichText GetRichText()
        {
            return _text;
        }
    }
}
