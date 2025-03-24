using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.Canvases.UI;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.Shooting.Scenes.NewGameScene.GameObjects.Enemies;
using GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components;
using GameLib_CS.GameLib.Utility;
using Newtonsoft.Json.Linq;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.PanelObjects
{
    internal class BossPanel : PanelObject
    {
        private SliderBar _hpBar;
        private RichText _nameText;

        private Boss1 _boss;
        private Health _health;
        private Dictionary<float, Color4> _colors;
        private Vector2 _size = new Vector2(800, 20);
        public override void Load()
        {
            base.Load();
            _hpBar = AddUIChild<SliderBar>("hpBar");

            _hpBar.SetSize(_size);

            _nameText = AddUIChild<RichText>("nameText");
            _nameText.GetRectTransform().LocalPosition = new OpenTK.Mathematics.Vector3(0, 20, 0);
            _nameText.SetFontSize(20);
            GetPanel().SetColors(new Color4(0f, 0f, 0f, 0f));

            _colors = new Dictionary<float, Color4>
            {   
                { 0f, Color4.Red },
                { 0.2f, Color4.Orange },
                { 0.5f, Color4.Yellow },
                { 1f, Color4.Green }
            };

        }
        public override void Update()
        {
            base.Update();
            if (_boss == null) return;
            if (_health.HP != _hpBar.GetTargetValue())
            {
                _hpBar.SmoothSetValue(_health.HP, 3f, Easing.Linear);
            }
                float ratio = Math.Clamp(_health.HP / _health.MaxHP, 0f, 1f);

                // 色の補間
                if (_colors != null && _colors.Count >= 2)
                {
                    Color4 color = GetInterpolatedColor(ratio);
                    _hpBar.SetColor(color); // SliderBar に色を反映するメソッドがある想定
                }


        }
        private Color4 GetInterpolatedColor(float ratio)
        {
            var sorted = _colors.OrderBy(kv => kv.Key).ToList();

            // 境界チェック
            if (ratio <= sorted[0].Key)
                return sorted[0].Value;
            if (ratio >= sorted[^1].Key)
                return sorted[^1].Value;

            // 直前・直後の2点を探す
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                float minKey = sorted[i].Key;
                float maxKey = sorted[i + 1].Key;

                if (ratio >= minKey && ratio <= maxKey)
                {
                    float t = (ratio - minKey) / (maxKey - minKey);
                    return LerpColor(sorted[i].Value, sorted[i + 1].Value, t);
                }
            }

            return Color4.White; // 万が一
        }
        private Color4 LerpColor(Color4 a, Color4 b, float t)
        {
            return new Color4(
                MathHelper.Lerp(a.R, b.R, t),
                MathHelper.Lerp(a.G, b.G, t),
                MathHelper.Lerp(a.B, b.B, t),
                MathHelper.Lerp(a.A, b.A, t)
            );
        }


        public void SetBoss(Boss1 boss)
        {
            _health = boss.GetComponent<Health>();
            _hpBar.InitValue(_health.MaxHP, 0f);
            _hpBar.SetValue(_health.HP);
            _nameText.SetText(boss.Name);
            _boss = boss;
        }
    }
}
