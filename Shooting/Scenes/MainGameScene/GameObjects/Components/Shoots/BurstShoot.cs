using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using System.Collections;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class BurstShoot : Shoot
    {
        private float _min, _max;
        private float _width = 15f;       // 弾幕間隔（角度）
        private int _numBullet = 3;       // 1回の発射ごとの弾数
        private int _numTime = 1;         // 発射回数
        private float _widthInterval = 0.25f; // 発射間隔（秒）

        public void SetRangeDirection(float min, float max)
        {
            _min = min;
            _max = max;
        }

        public void SetNumBullet(int num)
        {
            _numBullet = num;
        }

        public void SetTime(int time, float interval)
        {
            _numTime = time;
            _widthInterval = interval;
        }

        public override void Fire()
        {
            StartCoroutine(FireCoroutine());
        }

        private IEnumerator FireCoroutine()
        {
            for (int i = 0; i < _numTime; i++)
            {
                // 基準となる角度を毎回ランダムに決定
                float baseDegree = RandomManager.Instance.GetRandomFloat(_min, _max);

                // 弾幕全体の角度幅を計算
                float sumAngle = _width * (_numBullet - 1);

                // 複数の弾を生成
                for (int bulletIndex = 0; bulletIndex < _numBullet; bulletIndex++)
                {
                    float angle = baseDegree - (sumAngle / 2) + (bulletIndex * _width);
                    Bullet bullet = CreateBullet(angle);
                }

                // 次の発射まで指定時間待機
                yield return new WaitForSeconds(_widthInterval);
            }
        }
    }
}
