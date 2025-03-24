using System;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using OpenTK.Graphics.OpenGL4;
using System.Runtime.InteropServices;

namespace GameLib_CS.GameLib.Scenes._Renderer
{

    public struct Character
    {
        public int TextureID;
        public Vector2 Size;
        public Vector2 Bearing;
        public float Advance;
    }

    // インスタンスエントリ：各インスタンスに対応するテクスチャとデータ
    public struct InstanceEntry
    {
        public Texture Texture;
        public InstanceData Data;
    }

    public class TextRenderer
    {
        // テキスト描画用パラメータ
        private Matrix4 _model = Matrix4.Identity;

        private string _text;
        private string _fontPath;
        private float _fontSize;
        private Color4 _color;
        private Anchor _anchor;
        private FadeType _fadeType;
        private EffectType _effectType;
        private float _intensity;
        private float _pixelSize;
        
        private Vector2 _scale = new Vector2(1f, 1f);

        // FBO・テクスチャ生成用フィールド
        private int _fbo = 0;
        private int _textTexture = 0;
        
        private Vector2 _textImageSize; // 生成されたテキスト画像のサイズ

        // キャッシュ用：テキストが変化したら再生成する
        private string _cachedText = "";

        public TextRenderer(string fontPath, float fontSize, Color4 color)
        {
            _fontPath = fontPath;
            _fontSize = fontSize;
            
            _color = color;
            _anchor = Anchor.TopLeft;
            _fadeType = FadeType.None;
            _effectType = EffectType.None;
            _intensity = 1f;
            _pixelSize = 10f;
            _text = "";

            // FBOやテクスチャは必要になったときに生成する
        }

        /// <summary>
        /// 簡単なテキスト測定（横一列、Advance 値の合計で計算）
        /// </summary>
        private Vector2 MeasureText(string text)
        {
            float width = 0;
            foreach (char c in text)
            {
                Character ch = FontManager.Instance.GetCharacter(c, _fontPath, _fontSize, 1);
                width += ch.Advance;
            }
            float height = FontManager.Instance.GetLineHeight(_fontPath, _fontSize);
            return new Vector2(width, height);
        }
        public Vector2 GetTextSize() => MeasureText(_text);

        /// <summary>
        /// FBO に対してテキストを描画する（ここは実装例。FontManager や独自のライブラリを使って描画してください）
        /// </summary>
        private void RenderTextToCurrentFBO(string text)
        {
            // 例：FontManager にテキスト描画を依頼
            foreach(char c in text)
            {
                Texture ch = FontManager.Instance.GetOrCreateGlyphTexture(c, _fontPath, _fontSize);
                // ここで ch.TextureID などを使って描画処理を行う
            }
        }

        public void Render()
        {
            ImageRenderer imageRenderer = RendererManager.Instance.GetImageRenderer();

            float cursorX = 0f;
            float lineHeight = FontManager.Instance.GetLineHeight(_fontPath, _fontSize);

            foreach (char c in _text)
            {
                Texture tex = FontManager.Instance.GetOrCreateGlyphTexture(c, _fontPath, _fontSize);
                Character ch = FontManager.Instance.GetCharacter(c, _fontPath, _fontSize);
                float baseline = FontManager.Instance.GetLineHeight(_fontPath, _fontSize);

                Matrix4 model =
                    Matrix4.CreateScale(_scale.X, _scale.Y, 1f) *
                    Matrix4.CreateTranslation(cursorX, -lineHeight / 2 - (ch.Size.Y / 2) - ch.Bearing.Y, 0f) *
                    _model;

                model = Matrix4.CreateTranslation(0f, 0f, 0f) * model;

                imageRenderer.AddInstance(
                    texturePath: $"{FontManager.Instance.GetGlyphKey(c, _fontPath, _fontSize)}",
                    model: model,
                    color: _color,
                    uvMin: new Vector2(0f, 0f),
                    uvMax: new Vector2(1f, 1f),
                    fadeType: _fadeType,
                    effectType: _effectType,
                    intensity: _intensity,
                    size: ch.Size,
                    pixelSize: new Vector2(_pixelSize)
                );
                Console.WriteLine($"'{c}' => BearingX: {ch.Bearing.X}, BearingY: {ch.Bearing.Y}, Size.X: {ch.Size.X}, Size.Y: {ch.Size.Y}, Advance: {ch.Advance}");

                cursorX += ch.Advance + ch.Bearing.X / 2f;

            }

        }
        public Vector2 GetOffset(Anchor anchor)
        {
            return anchor switch
            {
                Anchor.TopLeft => new Vector2(0f, 1f),
                Anchor.TopCenter => new Vector2(0.5f, 1f),
                Anchor.TopRight => new Vector2(1f, 1f),
                Anchor.MiddleLeft => new Vector2(0f, 0.5f),
                Anchor.Center => new Vector2(0.5f, 0.5f),
                Anchor.MiddleRight => new Vector2(1f, 0.5f),
                Anchor.BottomLeft => new Vector2(0f, 0f),
                Anchor.BottomCenter => new Vector2(0.5f, 0f),
                Anchor.BottomRight => new Vector2(1f, 0f),
                _ => Vector2.Zero
            };
        }

        // 各種セッター
        public void SetText(string text)
        {
            _text = text;
        }
        public void SetAnchor(Anchor anchor)
        {
            _anchor = anchor;
        }
        public void SetModel(Matrix4 model)
        {
            _model = model;
        }
        public void SetFade(FadeType fade, float intensity)
        {
            _fadeType = fade;
            _intensity = intensity;
        }
        public void SetColor(Color4 color)
        {
            _color = color;
        }
        /// <summary>
        /// フリップをしたい場合に使う(非推奨 スケーリングとして使う)
        /// </summary>
        /// <param name="scale"></param>
        public void SetScale(Vector2 scale)
        {
            _scale = scale;
        }
        public Color4 GetColor() => _color;
        public void SetEffect(EffectType effect, float intensity, float pixelSize = -1.0f)
        {
            _effectType = effect;
            _intensity = intensity;
            if (pixelSize != -1.0f)
                _pixelSize = pixelSize;
        }
        public void SetFontSize(float fontSize)
        {
            _fontSize = fontSize;
            FontManager.Instance.LoadFont(_fontPath, _fontSize);
        }
        public void SetFont(string fontPath)
        {
            _fontPath = fontPath;
            FontManager.Instance.LoadFont(_fontPath, _fontSize);
        }
    }
}