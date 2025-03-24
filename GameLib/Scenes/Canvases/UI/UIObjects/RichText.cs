using System;
using System.Collections.Generic;
using GameLib_CS.GameLib.Scenes._Renderer;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using Steamworks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    internal class RichText : UIObject
    {
        private List<Text> _texts = new List<Text>();
        private int fontSize = 48;
        private int charSpacing = 2;    // 文字間のスペース（横方向）
        private int lineSpacing = 5;    // 行間のスペース（縦方向）
        private Vector2 _size = new Vector2(1920, 1080);
        private string _text;
        private Vector2 _autoSize;
        

        public override void Load()
        {
            base.Load();
        }
        public List<Text> GetTexts()
        {
            return _texts;
        }
        public List<TextEffectComponent> GetTextEffects()
        {
            return GetComponents<TextEffectComponent>();
        }

        public void SetSize(Vector2 size)
        {
            _size = size;
            SetText(_text);
        }

        public void SetFontSize(int fontSize)
        {
            this.fontSize = fontSize;
            SetText(_text);
        }

        public Vector2 GetSize()
        {
            return _size;
        }

        public void SetText(string text)
        {
            if (text == null) return;

            _text = text;
            RemoveAllChild();
            _texts.Clear();

            float cursorX = 0f;
            float cursorY = 0f;

            float maxX = 0f;
            float maxY = 0f;

            foreach (char c in text)
            {
                if (c == '\n' || cursorX + fontSize > _size.X)
                {
                    maxX = Math.Max(maxX, cursorX);
                    cursorX = 0f;
                    cursorY += fontSize + lineSpacing;
                    maxY = Math.Max(maxY, cursorY);
                    if (c == '\n') continue;
                }

                Text charText = AddChild<Text>($"char_{_texts.Count}");
                charText.SetFontSize(fontSize);
                charText.SetColor(GetColor());
                charText.SetLayer(GetLayer());
                charText.SetText(c.ToString());

                charText.GetRectTransform().LocalPosition = new Vector3(cursorX, cursorY, 0f);
                _texts.Add(charText);

                cursorX += charText.GetSize().X + charSpacing;
            }
            maxX = Math.Max(maxX, cursorX);
            maxY = Math.Max(maxY, cursorY);
            _autoSize = new Vector2(maxX, maxY + fontSize);
            GetRectTransform().Size = _autoSize;
        }
        public Vector2 GetAutoSize()
        {
            return _autoSize;
        }
        public void ExecuteEffects()
        {
            foreach(TextEffectComponent effect in GetTextEffects())
            {
                effect.StopAnimation();
                effect.StartAnimation();
            }
        }
        public void SetEffect(EffectType effect, float intensity)
        {
            foreach(Text text in _texts)
            {
                text.SetEffect(effect, intensity);
            }
        }
        public void SetFade(FadeType fade, float intensity)
        { 
            foreach(Text text in _texts)
            {
                text.SetFade(fade, intensity);
            }
        }
    }
}
