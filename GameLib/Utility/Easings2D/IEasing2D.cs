using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Utility.Easings2D
{
    public interface IEasing2D
    {
        /// <summary>
        /// 指定された時間 `t` における 2D のイージング変化量を計算する
        /// </summary>
        /// <param name="t">時間 (0.0 ~ 1.0)</param>
        /// <param name="start">開始位置</param>
        /// <param name="end">終了位置</param>
        /// <returns>イージング補間後の位置</returns>
        Vector2 Ease(float t, Vector2 start, Vector2 end);
    }


}
