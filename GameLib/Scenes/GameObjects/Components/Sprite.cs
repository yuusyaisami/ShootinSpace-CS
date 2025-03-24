using GameLib_CS.GameLib.Scenes._Renderer;
using GameLib_CS.GameLib.Manager;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    public class Sprite : Component
    {
        private Shader _imageShader { get; set; }
        private Transform transform;
        private Vector2 _size;
        private Color4 _color = Color4.White;
        private Vector2 _uvMin = Vector2.Zero;
        private Vector2 _uvMax = Vector2.One;
        private EffectType _effect = EffectType.None;
        private FadeType _fade = FadeType.None;
        private float _intensity;
        private string? _imagePath;
        private int _layer;

        public override void SetOwner(GameObject owner)
        {
            base.SetOwner(owner);
            transform = GetOwner().GetTransform();
            transform.Anchor = Anchor.Center;
            _imageShader = ShaderManager.Instance.LoadShader("shaders/image.vert", "shaders/image.frag");
            _size = new Vector2(100, 100);
            _imagePath = "images/Base.png"; //初期パス
            
        }
        public void SetSize(Vector2 size) => _size = size;
        public void SetTexture(string path) => _imagePath = path;
        public void SetUVCoordinates(Vector2 min, Vector2 max)
        {
            _uvMin = min;
            _uvMax = max;
        }

        public void Render()
        {
            var renderer = RendererManager.Instance.GetImageRenderer();
            renderer.AddInstance(_imagePath, transform.GetMatrix4(), _color, _uvMin, _uvMax, _fade, _effect, _intensity,_size, new Vector2(200/1, 200/1));
            

        }

        public void SetSize(Vector2 size, bool resize = false)
        {
            _size = size;
            transform.Size = _size;
        }
        public Vector2 GetSize()
        {
            return _size;
        }
        public void SetFlipY(bool flip)
        {
            //ImageRenderer.SetFlipY((bool)flip);
        }
        public void SetColor(Color4 color)
        {
            _color = color;
        }
        public void SetAlpha(float alpha)
        {
            
            SetColor(new Color4(_color.R, _color.G, _color.B, alpha));
        }
        public void SetEffect(EffectType effect, float intensity)
        {
            _effect = effect;
            _intensity = intensity;
        }


        public int GetLayer()
        {
            return _layer;
        }
        public void SetLayer(int layer)
        {
            _layer = layer;
        }
        public Color4 GetColor() => _color;
    }
}
