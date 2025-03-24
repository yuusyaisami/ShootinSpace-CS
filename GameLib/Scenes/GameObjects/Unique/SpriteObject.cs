using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;
using System.Security.Cryptography.X509Certificates;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Unique
{ 
    public class SpriteObject : GameObject
    {
        Sprite _sprite;
        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
        }
        public Sprite GetSprite()
        {
            return _sprite;
        }
        public void SetTexture(string path)
        {
            _sprite.SetTexture(path);
        }
        public void SetSize(float width, float height)
        {
            _sprite.SetSize(new OpenTK.Mathematics.Vector2(width, height));
        }
        public void SetSize(Vector2 size)
        {
            _sprite.SetSize(size);
        }
        public void SetColor(Color4 color)
        {
            _sprite.SetColor(color);
        }
        
    }
}