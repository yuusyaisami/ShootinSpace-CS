using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;

using System.Text;
using System.Threading.Tasks;
using GameLib_CS.GameLib.Manager;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class CircleShoot : Shoot
    {
        private List<Bullet> _bullets = new List<Bullet>();
        private int _bulletCount = 20;     // 弾幕の数
        private float _fireDelay = 0.05f;     // 弾幕を動かし始める間隔（秒）
        private float _createDelay = 0.05f;   // 弾幕を生成する間隔（秒）

        private float _num = 1; // 螺旋の数
        private float _numInterval = 0.05f; // 螺旋の間隔
        private Vector2 _createField = new Vector2(300, 300);

        private Player _player; // プレイヤーの情報を取得するため

        private RandomManager _rm = RandomManager.Instance;

        // 弾幕の数を指定
        public void SetBulletCount(int count) => _bulletCount = count;
        // 弾幕の発射間隔を調整
        public void SetFireDelay(float delay) => _fireDelay = delay;
        // 弾幕生成間隔を調整
        public void SetCreateDelay(float delay) => _createDelay = delay;
        public void SetCreateField(Vector2 field) => _createField = field;

        // 発射開始
        public override void Fire()
        {
            if (_player == null) _player = (Player)GetOwner().GetScene().GetGameObjectDeep("player");
            StartCoroutine(FireContorl());
        }


        // 呼び出し元
        public IEnumerator FireContorl()
        {
            for (int i = 0; i < _num; i++)
            {
                StartCoroutine(FireCoroutine());
                yield return new WaitForSeconds(_numInterval);
            }

        }
        private IEnumerator FireCoroutine()
        {
            Vector3 center = GetOwner().GetTransform().GlobalPosition;
            List<Vector2> points = _rm.GeneratePoints(_createField.X, _createField.Y, 30, _bulletCount);
            for (int i = 0; i < _bulletCount && i < points.Count; i++)
            {
                Vector3 pos = new Vector3(
                    center.X + (points[i].X - _createField.X/2),
                    center.Y + points[i].Y - _createField.Y/2,
                    0f
                    );

                Vector2 dir = new Vector2(
                    _player.GetTransform().GlobalPosition.X - pos.X,
                    _player.GetTransform().GlobalPosition.Y - pos.Y
                    );
                dir = Vector2.Normalize(dir);

                Bullet bullet = CreateBullet(dir);
                bullet.GetTransform().LocalPosition = pos;
                if (Vector3.Distance(bullet.GetTransform().GlobalPosition, _player.GetTransform().GlobalPosition) < 100f)
                {
                    bullet.Destroy();
                    continue;
                }
                bullet.SetSpeed(0f);
                _bullets.Add(bullet);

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
                Vector2 direction = (new Vector2(_player.GetTransform().GlobalPosition.X, _player.GetTransform().GlobalPosition.Y)
                                     - new Vector2(center.X, center.Y)).Normalized();

                bullet.SetDirection(direction);
                bullet.SetSpeed(GetBulletSpeed());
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
