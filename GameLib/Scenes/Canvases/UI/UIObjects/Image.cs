using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes._Renderer;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using System;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects
{
    internal class Image : UIObject
    {
        private Vector2 _size;
        private string? _imagePath;
        private Color4 _color = Color4.White;
        private Vector2 _uvMin = new Vector2(0f, 0f);
        private Vector2 _uvMax = new Vector2(1f, 1f);
        private EffectType _effectType = EffectType.None;
        private FadeType _fadeType = FadeType.None;
        private float _effectIntensity = 1f;

        public override void SetScene(Scene scene)
        {
            base.SetScene(scene);
            _size = new Vector2(100, 100);
            _imagePath = "images/Base.png";
            GetRectTransform().Size = _size;
            GetRectTransform().Anchor = Anchor.TopLeft;
        }

        public void SetSize(Vector2 size, bool resize = false)
        {
            _size = size;
            GetRectTransform().Size = size;
        }

        public void SetSize(float width, float height)
        {
            SetSize(new Vector2(width, height));
        }

        public Vector2 GetSize()
        {
            return _size;
        }

        public void SetTexture(string path)
        {
            _imagePath = path;
        }

        public void SetEffect(EffectType effectType, float intensity)
        {
            _effectType = effectType;
            _effectIntensity = intensity;
        }

        public void SetUVCoordinates(Vector2 min, Vector2 max)
        {
            _uvMin = min;
            _uvMax = max;
        }

        public override void SetColor(Color4 color)
        {
            base.SetColor(color);
            _color = color;
        }

        public override Color4 GetColor()
        {
            return _color;
        }

        public override void Render(Matrix4 projection, Matrix4 view)
        {
            if (!IsActive || !IsVisible) return;
            base.Render(projection, view);

            var renderer = RendererManager.Instance.GetImageRenderer();
            //renderer.SetEffect(_effectType, _effectIntensity);
            renderer.AddInstance(_imagePath, GetRectTransform().GetMatrix4(), _color,_uvMin, _uvMax, _fadeType,_effectType, _effectIntensity,_size , new Vector2(100/1, 100/1));
        }
    }
}
