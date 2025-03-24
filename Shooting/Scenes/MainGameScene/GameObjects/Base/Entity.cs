using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Manager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base
{
    public enum EntityType
    {
        Physics,
        Energy,
        None
    }
    public class Entity : GameObject
    {
        public EntityType entityType;
        private Collider _collider;
        private Sprite _sprite;
        private Health _health;
        private CoroutineManager _coroutineManager = new CoroutineManager();
        public Entity() { }

        public override void Load()
        {
            base.Load();
            entityType = EntityType.Physics;
            _collider = AddComponent<Collider>();
            _collider.SetType(ColliderType.Circle);
            _collider.SetRadius(30);
            _collider.SetSize(new OpenTK.Mathematics.Vector2(100));
            _collider.SetCollisionEnter(OnCollision);
            _sprite = AddComponent<Sprite>();
            _health = AddComponent<Health>();
            _health.SetOnDead(OnDead);
        }
        public virtual void OnDead()
        {

        }
        public virtual void OnChangeType()
        {

        }
        public EntityType GetEntityType()
        {
            return entityType;
        }
        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
        }

        public virtual void OnCollision(Collider a, Collider b)
        {
        }
        public virtual Coroutine StartCoroutine(IEnumerator action)
        {
            return _coroutineManager.StartCoroutine(action);
        }
        public virtual void StopCoroutine(Coroutine action)
        {
            _coroutineManager.StopCoroutine(action);
        }
        public void DelayExecute(Action action, float delay)
        {
            _coroutineManager.DelayExecute(action, delay);
        }
        public void DelayExecute(Action<bool> action, bool arg, float delay)
        {
            _coroutineManager.DelayExecute(action, arg, delay);
        }
        public void StopAllCoroutines()
        {
            _coroutineManager.StopAllCoroutines();
        }
        public void SetInvincible(bool trigger)
        {
            _health.IsInvincible = trigger;
        }
    }
}
