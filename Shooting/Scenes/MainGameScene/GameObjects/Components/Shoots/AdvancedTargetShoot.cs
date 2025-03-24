using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Base;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories;
using OpenTK.Mathematics;
using System.Collections;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using GameLib_CS.GameLib.Utility;
using GameLib_CS.GameLib.Scenes.GameObjects.Unique;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components.Shoots
{
    internal class AdvancedTargetShoot : Shoot
    {
        public GameObject _target;
        private bool _isHoming = false;
        private bool _predictiveAiming = false;
        private float _randomSpeedRange = 0f;

        // 複数回発射設定用パラメータ
        private int _shotsPerFire = 1;
        private float _intervalBetweenShots = 0.1f;

        // ターゲット設定
        public void SetTarget(GameObject target) => _target = target;

        // ホーミング設定
        public void EnableHoming(bool enable) => _isHoming = enable;

        // 予測射撃設定
        public void EnablePredictiveAiming(bool enable) => _predictiveAiming = enable;

        // ランダム速度設定
        public void SetRandomSpeedRange(float speedRange) => _randomSpeedRange = speedRange;

        // 発射回数設定
        public void SetShotsPerFire(int shots) => _shotsPerFire = shots;

        // 発射間隔設定
        public void SetIntervalBetweenShots(float interval) => _intervalBetweenShots = interval;

        // 発射処理（コルーチン）
        public override void Fire()
        {
            StartCoroutine(FireCoroutine());
        }

        private IEnumerator FireCoroutine()
        {
            for (int i = 0; i < _shotsPerFire; i++)
            {
                
                ShootSingleBullet();
                yield return new WaitForSeconds(_intervalBetweenShots);
            }
        }
        public void AutoTargetSearch(float maxDistance = 1000f, float viewAngleDeg = 60f)
        {
            Vector2 shooterPos = GetOwner().GetTransform().GlobalPosition.Xy;
            Vector2 forward = new Vector2(1, 0); // 基本は右向き。必要ならGetTransform().Right等に変更

            Enemy closest = null;
            float closestDist = float.MaxValue;

            foreach (var obj in GetOwner().GetScene().GetAllGameObjects())
            {
                if (obj is not Enemy enemy) continue;
                if (!enemy.IsActive) continue;

                Vector2 enemyPos = enemy.GetTransform().GlobalPosition.Xy;
                Vector2 toEnemy = enemyPos - shooterPos;

                float distance = toEnemy.Length;
                if (distance > maxDistance) continue;

                float angle = MathHelper.RadiansToDegrees(MathF.Acos(Vector2.Dot(forward.Normalized(), toEnemy.Normalized())));
                if (angle > viewAngleDeg / 2f) continue;

                if (distance < closestDist)
                {
                    closest = enemy;
                    closestDist = distance;
                }
            }

            if (closest != null)
            {
                SetTarget(closest);
            }
        }

        private void ShootSingleBullet()
        {
            if (_target == null)
            {
                return;
            }
            Vector2 shooterPos = GetOwner().GetTransform().GlobalPosition.Xy;
            Vector2 targetPos = _target.GetTransform().GlobalPosition.Xy;
            Vector2 dir;

            if (_predictiveAiming && _target.GetComponent<Collider>() != null)
            {
                var velocity = _target.GetComponent<Collider>().Velocity.Xy;
                float speed = GetBulletSpeed();
                dir = PredictDirection(shooterPos, targetPos, velocity, speed);
            }
            else
            {
                dir = (targetPos - shooterPos).Normalized();
            }

            // 最終位置（予測）
            Vector2 finalPos = targetPos;

            // 制御点（中間点）を少し上にずらす or ランダム化してもOK
            Vector2 control = (shooterPos + finalPos) / 2 + new Vector2(0, 150);

            Bullet bullet = CreateBullet(dir);
            bullet.GetTransform().LocalPosition = new Vector3(shooterPos);

            var bezier = bullet.AddComponent<BezierMovementComponent>();
            bezier.Initialize(shooterPos, control, finalPos, GetBulletSpeed());
            // 可視化
            VisualizeBezierWithLines(shooterPos, control, finalPos);
        }
        private IEnumerator VisualizeBezierWithLines(Vector2 p0, Vector2 p1, Vector2 p2, float lineThickness = 4f)
        {
            var points = BezierUtility.GeneratePoints(p0, p1, p2, 20);

            for (int i = 0; i < points.Count - 1; i++)
            {
                var start = points[i];
                var end = points[i + 1];

                LineObject line = GetOwner().GetScene().AddGameObject<LineObject>($"BezierLine_{i}");
                line.SetColor(new Color4(1f, 0f, 0, 0.5f)); // 赤
                line.SetFromPoints(start, end, lineThickness);
                line.AddComponent<AutoDestroy>().SetLifetime(1f);
                //line.GetComponent<Sprite>().SetTexture("Assets/Effects/Line.png"); // 1x1 正方形画像
                yield return new WaitForSeconds(0.01f);
            }
        }



        private Vector2 PredictDirection(Vector2 shooterPos, Vector2 targetPos, Vector2 targetVelocity, float bulletSpeed)
        {
            Vector2 displacement = targetPos - shooterPos;
            float a = Vector2.Dot(targetVelocity, targetVelocity) - bulletSpeed * bulletSpeed;
            float b = 2 * Vector2.Dot(displacement, targetVelocity);
            float c = Vector2.Dot(displacement, displacement);

            float discriminant = b * b - 4 * a * c;

            if (discriminant < 0 || Math.Abs(a) < 0.001f)
                return displacement.Normalized();

            float t1 = (-b + MathF.Sqrt(discriminant)) / (2 * a);
            float t2 = (-b - MathF.Sqrt(discriminant)) / (2 * a);
            float time = MathF.Max(t1, t2);

            if (time < 0)
                return displacement.Normalized();

            Vector2 aimPos = targetPos + targetVelocity * time;
            return (aimPos - shooterPos).Normalized();
        }
    }
}
