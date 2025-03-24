using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using OpenTK.Mathematics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class SpiralShoot : Shoot
    {
        private List<Bullet> _bullets = new List<Bullet>();
        private int _bulletCount = 20;     // 弾幕の数
        private float _radiusIncrement = 15f; // 半径の増加幅（螺旋の広がり）
        private float _angleIncrement = 20f;  // 角度の増加幅
        private float _fireDelay = 0.05f;     // 弾幕を動かし始める間隔（秒）
        private float _createDelay = 0.05f;   // 弾幕を生成する間隔（秒）
        private float _radiusDecayFactor = 0.95f; // 減衰率：外側に行くほど radius 増加が小さくなる
        private int _numSpiral = 1; // 螺旋の数
        private int _numSprialInterval; // 螺旋の間隔
        private float _spiralAngleOffset = 6f; // 各スパイラルごとに加算する角度オフセット


        private Player _player; // プレイヤーの情報を取得するため

        // 弾幕の数を指定
        public void SetBulletCount(int count) => _bulletCount = count;

        // 螺旋の広がり方を調整
        public void SetRadiusIncrement(float radiusInc) => _radiusIncrement = radiusInc;

        // 弾幕間の角度を調整
        public void SetAngleIncrement(float angleInc) => _angleIncrement = angleInc;
        public void SetSpiralAngleOffset(float offset)
        {
            _spiralAngleOffset = offset;
        }

        // 弾幕の発射間隔を調整
        public void SetFireDelay(float delay) => _fireDelay = delay;
        public void SetNumSprialInterval(int interval) => _numSprialInterval = interval;
        public void SetRadiusDecayFactor(float decay)
        {
            _radiusDecayFactor = Math.Clamp(decay, 0f, 1f); // 0〜1 の範囲で制限
        }
        public void SetNumSpiral(int num) => _numSpiral = num;

        // 弾幕生成間隔を調整
        public void SetCreateDelay(float delay) => _createDelay = delay;
        /// <summary>
        /// 最初の弾生成から最後の弾が動き出すまでの合計時間を返す
        /// </summary>
        public float GetTotalShootDuration()
        {
            if (_bulletCount <= 0) return 0f;

            float totalCreateTime = (_bulletCount - 1) * _createDelay;
            float totalFireDelay = (_bulletCount - 1) * _fireDelay;
            return totalCreateTime + totalFireDelay;
        }

        // 発射開始
        public override void Fire()
        {
            if(_player == null) _player = (Player)GetOwner().GetScene().GetGameObjectDeep("player");
            StartCoroutine(FireContorl());
        }
        // 呼び出し元
        public IEnumerator FireContorl()
        {
            for (int i = 0; i < _numSpiral; i++)
            {
                float offset = i * _spiralAngleOffset; // スパイラルごとに角度をずらす
                StartCoroutine(FireCoroutine(offset));
                yield return new WaitForSeconds(_numSprialInterval);
            }

        }

        private IEnumerator FireCoroutine(float baseAngleOffset)
        {
            Vector3 center = GetOwner().GetTransform().GlobalPosition;

            float currentAngle = baseAngleOffset;
            float currentRadius = 50f;
            float decay = 1f;

            for (int i = 0; i < _bulletCount; i++)
            {
                float radian = MathHelper.DegreesToRadians(currentAngle);
                Vector2 spawnPos = new Vector2(center.X, center.Y) + new Vector2(
                    currentRadius * MathF.Cos(radian),
                    currentRadius * MathF.Sin(radian)
                );

                Bullet bullet = CreateBulletAtPosition(spawnPos, Vector2.Zero);
                if (Vector3.Distance(bullet.GetTransform().GlobalPosition, _player.GetTransform().GlobalPosition) < 100f)
                {
                    bullet.Destroy();
                    continue;
                }

                bullet.SetOwner((Entity)GetOwner());
                bullet.SetSpeed(0f);
                _bullets.Add(bullet);

                currentAngle += _angleIncrement;
                currentRadius += _radiusIncrement * decay;
                decay *= _radiusDecayFactor;

                yield return new WaitForSeconds(_createDelay);
            }

            int c = 0;
            foreach (Bullet bullet in _bullets)
            {
                StartCoroutine(FireBulletWithDelay(bullet, _fireDelay * c));
                c++;
            }

            _bullets.Clear();
        }

        private IEnumerator FireBulletWithDelay(Bullet bullet, float delay)
        {
            yield return new WaitForSeconds(delay);
            Vector3 center = GetOwner().GetTransform().GlobalPosition;
            if (bullet != null)
            {
                Vector2 direction = (new Vector2(bullet.GetTransform().GlobalPosition.X, bullet.GetTransform().GlobalPosition.Y)
                                     - new Vector2(center.X, center.Y)).Normalized();

                bullet.SetDirection(direction);
                bullet.SetSpeed(500f);
            }
        }
        // 指定位置に弾幕を生成するメソッド
        private Bullet CreateBulletAtPosition(Vector2 position, Vector2 direction)
        {
            Bullet bullet = CreateBullet(0f);
            bullet.GetTransform().LocalPosition = new Vector3(position.X, position.Y, 0f);
            bullet.SetDirection(direction);
            return bullet;
        }
    }
}
