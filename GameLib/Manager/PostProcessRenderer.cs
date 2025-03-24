using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Audio.OpenAL;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System.Collections;


namespace GameLib_CS.GameLib.Manager
{
    internal class PostProcessRenderer
    {

        private static PostProcessRenderer _instance;
        public static PostProcessRenderer Instance => _instance ??= new PostProcessRenderer();

        public enum FadeType
        {
            None = 0,         // 通常 (フェードなし)
            PixelFade = 1,    // ドットごとに消える
            NoiseFade = 2,    // ノイズフェード
            ScanlineFade = 3, // スキャンラインフェード
            CircularFade = 4  // 円形フェードアウト
        }
        public enum EffectType
        {
            None = 0,        // 通常 (エフェクトなし)
            Pixelation = 1,  // ピクセル化（ドットを大きくする）
            Grayscale = 2,   // グレースケール
            Invert = 3,      // ネガ反転
            ChromaticAberration = 4, // 色収差
            Blur = 5,        // ブラー
            Sepia = 6,       // セピア
            Scanline = 7,    // CRTスキャンライン
            Glitch = 8,      // グリッチ
            Psychedelic = 9, // サイケデリックカラー
            Distortion = 10, // 歪み
            NightVision = 12, // 暗視ゴーグル風
            Fade = 13,       // フェードイン・フェードアウト
            Shake = 14       // 画面揺れ
        }


        CoroutineManager _coroutineManager = new CoroutineManager();
        private int _fbo, _screenTexture, _rbo, _vao, _vbo;
        private Shader _postProcessShader;
        private int _width, _height;
        private bool _enabled;
        private EffectType _effectType = EffectType.None;  // 0 = エフェクトなし
        private FadeType _fadeType = FadeType.None;
        private float _intensity = 1.0f;
        private Vector2 _pixelSize = new Vector2(1.0f / 640, 1.0f / 480);
        private Color4 _tintColor = new Color4(1.0f, 1.0f, 1.0f, 1.0f);
        public Color4 GetColor() => _tintColor;

        private float[] _quadVertices = {
            // 頂点座標 (NDC)    // UV座標
            -1.0f,  1.0f,  0.0f, 0.0f, 1.0f,  // 左上
            -1.0f, -1.0f,  0.0f, 0.0f, 0.0f,  // 左下
             1.0f, -1.0f,  1.0f, 1.0f, 0.0f,  // 右下
            -1.0f,  1.0f,  0.0f, 0.0f, 1.0f,  // 左上
             1.0f, -1.0f,  1.0f, 1.0f, 0.0f,  // 右下
             1.0f,  1.0f,  1.0f, 1.0f, 1.0f   // 右上
        };

        public void Initialize(int width, int height)
        {
            _width = width;
            _height = height;
            _pixelSize = new Vector2(10.0f / _width, 10.0f / _height);

            // **FBOの作成**
            _fbo = GL.GenFramebuffer();
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, _fbo);

            // **テクスチャの作成 (画面キャプチャ用)**
            _screenTexture = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, _screenTexture);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgb, width, height, 0, PixelFormat.Rgb, PixelType.UnsignedByte, IntPtr.Zero);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            GL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, TextureTarget.Texture2D, _screenTexture, 0);

            // **RBO (深度バッファ)**
            _rbo = GL.GenRenderbuffer();
            GL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, _rbo);
            GL.RenderbufferStorage(RenderbufferTarget.Renderbuffer, RenderbufferStorage.Depth24Stencil8, width, height);
            GL.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthStencilAttachment, RenderbufferTarget.Renderbuffer, _rbo);

            if (GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer) != FramebufferErrorCode.FramebufferComplete)
                throw new Exception("FBOのセットアップに失敗");

            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);

            // **フルスクリーンクアッド**
            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();
            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, _quadVertices.Length * sizeof(float), _quadVertices, BufferUsageHint.StaticDraw);

            // **頂点**
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // **UV**
            GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            GL.BindVertexArray(0);

            // **シェーダーのロード**
            _postProcessShader = ShaderManager.Instance.LoadShader("shaders/postprocess.vert", "shaders/postprocess.frag");
        }

        public void SetEnabled(bool enabled)
        {
            _enabled = enabled;
        }
        public void StartRender()
        {
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, _fbo);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        }

        public void EndRender()
        {
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        }

        public void ApplyPostProcess()
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            _postProcessShader.Use();
            _postProcessShader.SetInt("effectType", (int)_effectType);
            _postProcessShader.SetInt("fadeType", (int)_fadeType);
            _postProcessShader.SetFloat("intensity", _intensity);
            _postProcessShader.SetVector2("pixelSize", _pixelSize);
            _postProcessShader.SetVector4("tintColor", new Vector4(_tintColor.R, _tintColor.G, _tintColor.B, _tintColor.A));

            GL.BindTexture(TextureTarget.Texture2D, _screenTexture);
            GL.BindVertexArray(_vao);
            GL.DrawArrays(PrimitiveType.Triangles, 0, 6);
            GL.BindVertexArray(0);
        }
        public void SetTintColor(Color4 color)
        {
            _tintColor = color;
        }
        public void SetEffect(EffectType effectType, float intensity)
        {
            _effectType = effectType;
            _intensity = intensity;
        }
        public void SetFade(FadeType fadeType, float intensity)
        {
            _fadeType = fadeType;
            _intensity = intensity;
        }
        /// <summary>
        /// エフェクトの強度をスムーズに変更する
        /// </summary>
        public void SmoothSetEffect(EffectType effectType, float start, float end, float duration, Func<float, float> easingFunction)
        {
            _effectType = effectType;
            _coroutineManager.StartCoroutine(SmoothEffect(start, end, duration, easingFunction));
        }
        public void SmoothSetTintColor(Color4 start, Color4 end, float duration, Func<float, float> easingFunction)
        {
            _coroutineManager.StartCoroutine(SmoothColor(start, end, duration, easingFunction));
        }
        private IEnumerator SmoothColor(Color4 start, Color4 end, float duration, Func<float, float> easingFunction)
        {
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                float easedT = easingFunction(t);
                _tintColor = new Color4(
                    MathHelper.Lerp(start.R, end.R, easedT),
                    MathHelper.Lerp(start.G, end.G, easedT),
                    MathHelper.Lerp(start.B, end.B, easedT),
                    MathHelper.Lerp(start.A, end.A, easedT)
                );

                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }

            _tintColor = end;
        }
        /// <summary>
        /// イージングを使ってエフェクトの強度を変化させる
        /// </summary>
        private IEnumerator SmoothEffect(float start, float end, float duration, Func<float, float> easingFunction)
        {
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                float easedT = easingFunction(t);
                _intensity = start + (end - start) * easedT;

                elapsedTime += SDLTimer.DeltaTime;
                yield return null;
            }

            _intensity = end;
        }
        public void Update()
        {
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }

        public void Resize(int width, int height)
        {
            _width = width;
            _height = height;
            _pixelSize = new Vector2(10.0f / _width, 10.0f / _height);

            GL.BindTexture(TextureTarget.Texture2D, _screenTexture);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgb, _width, _height, 0, PixelFormat.Rgb, PixelType.UnsignedByte, IntPtr.Zero);
            GL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, _rbo);
            GL.RenderbufferStorage(RenderbufferTarget.Renderbuffer, RenderbufferStorage.Depth24Stencil8, _width, _height);
        }
    }
}
