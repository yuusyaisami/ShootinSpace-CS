using StbImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Graphics.OpenGL4;

namespace GameLib_CS.GameLib.Scenes._Renderer
{
    public enum Anchor
    {
        TopLeft,    // 左上 (0,0)
        TopCenter,  // 上中央 (0.5,0)
        TopRight,   // 右上 (1,0)
        MiddleLeft, // 中央左 (0,0.5)
        Center,     // 中央 (0.5,0.5)
        MiddleRight,// 中央右 (1,0.5)
        BottomLeft, // 左下 (0,1)
        BottomCenter,// 下中央 (0.5,1)
        BottomRight // 右下 (1,1)
    }

    public class Texture : IDisposable
    {
        public int ID { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        private bool _ownsTexture = true;
        public enum TextureFilteringMode
        {
            Linear,  // 通常のリニア補間
            Nearest  // ドット絵用の最近傍補間（ぼやけない）
        }

        public void SetFilteringMode(TextureFilteringMode mode)
        {
            GL.BindTexture(TextureTarget.Texture2D, ID);

            if (mode == TextureFilteringMode.Linear)
            {
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            }
            else if (mode == TextureFilteringMode.Nearest)
            {
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            }

            GL.BindTexture(TextureTarget.Texture2D, 0);
        }


        public Texture(string path)
        {
            Console.WriteLine($"Loading image: {Path.GetFullPath(path)}");

            using var stream = File.OpenRead(path);
            ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

            Width = image.Width;
            Height = image.Height;

            if (ID == 0)
            {
                ID = GL.GenTexture();
                GL.BindTexture(TextureTarget.Texture2D, ID);
                GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, Width, Height, 0,
                              PixelFormat.Rgba, PixelType.UnsignedByte, IntPtr.Zero);
            }

            // **データの更新は `glTexSubImage2D()` を使用**
            GL.TexSubImage2D(TextureTarget.Texture2D, 0, 0, 0, Width, Height,
                             PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);

            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);
            SetFilteringMode(TextureFilteringMode.Nearest);

            GL.BindTexture(TextureTarget.Texture2D, 0);
        }
       

        public Texture(int textureId, int width, int height, bool ownsTexture = true)
        {
            ID = textureId;
            Width = width;
            Height = height;
            _ownsTexture = ownsTexture;
        }



        public void Bind()
        {
            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, ID);
        }

        /// <summary>
        /// OpenGLのテクスチャを解放
        /// </summary>
        public void Dispose()
        {

                GL.DeleteTexture(ID);
                Console.WriteLine($"[Texture] 解放: {ID}");

        }

        private static ImageResult LoadResizedImage(string path, int targetWidth, int targetHeight)
        {
            using (var stream = File.OpenRead(path))
            {
                ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
                if (image.Width == targetWidth && image.Height == targetHeight)
                {
                    return image;
                }
                Console.WriteLine($"画像リサイズ: {image.Width}x{image.Height} → {targetWidth}x{targetHeight}");
                return ResizeImage(image, targetWidth, targetHeight);
            }
        }

        private static ImageResult ResizeImage(ImageResult image, int newWidth, int newHeight)
        {
            byte[] newData = new byte[newWidth * newHeight * 4];
            float xRatio = (float)image.Width / newWidth;
            float yRatio = (float)image.Height / newHeight;

            for (int y = 0; y < newHeight; y++)
            {
                for (int x = 0; x < newWidth; x++)
                {
                    float gx = x * xRatio;
                    float gy = y * yRatio;
                    int gxi = (int)gx;
                    int gyi = (int)gy;

                    int srcIndex = (gyi * image.Width + gxi) * 4;
                    int destIndex = (y * newWidth + x) * 4;

                    int nextX = Math.Min(gxi + 1, image.Width - 1);
                    int nextY = Math.Min(gyi + 1, image.Height - 1);

                    int srcIndexRight = (gyi * image.Width + nextX) * 4;
                    int srcIndexBottom = (nextY * image.Width + gxi) * 4;
                    int srcIndexBottomRight = (nextY * image.Width + nextX) * 4;

                    float wx = gx - gxi;
                    float wy = gy - gyi;

                    for (int i = 0; i < 4; i++)
                    {
                        float top = (1 - wx) * image.Data[srcIndex + i] + wx * image.Data[srcIndexRight + i];
                        float bottom = (1 - wx) * image.Data[srcIndexBottom + i] + wx * image.Data[srcIndexBottomRight + i];
                        newData[destIndex + i] = (byte)((1 - wy) * top + wy * bottom);
                    }
                }
            }

            return new ImageResult { Width = newWidth, Height = newHeight, Data = newData };
        }
    }

}
