using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using System.Collections;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies
{
    // レーザービームビビビ
    public class Targeter : Enemy
    {
        private AdvancedTargetShoot _targetShoot;
        private BurstShoot _burstShoot;
        public override void Load()
        {
            base.Load();
            _targetShoot = AddShoot<AdvancedTargetShoot>();
            _targetShoot.SetBullet<Normal1Bullet>();
            _targetShoot.SetBulletSpeed(300f);
            _targetShoot.SetBulletSize(60f);

            _burstShoot = AddShoot<BurstShoot>();
            _burstShoot.SetBullet<Energy1Bullet>();
            _burstShoot.SetNumBullet(12);
            _burstShoot.SetBulletSpeed(200f);
            _burstShoot.SetRangeDirection(0, 360);

            GetComponent<Sprite>().SetTexture("images/EnemySeet.png");
            AddComponent<SpriteAnimation>().SetMatrix(1, 4).SetMatrixUV(0);
            GetComponent<Sprite>().SetColor(new Color4(2, 1, 1.5f, 1f));
            GetComponent<Health>().HP = 200f;
            GetComponent<Collider>().SetRadius(130f/2f);
            GetComponent<Sprite>().SetSize(new Vector2(120f, 110f));

            RegisterDropItem(new DropItemData(ItemType.None, 10, Color4.White));
        }
        public override void Start()
        {
            base.Start();
            GameObject player = GetScene().GetGameObjectDeep("player");
            _targetShoot.SetTarget(player);
            
                
        }
    }
}
