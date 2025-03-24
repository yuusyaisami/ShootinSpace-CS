using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;

namespace GameLib_CS.Shooting.Scenes.CommonObjects
{
    internal class ShootingDialog : Dialog
    {
        public override void Load()
        {
            base.Load();

            Vector2 defaultPosition = new Vector2(100, 700);
            Vector2 defaultSize = new Vector2(300f);
            string frameTexture = "images/Frame1.png";

            // トーカー設定関数でまとめる
            SetTalker(0, "images/yp1.png", frameTexture);
            SetTalker(1, "images/g.png", frameTexture);

            // 新しいトーカー追加
            Image icon = AddChild<Image>("icon3");
            GradationImage back = AddChild<GradationImage>("gradation3");
            AddTalker(icon, back);

            SetTalker(2, "images/Meteoroid.png", frameTexture);

            // 位置とサイズを一括設定
            for (int i = 0; i < 3; i++)
            {
                SetTalkerPosition(i, defaultPosition, defaultPosition);
                SetTalkerSize(i, defaultSize, defaultSize);
            }

            // テキスト位置設定
            SetTextPos(new Vector2(420, 720), new Vector2(1920 - (420 + 90), 600));
        }

        // 共通化されたトーカー設定メソッド
        private void SetTalker(int index, string iconTexture, string gradationTexture)
        {
            talker[index].icon.SetTexture(iconTexture);
            talker[index].gradation.SetTexture(gradationTexture);
            var anim = talker[index].icon.AddComponent<ImageAnimation>();
            anim.SetMatrix(1, 5);
            anim.SetFrameUV(0);
        }


    }
}
