using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using GameLib_CS.GameLib.Scenes._Renderer;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using StbTrueTypeSharp;
using static StbTrueTypeSharp.StbTrueType;

namespace GameLib_CS.GameLib.Manager
{
    public unsafe class FontManager
    {
        private static FontManager _instance;
        public static FontManager Instance => _instance ??= new FontManager();

        private Dictionary<string, Dictionary<float, Dictionary<char, Character>>> _fonts;
        private Dictionary<string, stbtt_fontinfo> _fontInfoCache;
        private Dictionary<string, byte[]> _fontDataCache; // **← 追加！**
        private stbtt_fontinfo _fontInfo;

        private Shader _simpleShader; // **← 追加！**

        public FontManager()
        {
            _fonts = new Dictionary<string, Dictionary<float, Dictionary<char, Character>>>();
            _fontInfoCache = new Dictionary<string, stbtt_fontinfo>();
            _fontDataCache = new Dictionary<string, byte[]>();
            _fontInfo = new stbtt_fontinfo();
            _simpleShader = ShaderManager.Instance.LoadShader("shaders/text.vert", "shaders/text.frag");
        }

        public void LoadFont(string fontPath, float fontSize)
        {
            if (!_fonts.ContainsKey(fontPath))
                _fonts[fontPath] = new Dictionary<float, Dictionary<char, Character>>();

            if (!_fonts[fontPath].ContainsKey(fontSize))
                _fonts[fontPath][fontSize] = new Dictionary<char, Character>();

            // **フォントデータをキャッシュ**
            if (!_fontDataCache.ContainsKey(fontPath))
            {
                _fontDataCache[fontPath] = File.ReadAllBytes(fontPath); // **← GC に解放されないように保存**
            }

            // **フォント情報をキャッシュ**
            if (!_fontInfoCache.ContainsKey(fontPath))
            {
                // **ポインタ用に確保**
                stbtt_fontinfo fontInfo = new stbtt_fontinfo();
                _fontInfoCache[fontPath] = fontInfo; // これなら安全！


                unsafe
                {
                    fixed (byte* fontPtr = _fontDataCache[fontPath]) // **← GC に解放されないデータを使用**
                    {
                        if (stbtt_InitFont(_fontInfoCache[fontPath], fontPtr, 0) == 0)
                            throw new Exception($"フォントの初期化に失敗: {fontPath}");
                    }
                }
            }
        }




