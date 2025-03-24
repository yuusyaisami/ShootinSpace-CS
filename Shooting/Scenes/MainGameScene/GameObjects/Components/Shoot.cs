using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.DataBase;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components
{
    public class Shoot : Component
    {
        public int ID;
        private Type _bullet; // 初期のバレット
        private CoroutineManager _coroutineManager = new CoroutineManager();
        private Color4 _color=Color4.White;
        private Vector2 _bulletSize = Vector2.Zero;
        private Vector2 _bulletOffSet;
        

        private float _speed = 500f;
        private float _damage = 10f;
        private int soundCount = 0;
        public float GetBulletSpeed() => _speed;
        public float GetDamage() => _damage;
        public void SetDamage(float damage)
        {
            _damage = damage;
        }
        private int _id=0; // バレットのID
        private string _instanceBulletName;
        public override void Load()
        {
            base.Load();
            SEManager.Instance.SetVolume("enemyShoot", 10);
        }
        public void SetBulletSpeed(float speed)
        {
            _speed = speed;
        }
        public void SetBulletSize(Vector2 size)
        {
            _bulletSize = size;
        }
        public void SetBulletSize(float size)
        {
            _bulletSize = new Vector2(size);
        }
        public void SetColor(Color4 color)
        {
            _color = color;
        }
        public void SetBulletOffSet(Vector2 offset)
        {
            _bulletOffSet = offset;
        }
        public void SetBullet<T>() where T : Bullet, new()
        {
            _bullet = typeof(T);
        }
        public virtual void Fire()
        {
            if (_bullet != null)
            {
                Bullet bullet = CreateBullet(0f);
                bullet.SetSpeed(_speed);
                if(_bulletSize != Vector2.Zero)
                {
                    bullet.GetComponent<Sprite>().SetSize(_bulletSize);
                    bullet.GetComponent<Collider>().SetRadius(_bulletSize.Y / 2f);
                }
                    
                if (_color != Color4.White)
                    bullet.GetComponent<Sprite>().SetColor(_color);
            }
        }
        public Bullet CreateBullet(float angle)
        {
            Bullet bullet = Activator.CreateInstance(_bullet) as Bullet;
            GetOwner().GetScene().AddGameObject(bullet, $"{GetOwner().Name}{ID}Bullet{_id++}");
            bullet.SetOwner((Entity)GetOwner());
            bullet.Id = _id;
            bullet.SetSpeed(_speed);
            bullet.SetDamage(_damage);
            bullet.GetTransform().LocalPosition = new Vector3(_bulletOffSet.X, _bulletOffSet.Y, 0f) + GetOwner().GetTransform().GlobalPosition;
            bullet.SetDirection(new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)));
            if (_bulletSize != Vector2.Zero)
            {
                bullet.GetComponent<Sprite>().SetSize(_bulletSize);
                bullet.GetComponent<Collider>().SetRadius(_bulletSize.Y / 2f);

            }
            if(GetOwner() is not Player)
            {
                    soundCount++;
                    if (soundCount % 3 == 0)
                    {
                        SEManager.Instance.PlaySE("enemyShoot");
                    }
            }
            
            bullet.GetComponent<Sprite>().SetColor(_color);
            return bullet;
        }
        public Bullet CreateBullet(Vector2 direction)
        {
            float angleRad = MathF.Atan2(direction.Y, direction.X); // ラジアン
            float angleDeg = MathHelper.RadiansToDegrees(angleRad); // 度数法に変換
            return CreateBullet(angleDeg);
            
        }

        public override void Update()
        {
            base.Update();
            _coroutineManager.Update(SDLTimer.DeltaTime);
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
        public void StopAllCoroutines()
        {
            _coroutineManager.StopAllCoroutines();
        }
    }
}
