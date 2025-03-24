using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;
using System.Security.AccessControl;
using System.Runtime.InteropServices;

namespace GameLib_CS.GameLib.Scenes._Renderer
{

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
        Flash = 1,       // 点滅 (ダメージフラッシュ)
        Fire = 2,        // 炎のように揺れる
        Wave = 3,        // 水面のように波打つ
        Ghost = 4,       // 幽霊のようにゆらぐ
        Scanline = 5,    // CRT風スキャンライン
        Glitch = 6,      // グリッチ（ノイズ）
        Aura = 7,        // エネルギーフィールド（オーラ）
        Pixelation = 8   // ピクセル化（ドットを大きくする）
    }
    // ※ InstanceData にシリアル番号を追加（余分なパディングで合計144バイト = 16*9）
    [StructLayout(LayoutKind.Sequential)]
    public struct InstanceData
    {
        public Matrix4 Model;          // 64バイト
        public Vector4 Color;          // 16バイト (offset 64)
        public Vector4 UV;             // 16バイト (offset 80)
        public Vector2 EffectFlags;    // 8  バイト (offset 96)
        public float Intensity;        // 4  バイト (offset 104)
        public Vector2 PixelSize;      // 8  バイト (offset 108)
        public Vector2 ImageSize;      // 8  バイト (offset 116)
        public int Serial;             // 4  バイト (offset 124)
        private Vector3 _padding;      // 12 バイト (offset 128) → 合計144バイト
    }
    public class ImageRenderer
    {
        
        private struct InstanceEntry
        {
            public Texture Texture;
            public InstanceData Data;
        }

        private readonly int _vao, _vbo, _ebo, _instanceVBO;
        private readonly Shader _shader;
        private readonly int _instanceStride = Marshal.SizeOf<InstanceData>();
        private readonly int _vec4Size = Vector4.SizeInBytes;

        private readonly float[] _vertices;
        private readonly int[] _indices = { 0, 1, 2, 2, 3, 0 };

        // テクスチャごとに描画インスタンスを分ける
        private readonly Dictionary<Texture, List<InstanceData>> _instanceMap = new();

        // ここでは追加順を保持するリストを使用
        private readonly List<InstanceEntry> _instanceEntries = new();

        private int _width, _height;

        // グローバルなシリアル番号カウンター
        private static int _instanceCounter = 0;

        public ImageRenderer(Shader shader, int width, int height)
        {
            GL.Enable(EnableCap.DebugOutput);
            GL.DebugMessageCallback(DebugCallback, IntPtr.Zero);
            _shader = shader;
            _width = width;
            _height = height;

            // 頂点中心を (0,0) にする
            _vertices = new float[]
            {
    -width / 2f, -height / 2f, 0f, 0f, 1f,
     width / 2f, -height / 2f, 0f, 1f, 1f,
     width / 2f,  height / 2f, 0f, 1f, 0f,
    -width / 2f,  height / 2f, 0f, 0f, 0f
            };

            _vao = GL.GenVertexArray();
            GL.BindVertexArray(_vao);

            _vbo = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

            _ebo = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(int), _indices, BufferUsageHint.StaticDraw);

            int stride = sizeof(float) * 5;
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, stride, sizeof(float) * 3);
            GL.EnableVertexAttribArray(1);

            // インスタンスVBOの生成とデータ確保
            _instanceVBO = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _instanceVBO);
            GL.BufferData(BufferTarget.ArrayBuffer, 10000 * _instanceStride, IntPtr.Zero, BufferUsageHint.DynamicDraw);

            // --- Model Matrix (mat4) を location 2～5 に割り当て ---
            for (int i = 0; i < 4; i++)
            {
                GL.VertexAttribPointer(2 + i, 4, VertexAttribPointerType.Float, false, _instanceStride, i * _vec4Size);
                GL.EnableVertexAttribArray(2 + i);
                GL.VertexAttribDivisor(2 + i, 1);
            }

            // --- Color (vec4) を location 6 ---
            GL.VertexAttribPointer(6, 4, VertexAttribPointerType.Float, false, _instanceStride, 4 * _vec4Size);
            GL.EnableVertexAttribArray(6);
            GL.VertexAttribDivisor(6, 1);

            // --- UV (vec4) を location 7 ---
            // オフセット：4*vec4 (Color)の後、つまり 64 + 16 = 80 バイト
            GL.VertexAttribPointer(7, 4, VertexAttribPointerType.Float, false, _instanceStride, 5 * _vec4Size);
            GL.EnableVertexAttribArray(7);
            GL.VertexAttribDivisor(7, 1);

            // --- EffectFlags (vec2) を location 8 ---
            // オフセット：UVは vec4 なので 16 バイト。よって 5 * _vec4Size + 16 = 80 + 16 = 96 バイト
            GL.VertexAttribPointer(8, 2, VertexAttribPointerType.Float, false, _instanceStride, 5 * _vec4Size + 16);
            GL.EnableVertexAttribArray(8);
            GL.VertexAttribDivisor(8, 1);

            // --- Intensity (float) を location 9 ---
            // オフセット：96 (EffectFlags開始) + 8 (EffectFlagsサイズ) = 104 バイト
            GL.VertexAttribPointer(9, 1, VertexAttribPointerType.Float, false, _instanceStride, 5 * _vec4Size + 16 + Vector2.SizeInBytes);
            GL.EnableVertexAttribArray(9);
            GL.VertexAttribDivisor(9, 1);

            // --- PixelSize (vec2) を location 10 ---
            // オフセット：104 + 4 (Intensityサイズ) = 108 バイト
            GL.VertexAttribPointer(10, 2, VertexAttribPointerType.Float, false, _instanceStride, 5 * _vec4Size + 16 + Vector2.SizeInBytes + sizeof(float));
            GL.EnableVertexAttribArray(10);
            GL.VertexAttribDivisor(10, 1);

            // --- ImageSize (vec2) を location 11 ---
            // オフセット：108 + 8 (PixelSizeサイズ) = 116 バイト
            GL.VertexAttribPointer(11, 2, VertexAttribPointerType.Float, false, _instanceStride, 5 * _vec4Size + 16 + Vector2.SizeInBytes + sizeof(float) + Vector2.SizeInBytes);
            GL.EnableVertexAttribArray(11);
            GL.VertexAttribDivisor(11, 1);

            GL.BindVertexArray(0);
        }

        // インスタンスを登録（追加順を保持）
        public void AddInstance(
            string texturePath,
            Matrix4 model,
            Color4 color,
            Vector2 uvMin,
            Vector2 uvMax,
            FadeType fadeType,
            EffectType effectType,
            float intensity,
            Vector2 size,
            Vector2 pixelSize
        )
        {
            var texture = TextureManager.Instance.LoadTexture(texturePath, _width, _height);
            if (texture == null) Console.WriteLine("[ImageRenderer] Loadに失敗した。");
            InstanceData data = new InstanceData
            {
                Model = model,
                Color = new Vector4(color.R, color.G, color.B, color.A),
                UV = new Vector4(uvMin.X, uvMin.Y, uvMax.X, uvMax.Y),
                EffectFlags = new Vector2((float)fadeType, (float)effectType),
                Intensity = intensity,
                PixelSize = pixelSize,
                ImageSize = size,
                Serial = _instanceCounter++  // ここで連番を付与
            };

            _instanceEntries.Add(new InstanceEntry { Texture = texture, Data = data });
        }

        // すべてのインスタンスをクリア
        public void ClearInstances()
        {
            _instanceEntries.Clear();
        }

        // 描画時にシリアル番号順にソートしてから描画（テクスチャごとにグループ化）
        public void Render(Matrix4 projection, Matrix4 view)
        {
            if (_instanceEntries.Count == 0)
                return;

            _shader.Use();
            _shader.SetMatrix4("projection", projection);
            _shader.SetMatrix4("view", view);
            _shader.SetFloat("time", (float)SDLTimer.DeltaTime);

            // 全エントリをシリアル番号でソート（昇順＝追加された順）
            var sortedEntries = _instanceEntries.OrderBy(e => e.Data.Serial).ToList();

            // 順番通りにグループ化して描画
            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _instanceVBO);

            int i = 0;
            while (i < sortedEntries.Count)
            {
                Texture currentTexture = sortedEntries[i].Texture;
                int start = i;

                // 同じテクスチャが連続するグループを探す
                while (i < sortedEntries.Count && sortedEntries[i].Texture == currentTexture)
                {
                    i++;
                }
                int groupCount = i - start;

                // グループのデータを配列にコピー
                InstanceData[] instanceArray = new InstanceData[groupCount];
                for (int j = 0; j < groupCount; j++)
                {
                    instanceArray[j] = sortedEntries[start + j].Data;
                }

                currentTexture.Bind();
                _shader.SetInt("imageTexture", 0);

                GCHandle handle = GCHandle.Alloc(instanceArray, GCHandleType.Pinned);
                try
                {
                    IntPtr pointer = handle.AddrOfPinnedObject();
                    GL.BufferSubData(BufferTarget.ArrayBuffer,
                                     IntPtr.Zero,
                                     groupCount * _instanceStride,
                                     pointer);
                }
                finally
                {
                    handle.Free();
                }

                GL.DrawElementsInstanced(PrimitiveType.Triangles,
                                          6,
                                          DrawElementsType.UnsignedInt,
                                          IntPtr.Zero,
                                          groupCount);
            }

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindVertexArray(0);
            GL.BindTexture(TextureTarget.Texture2D, 0);

            ErrorCode finalError = GL.GetError();
            if (finalError != ErrorCode.NoError)
            {
                Console.WriteLine($"OpenGL Final Error: {finalError}");
            }
        }

        private static void DebugCallback(DebugSource source, DebugType type, int id,
                                              DebugSeverity severity, int length,
                                              IntPtr message, IntPtr userParam)
        {
            string msg = Marshal.PtrToStringAnsi(message, length);
            //Console.WriteLine($"[OpenGL] {type} ({severity}): {msg}");
        }


    }
}

