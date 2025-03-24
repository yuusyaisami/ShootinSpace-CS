using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using OpenTK.Mathematics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies
{
    internal class TargetMeteoroid1 : Enemy
    {
        private SpriteAnimation _animation;
        private TargetShoot _shoot;
        private ThreePointBurstShoot _threePointBurstShoot;
        public override void Load()
        {
            base.Load();
            _shoot = AddShoot<TargetShoot>();
            _threePointBurstShoot = AddShoot<ThreePointBurstShoot>();
            _threePointBurstShoot.SetColor(Color4.AntiqueWhite);
            _threePointBurstShoot.SetNumBullet(8);
            _threePointBurstShoot.SetBulletSpeed(200);
            _threePointBurstShoot.SetRangeDirection(150f, 210f);
            _shoot.SetBullet<Energy1Bullet>();
            _threePointBurstShoot.SetBullet<Meteoroid1Bullet>();
            _shoot.SetTarget(GetScene().GetGameObjectDeep("player"));
            GetComponent<Health>().HP = 1500f;
            GetComponent<Sprite>().SetSize(new Vector2(300f, 300f));
            GetComponent<Sprite>().SetTexture("images/Meteoroid.png");
            GetComponent<Sprite>().SetColor(Color4.Red);

            _animation = AddComponent<SpriteAnimation>();
            _animation.SetMatrix(1, 3);
            _animation.SetMatrixUV(0);
            GetComponent<Collider>().SetRadius(280f / 2);

            RegisterDropItem(new DropItemData(ItemType.None, 10, Color4.White));
            RegisterDropItem(new DropItemData(ItemType.None, 10, Color4.White));
            RegisterDropItem(new DropItemData(ItemType.PowerUp, 10, Color4.HotPink));
            RegisterDropItem(new DropItemData(ItemType.None, 10, Color4.White));
            RegisterDropItem(new DropItemData(ItemType.None, 10, Color4.White));

        }
        public override void Shoot()
        {
            base.Shoot();
            _shoot.Fire();
        }
        public override void OnDead()
        {
            ClearActions();
            ColorMultiplyEffect effect = AddComponent<ColorMultiplyEffect>();

            effect.SetMultiplier(new Color4(5f, 5f, 5f, 1f));
            effect.SetDuration(1f);
            effect.PlayEffect();
            GetComponent<Collider>().Velocity = Vector3.Zero;
            int effectId = 0;
            StartCoroutine(DeadEffect());
            
            DelayExecute(base.OnDead, 1.5f);

        }
        public IEnumerator DeadEffect()
        {
            int effectId = 0;
            int maxEffects = 10;  // 生成するエフェクトの最大数
            float maxInterval = 0.7f;  // 最初のエフェクト間隔
            float minInterval = 0.1f;  // 最後のエフェクト間隔



            while (effectId < maxEffects)
            {
                // 進行度を計算（0 ～ 1）
                float progress = (float)effectId / (maxEffects - 1);

                // Easing を適用して、間隔を短縮
                float interval = MathHelper.Lerp(maxInterval, minInterval, Easing.EaseOutQuad(progress));

                // WaveEffect を生成
                WaveEffect effect2 = GetScene().AddGameObject<WaveEffect>($"waveEffect{Name}{effectId++}");
                effect2.SetDuration(0.7f)
                       .SetLifetime(0.7f)
                       .SetRotationSpeed(20, 20, 10)
                       .SetScale(new Vector2(5f), new Vector2(0.1f));

                effect2.GetTransform().LocalPosition = GetTransform().GlobalPosition;
                effect2.PlayEffect();
                if (effectId % 2 == 0) CreateAutoItems(3);
                // インターバルの時間だけ待機
                yield return new WaitForSeconds(interval);
            }
        }

    }
}
