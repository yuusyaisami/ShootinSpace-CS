using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes._Renderer;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    public class Text : UIObject
    {
        private TextRenderer TextRenderer { get; set; }
        private Shader _textShader;
        private Vector2 _size;
        private string _fontPath;
        private string _text;

        public override void SetScene(Scene scene)
        {
            base.SetScene(scene);
            _textShader = ShaderManager.Instance.LoadShader("shaders/text.vert", "shaders/text.frag");
            _size = new Vector2(48, 48); //仮のサイズ
            _fontPath = "fonts/DotFont.ttf";
            TextRenderer = new TextRenderer(_fontPath, _size.Y, Color4.White);
            TextRenderer.SetScale(new Vector2(1, -1));
            TextRenderer.SetAnchor(Anchor.TopLeft);
            TextRenderer.SetColor(Color4.White);
            GetRectTransform().Anchor = Anchor.TopLeft;
        }

        public void SetFontSize(float fontSize)
        {
            TextRenderer.SetFontSize(fontSize);
            _size = TextRenderer.GetTextSize();
            GetRectTransform().Size = _size;
        }
        public void SetText(string text)
        {
            _text = text;
            TextRenderer.SetText(text);
            _size = TextRenderer.GetTextSize();
            GetRectTransform().Size = _size;
        }
        public string GetText()
        {
            return _text;
        }
        public override void SetColor(Color4 color)
        {
            base.SetColor(color);
            TextRenderer.SetColor(color);
        }
        public override Color4 GetColor()
        {
            return TextRenderer.GetColor();
        }
        public void SetFont(string font) 
        {
            _fontPath = font;
            TextRenderer.SetFont(font);
        }
        public void SetEffect(EffectType effect, float intensity, float pixelSize = -1.0f)
        {
            TextRenderer.SetEffect(effect, intensity, pixelSize);
        }
        public void SetFade(FadeType fade, float intensity)
        {
            TextRenderer.SetFade(fade, intensity);
        }
        public Vector2 GetSize()
        {
            return _size;
        }

        public override void Render(Matrix4 projection, Matrix4 view)
        {
            if (!IsActive || !IsVisible) return;
            base.Render(projection, view);
            TextRenderer.SetModel(GetRectTransform().GetMatrix4());
            TextRenderer.Render();
        }

    }
}
