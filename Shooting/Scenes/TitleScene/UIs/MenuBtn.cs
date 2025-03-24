using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Scenes.Canvases.UI.Components;
using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;

namespace GameLib_CS.Shooting.Scenes.TitleScene.UIs
{
    internal class MenuBtn : EffectButton
    {
        public override void Load()
        {
            base.Load();
            SetAnimation(1, 2, 0);
            SetOffSet(new Vector3(0, -10, 0));
        }
    }
}
