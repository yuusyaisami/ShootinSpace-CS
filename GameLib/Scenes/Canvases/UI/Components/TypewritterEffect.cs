using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.Components
{
    public class TypewriterEffect : TextEffectComponent
    {
        private RichText _richText;
        private float _speed = 0.1f;
        private Action _onEndEffect;
        private bool _isSkipping = false; // クリック時のスキップ対応

        public override void Load()
        {
            base.Load();
        }

        public override void StartAnimation()
        {

            StopAllCoroutines();
            _isSkipping = false; // 初期化
            if(GetOwner() is RichText)
            {
                _richText = (RichText)GetOwner();
            }
            StartCoroutine(TypeTextCoroutine());
        }
        public void SetOnEndEffect(Action onEndEffect)
        {
            _onEndEffect = onEndEffect;
        }
        public void ForceEndAnimation()
        {
            StopAllCoroutines();
            if (_richText == null) return;
            _isSkipping = true;

            var texts = _richText.GetTexts();
            foreach (var text in texts)
            {
                text.SetActive(true); // すべての文字を即時表示
            }
            _onEndEffect?.Invoke();
        }

        private IEnumerator TypeTextCoroutine()
        {
            var texts = _richText.GetTexts();

            // すべての文字を一旦非表示
            foreach (var text in texts)
            {
                text.SetActive(false);
            }

            // クリックでスキップ可能にする
            for (int i = 0; i < texts.Count; i++)
            {
                if (_isSkipping) break; // スキップが押されたら全表示
                texts[i].SetActive(true);
                float elapsed = 0f;

                // `_speed` 経過 or クリックで次へ進む
                while (elapsed < _speed)
                {
                    if (_isSkipping) break; // クリック時はスキップ
                    elapsed += SDLTimer.DeltaTime;
                    yield return null;
                }
            }

            // 最後の文字を描画したら終了
            foreach (var text in texts)
            {
                text.SetActive(true);
            }

            _onEndEffect?.Invoke();
        }

        public void SetSpeed(float speed)
        {
            _speed = speed;
        }
    }
}
