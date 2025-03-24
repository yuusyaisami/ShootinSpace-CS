using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.DataBase;
using OpenTK.Mathematics;
using Steamworks;
using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories
{
    internal class BulletFactory
    {
        private int _id = 0;
        private static BulletFactory _instance;
        public static BulletFactory Instance => _instance ??= new BulletFactory();

        private Dictionary<string, Type> _bulletDic = new Dictionary<string, Type>();

        public void Register<T>(string name) where T : Bullet, new()
        {
            if (!_bulletDic.ContainsKey(name))
            {
                _bulletDic[name] = typeof(T);
            }
        }



        // バレットデータからBulletObjectを生成するクラス (今後増える種類に対応するため)
        public Bullet CreateBullet(GameObject parent, BulletData data, Vector2 direction=default)
        {
            if (direction == default) direction = new Vector2(1, 0);
            Bullet bullet;
            if (data.BulletName == "" || data.BulletName == null)
            {
                bullet = parent.GetScene().AddGameObject<Bullet>($"{parent.Name}Bullet{_id++}");
            }
            else if (_bulletDic.TryGetValue(data.BulletName, out Type bulletType))
            {
                bullet = (Bullet)Activator.CreateInstance(bulletType);
                bullet.Name = $"{parent.Name}Bullet{_id++}";
                parent.GetScene().AddGameObject(bullet);
            }
            else
            {
                throw new Exception($"Bullet type '{data.BulletName}' is not registered in BulletFactory.");
            }


            bullet.SetDamage(data.Damage);
            bullet.SetOwner((Entity)parent); // ゲームオブジェクトとしては親はいないがデータとしては持っている。
            bullet.SetSpeed(data.Speed);
            bullet.SetDirection(direction.Normalized());
            bullet.GetTransform().LocalPosition = parent.GetTransform().GlobalPosition;
            return bullet;
        }
        public Bullet CreateBullet(GameObject parent, BulletData data, float degreeAngle)
        {
            Bullet bullet;

            if (string.IsNullOrEmpty(data.BulletName))
            {
                bullet = parent.GetScene().AddGameObject<Bullet>($"{parent.Name}Bullet{_id++}");
            }
            else if (_bulletDic.TryGetValue(data.BulletName, out Type bulletType))
            {
                bullet = (Bullet)Activator.CreateInstance(bulletType);
                bullet.Name = $"{parent.Name}Bullet{_id++}";
                parent.GetScene().AddGameObject(bullet);
            }
            else
            {
                throw new Exception($"Bullet type '{data.BulletName}' is not registered in BulletFactory.");
            }

            bullet.SetDamage(data.Damage);
            bullet.SetOwner((Entity)parent);
            bullet.SetSpeed(data.Speed);
            float radianAngle = MathHelper.DegreesToRadians(degreeAngle);
            Vector2 direction = new Vector2(MathF.Cos(radianAngle), MathF.Sin(radianAngle));

            bullet.SetDirection(direction.Normalized());
            bullet.GetTransform().LocalPosition = parent.GetTransform().GlobalPosition;
            return bullet;
        }

    }
}
