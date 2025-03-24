using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.Obstacles
{
    internal class Wall : GameObject
    {
        private Sprite _sprite;
        private Collider _collider;
        public override void Load()
        {
            base.Load();
            _sprite = AddComponent<Sprite>();
            _collider = AddComponent<Collider>();
            _collider.IsObstacle = true;
        }
        public void SetColliderSize(Vector2 size)
        {
            _collider.SetSize(size);
        }
        public void SetSpriteSize(Vector2 size)
        {
            _sprite.SetSize(size, false);
        }
        public void SetSize(Vector2 size)
        {
            SetColliderSize(size);
            SetSpriteSize(size);
        }
        public Vector2 GetSize()
        {
            return _sprite.GetSize();
        }
    }
}
