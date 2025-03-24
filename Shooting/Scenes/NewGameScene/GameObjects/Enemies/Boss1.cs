using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots;
using System;
using OpenTK.Mathematics;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Bullets;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;

namespace GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies
{
    
    internal class Boss1 : Enemy
    {
        private SpriteAnimation _animation;
        private RandomManager _rm = RandomManager.Instance;
        private int _phase = 0;
       
        private Vector2 _fixedPos = new Vector2(650f, 0f);
        private List<WaveEffect> _waveEffect = new List<WaveEffect>();

        private RandomShoot _randomShoot;
        private BurstShoot _burstShoot;
        private SpiralShoot _spiralShoot;
        private AdvancedTargetShoot _targetShoot;

        private BossPanel _bossPanel;
        private IntroductionField _introductionField;
        private CircleShoot _circleShoot;

        private Health _health;
        private Sprite _sprite;

        public override void Load()
        {
            base.Load();
            _sprite = GetComponent<Sprite>();
            _health = GetComponent<Health>();
            

            _randomShoot = AddShoot<RandomShoot>();
            _burstShoot = AddShoot<BurstShoot>();
            _spiralShoot = AddShoot<SpiralShoot>();
            _targetShoot = AddShoot<AdvancedTargetShoot>();

            _randomShoot.SetBullet<Normal1Bullet>();
            _randomShoot.SetColor(Color4.Teal);
            _randomShoot.SetBulletCount(60);
            _randomShoot.SetBulletSize(30f);
            
            _randomShoot.SetBulletSpeed(400f);
            _randomShoot.SetTime(2, 1f);
            _burstShoot.SetBullet<Energy1Bullet>();
            _burstShoot.SetNumBullet(20);
            _burstShoot.SetRangeDirection(150, 210);
            _burstShoot.SetTime(3, 0.25f);
            _spiralShoot.SetBullet<Energy1Bullet>();
            _spiralShoot.SetFireDelay(0.01f);
            _spiralShoot.SetCreateDelay(0.01f);
            _spiralShoot.SetColor(Color4.Coral);
            _spiralShoot.SetBulletCount(100);
            _spiralShoot.SetAngleIncrement(11f);
            _spiralShoot.SetRadiusIncrement(12f);
            _spiralShoot.SetRadiusDecayFactor(0.98f);
            _spiralShoot.SetNumSpiral(10);
            _spiralShoot.SetNumSprialInterval(1);
            _targetShoot.SetBullet<Energy1Bullet>();
            _circleShoot = AddShoot<CircleShoot>();
            _circleShoot.SetBullet<Energy1Bullet>();
            _circleShoot.SetBulletCount(20);

            _health.HP = 15000f;
            _health.MaxHP = 15000f;
            _sprite.SetTexture("images/Robot1.png");
            _sprite.SetSize(new Vector2(500f, 500f));
            GetComponent<Collider>().SetRadius(480f / 2f);
            _animation = AddComponent<SpriteAnimation>().SetMatrix(1, 6).SetMatrixUV(0);
        }
        public override void Start()
        {
            base.Start();
            _targetShoot.SetTarget(GetScene().GetGameObjectDeep("player"));
        }
        public void PlayAnimation1()
        {
            StartCoroutine(Animation1());
            _bossPanel = GetScene().GetGameObjectDeep("bossPanel") as BossPanel;
            _bossPanel.SetBoss(this);
        }
        public IEnumerator Animation1()
        {
            int loopCount = 10;

            for (int i = 0; i < loopCount; i++)
            {
                // 速度を徐々に遅くする（ただし0以下にならないよう制限）
                float speed = MathF.Max(0.1f, (1f - (i / (float)loopCount)) * 0.2f);
                _animation.SetPlaySpeed(speed);

                _animation.Play(0, 2, false);

                // 一定間隔（例えば0.2秒）で待つ（0秒を防ぐため固定値を使う）
                yield return new WaitForSeconds(speed*3f);
            }

            // アニメーション終了後、固定のUVを設定
            _animation.Stop(2);
            _animation.SetMatrixUV(2);
        }

