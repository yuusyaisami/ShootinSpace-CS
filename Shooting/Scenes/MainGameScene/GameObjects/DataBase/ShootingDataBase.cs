
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.DataBase
{
    internal class ShootingDataBase
    {
        private static ShootingDataBase _instance;
        public static ShootingDataBase Instance => _instance ??= new ShootingDataBase();

        private Dictionary<string, BulletData> _bullets;

        public BulletData GetBulletData(string name)
        {
            return _bullets[name].Clone();
        }
        public void SetBulletData(BulletData data)
        {
            _bullets[data.Name] = data;
        }
        public void InitDataBase()
        {
            InitBulletData();
        }
        public void InitBulletData()
        {
            _bullets = new Dictionary<string, BulletData>();
            SetBulletData(new BulletData("testBullet1", 10f));
        }
    }

    
}