        public Character GetCharacter(char c, string fontPath, float fontSize, int pixelStore = 1)
        {
            if (!_fonts.ContainsKey(fontPath) || !_fonts[fontPath].ContainsKey(fontSize))
                throw new Exception("フォントがロードされていません");

            if (_fonts[fontPath][fontSize].ContainsKey(c))
                return _fonts[fontPath][fontSize][c];

            stbtt_fontinfo fontInfo = _fontInfoCache[fontPath];
            float scale = stbtt_ScaleForPixelHeight(fontInfo, fontSize);

            int width, height, xoff, yoff;
            byte* bitmap = stbtt_GetCodepointBitmap(
                fontInfo, scale, scale, c, &width, &height, &xoff, &yoff);

            byte[] rgbaData = new byte[width * height * 4];
            for (int i = 0; i < width * height; i++)
            {
                byte value = ((byte*)bitmap)[i];
                rgbaData[i * 4 + 0] = 255;
                rgbaData[i * 4 + 1] = 255;
                rgbaData[i * 4 + 2] = 255;
                rgbaData[i * 4 + 3] = value;
            }

            int texture;
            GL.GenTextures(1, out texture);
            GL.BindTexture(TextureTarget.Texture2D, texture);

            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba,
                width, height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, rgbaData);

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToEdge);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);




            stbtt_FreeBitmap(bitmap, (void*)nint.Zero);

            int advanceWidth, leftBearing;
            stbtt_GetCodepointHMetrics(fontInfo, c, &advanceWidth, &leftBearing);

            Character character = new Character
            {
                TextureID = texture,
                Size = new Vector2(width, height),
                Bearing = new Vector2(xoff, yoff),
                Advance = advanceWidth * scale
            };

            _fonts[fontPath][fontSize][c] = character;
            return character;
        }

        public float GetLineHeight(string fontPath, float fontSize)
        {
            if (!_fontInfoCache.ContainsKey(fontPath))
                throw new Exception("フォントがロードされていません");

            stbtt_fontinfo fontInfo = _fontInfoCache[fontPath];
            float s = stbtt_ScaleForPixelHeight(fontInfo, fontSize);
            int ascent, descent, lineGap;
            stbtt_GetFontVMetrics(fontInfo, &ascent, &descent, &lineGap);
            return (ascent + Math.Abs(descent)) * s;
        }
        
        public string GetGlyphKey(char c, string fontPath, float fontSize)
        {
            return $"{fontPath}_{fontSize}_{(int)c}";
        }

        public Texture GetOrCreateGlyphTexture(char c, string fontPath, float fontSize)
        {
            string key = GetGlyphKey(c, fontPath, fontSize);

            // すでに登録されていれば再利用
            var tex = TextureManager.Instance.GetTextureByKey(key);
            if (tex != null)
                return tex;

            // なければ生成
            LoadFont(fontPath, fontSize); // フォント未ロードならここでロード

            Character ch = GetCharacter(c, fontPath, fontSize);
            int width = (int)Math.Ceiling(ch.Size.X);
            int height = (int)Math.Ceiling(ch.Size.Y);
            Console.WriteLine($"Character: {c}, Width: {width}, Height: {height}, TextureID: {ch.TextureID}");


            // FBO作成
            int fbo, textureId;
            GL.GenFramebuffers(1, out fbo);
            GL.Viewport(0, 0, width, height);
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);

            GL.GenTextures(1, out textureId);
            GL.BindTexture(TextureTarget.Texture2D, textureId);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, width, height, 0,
                          PixelFormat.Rgba, PixelType.UnsignedByte, IntPtr.Zero);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);

            GL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0,
                                    TextureTarget.Texture2D, textureId, 0);
            GL.ClearColor(0f, 0f, 0f, 0.5f);
            GL.Clear(ClearBufferMask.ColorBufferBit);


            _simpleShader.Use();
            Matrix4 proj = Matrix4.CreateOrthographicOffCenter(0, width, height, 0, -1, 1);
            _simpleShader.SetMatrix4("projection", proj);

            RenderGlyphToQuad(ch.TextureID, 0, 0, width, height); // ← width, height はそのままピクセル単位

            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
            GL.Viewport(0, 0, (int)WindowManager.GetWindowSize().X, (int)WindowManager.GetWindowSize().Y);
            // Texture オブジェクトを生成し、マネージャーに登録
            var texture = new Texture(textureId, width, height, true);
            TextureManager.Instance.RegisterTexture(key, texture);

            var status = GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
            if (status != FramebufferErrorCode.FramebufferComplete)
                Console.WriteLine($"[Error] FBO incomplete: {status}");

            ErrorCode err = GL.GetError();
            if (err != ErrorCode.NoError)
                Console.WriteLine($"[OpenGL] Error during glyph rendering: {err}");


            return texture;
        }
        private void RenderGlyphToQuad(int textureID, float x, float y, float width, float height)
        {
            GL.BindTexture(TextureTarget.Texture2D, textureID);
            GL.GetTexLevelParameter(TextureTarget.Texture2D, 0, GetTextureParameter.TextureWidth, out int texW);
            GL.GetTexLevelParameter(TextureTarget.Texture2D, 0, GetTextureParameter.TextureHeight, out int texH);

            float u = width / (float)texW;
            float v = height / (float)texH;

            float[] vertices = {
    x,         y,          0f, 0f,
    x + width, y,          u, 0f,
    x + width, y + height, u, v,
    x,         y + height, 0f, v
};

            int[] indices = { 0, 1, 2, 2, 3, 0 };

            int vao = GL.GenVertexArray();
            int vbo = GL.GenBuffer();
            int ebo = GL.GenBuffer();

            GL.BindVertexArray(vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(int), indices, BufferUsageHint.StaticDraw);

            GL.EnableVertexAttribArray(0); // 位置
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, sizeof(float) * 4, 0);

            GL.EnableVertexAttribArray(1); // UV
            GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, sizeof(float) * 4, sizeof(float) * 2);

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, textureID);





            GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);

            // クリーンアップ
            GL.BindVertexArray(0);
            GL.DeleteBuffer(vbo);
            GL.DeleteBuffer(ebo);
            GL.DeleteVertexArray(vao);
        }


    }

}
