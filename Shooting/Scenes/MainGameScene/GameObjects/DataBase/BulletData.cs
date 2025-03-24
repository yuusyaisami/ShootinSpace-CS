using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.DataBase
{
    // 基底バレットデータを収容する場所です。
    public class BulletData
    {
        public BulletData(string name, float damage) 
        {
            Name = name;
            Damage = damage;
        }
        public string Name;
        public float Damage = 10f;
        public float Speed = 700f;
        public string BulletName = "Normal1";
        public BulletData Clone()
        {
            BulletData bullet = new BulletData(Name, Damage);
            bullet.Speed = Speed;
            bullet.BulletName = BulletName;
            return bullet;
        }
    }
}
