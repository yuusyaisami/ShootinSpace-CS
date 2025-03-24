using GameLib_CS.GameLib.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Manager;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.CommonObjects;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class BezierShoot : Shoot
    {
        private List<Bullet> _bullets = new List<Bullet>();
        private int _bulletCount = 20;     // 弾幕の数
        private float _fireDelay = 0.05f;     // 弾幕を動かし始める間隔（秒）
        private float _fireInterval = 0.05f; // 弾幕の発射間隔（秒）
        private float _createDelay = 0.05f;   // 弾幕を生成する間隔（秒）
        private float _createInterval = 0.05f;
        private float _driftSpeed = 50f; // ドリフト速度
        private bool _clockwise = true; // 時計回りかどうか

        private float _num = 1; // 螺旋の数
        private float _numInterval = 0.05f; // 螺旋の間隔

        private Vector2 _bulletDirection = new Vector2(-1, 0); // 弾幕の方向

        private Player _player; // プレイヤーの情報を取得するため

        private RandomManager _rm = RandomManager.Instance;

        private (Vector2 start, Vector2 controll, Vector2 end) _bezierPoints;

        // 弾幕の数を指定
        public void SetBulletCount(int count) => _bulletCount = count;
        // 弾幕の発射間隔を調整
        public void SetFireDelay(float delay) => _fireDelay = delay;
        // 弾幕生成間隔を調整
        public void SetCreateDelay(float delay) => _createDelay = delay;
        public void SetBezierPoints((Vector2 start, Vector2 controll, Vector2 end) points) => _bezierPoints = points;
        public void SetDriftSpeed(float speed) => _driftSpeed = speed;
        public void SetClockwise(bool clockwise) => _clockwise = clockwise;
        public void SetBulletDirection(Vector2 direction) => _bulletDirection = direction;

        // 発射開始
        public override void Fire()
        {
            if (_player == null) _player = (Player)GetOwner().GetScene().GetGameObjectDeep("player");
            StartCoroutine(FireControl());
        }
        private IEnumerator FireControl()
        {
            Vector2 startPos = _bezierPoints.start;
            Vector2 control = _bezierPoints.controll;
            Vector2 endPos = _bezierPoints.end;

            List<Vector2> points = BezierUtility.GeneratePoints(startPos, control, endPos, _bulletCount);

            foreach (var point in points)
            {
                Bullet bullet = CreateBullet(0);
                bullet.GetTransform().LocalPosition = new Vector3(point.X, point.Y, 0f); // ★ここ重要
                bullet.SetDirection(new Vector2(0f, 0f));
                _bullets.Add(bullet);
                yield return new WaitForSeconds(_createInterval);
            }

            yield return new WaitForSeconds(_fireDelay);

            foreach (Bullet bullet in _bullets.ToList())
            {
                if (bullet == null) continue;

                // 指定方向がないなら中心方向に飛ばす
                Vector2 dir = _bulletDirection == Vector2.Zero
                    ? (_player.GetTransform().GlobalPosition.Xy - bullet.GetTransform().GlobalPosition.Xy).Normalized()
                    : _bulletDirection.Normalized();

                bullet.SetDirection(dir);

                bullet.AddComponent<DriftBullet>()
                      .SetRotateSpeed(_driftSpeed)
                      .SetClockwise(_clockwise);

                yield return new WaitForSeconds(_fireInterval);
            }

            _bullets.Clear();
        }

    }
}