        public void SetPhase(int phase)
        {
            _phase = phase;
            ClearActions();
            SetInvincible(false);
            switch (phase)
            {
                case 0:
                    StartCoroutine(Phase0());
                    break;
                case 1:
                    StartCoroutine(Phase1());
                    break;
                case 2:
                    StartCoroutine(Phase2());
                    break;
                case 3:
                    StartCoroutine(Phase3());
                    break;
            }
        }
        public IEnumerator Phase0()
        {
            SetInvincible(true);
            EnqueueBezierMove(new Vector2(800, 100), _fixedPos, 4f, Easing.Linear);
            yield return new WaitForSeconds(5f);
        }
        public IEnumerator Phase1()
        {
            _introductionField = GetScene().GetGameObjectDeep("introductionField") as IntroductionField;
            _waveEffect.Add(AddChild<WaveEffect>("wave1"));
            _waveEffect[0].SetScale(new Vector2(7f), new Vector2(6f));
            _waveEffect[0].SetPingPong(true).SetLifetime(-1).
                EnableFadeInOnce(true)
                .SetColor(new Color4(65/255, 105/255, 225/255, 0.3f), new Color4(0, 191/255, 255/255, 0.5f));
            _waveEffect[0].PlayEffect();

            _waveEffect.Add(AddChild<WaveEffect>("wave2"));
            _waveEffect[1].SetScale(new Vector2(6f), new Vector2(7f));
            _waveEffect[1].SetPingPong(true).SetLifetime(-1)
                .EnableFadeInOnce(true)
                .SetColor(Color4.AliceBlue, Color4.Aquamarine)
                .SetAlpha(0.5f, 0.3f);

            _waveEffect[1].PlayEffect();
            _introductionField.SetSmoothBackColor(new Color4(0.1f, 0.1f, 0.2f, 0.8f), 3f);
            while (true)
            {

                Vector2 _movePos = _rm.GeneratePointInCircle(_fixedPos.X, _fixedPos.Y, 280f, 0f);
                EnqueueMove(_movePos, 3f, Easing.EaseInOutCubic)
                    .EnqueueRotate(180, 0.5f, Easing.Linear)
                    .EnqueueShoot(0, 0.1f)
                    .EnqueueRotate(360, 0.5f, Easing.Linear)
                    .EnqueueShoot(1, 0.25f)
                    .EnqueueShoot(1, 0.25f)
                    .EnqueueRotate(30, 0.5f, Easing.Linear);
                yield return new WaitForSeconds(3);
                if(_health.HP / _health.MaxHP < 0.75f)
                {
                    SetInvincible(true);
                    EnqueueMove(_fixedPos, 2f, Easing.EaseInOutCubic);
                    break;
                }
            }
            SetPhase(2);

        }
        public IEnumerator Phase2()
        {
            _introductionField = GetScene().GetGameObjectDeep("introductionField") as IntroductionField;
            _introductionField.SetActiveRainManager(true);
            while (true)
            {
                Vector2 _movePos = _rm.GeneratePointInCircle(_fixedPos.X, _fixedPos.Y, 100f, 0f);
                EnqueueRotate(30f, 0.8f, Easing.Linear)
                    .EnqueueShoot(2, 0.1f)
                    .EnqueueShoot(3, 0.1f)
                    .EnqueueShoot(3, 0.1f)
                    .EnqueueShoot(3, 0.1f)
                    .EnqueueShoot(2, 0.1f)
                    ;
                yield return new WaitForSeconds(10f + _spiralShoot.GetTotalShootDuration());
                if (_health.HP / _health.MaxHP < 0.35f)
                {
                    SetInvincible(true);
                    EnqueueMove(_fixedPos, 2f, Easing.EaseInOutCubic);
                    _animation.SetMatrixUV(5);
                    SetPhase(3);
                    break;
                }
            }
        }
        public IEnumerator Phase3()
        {
            SetInvincible(false);
            float spiralDelay = _spiralShoot.GetTotalShootDuration();
            _spiralShoot.SetColor(Color4.OrangeRed);
            _burstShoot.SetColor(Color4.Orchid);
            while (true)
            {
                // 外周に移動 → 回転しながらスパイラル弾
                Vector2 pos = _rm.GeneratePointInCircle(_fixedPos.X, _fixedPos.Y, 250f, 0f);
                EnqueueMove(pos, 1.5f, Easing.EaseOutQuad)
                    .EnqueueRotate(360f, 1f, Easing.Linear)
                    .EnqueueShoot(2, 0.1f)
                    .EnqueueShoot(4, 0.1f); // SpiralShoot

                yield return new WaitForSeconds(spiralDelay + 1f);

                // 中心に接近 → TargetShoot連射
                EnqueueMove(_fixedPos, 0.8f, Easing.EaseInCubic)
                    .EnqueueShoot(3, 0.15f) // Target
                    .EnqueueShoot(3, 0.15f)
                    .EnqueueShoot(3, 0.15f);

                yield return new WaitForSeconds(2.5f);
                _targetShoot.EnableHoming(true);
                // ランダム移動＋バースト
                Vector2 newPos = _rm.GeneratePointInCircle(_fixedPos.X, _fixedPos.Y, 200f, 0f);
                EnqueueMove(newPos, 1.2f, Easing.EaseOutCubic)
                    .EnqueueRotate(360f, 1f, Easing.Linear)
                    .EnqueueShoot(1, 0.3f) // Burst
                    .EnqueueShoot(1, 0.3f)
                .EnqueueShoot(4, 0.1f);

                yield return new WaitForSeconds(4f);

                // 条件達成で次のフェーズへ（例：残HP < 15%）
                if (_health.HP / _health.MaxHP < 0.15f)
                {
                    SetInvincible(true);
                    EnqueueMove(_fixedPos, 1.5f, Easing.EaseInOutCubic);
                    break;
                }
            }

            // 次フェーズへ
            // SetPhase(4);
        }
    }
}
