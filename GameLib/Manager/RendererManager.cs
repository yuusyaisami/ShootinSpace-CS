using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Scenes._Renderer;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Manager
{
    public class RendererManager
    {
        public static readonly RendererManager Instance = new RendererManager();

        private readonly ImageRenderer _imageRenderer;
        private readonly TextRenderer _textRenderer;

        private RendererManager()
        {
            var shader = ShaderManager.Instance.LoadShader("shaders/image.vert", "shaders/image.frag");
            _imageRenderer = new ImageRenderer(shader, 1, 1);
        }

        public ImageRenderer GetImageRenderer() => _imageRenderer;
        public TextRenderer GetTextRenderer() => _textRenderer;

        public void RenderAll(Matrix4 projection, Matrix4 view)
        {
            _imageRenderer.Render(projection, view);
        }

        public void ClearInstances()
        {
            _imageRenderer.ClearInstances();
        }
    }

}
