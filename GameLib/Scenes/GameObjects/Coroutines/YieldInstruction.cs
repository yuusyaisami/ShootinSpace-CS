using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Coroutines
{
    public abstract class YieldInstruction
    {
        public abstract float GetWaitTime();
    }

    public class WaitForSeconds : YieldInstruction
    {
        private float _seconds;
        public WaitForSeconds(float seconds) { _seconds = seconds; }
        public override float GetWaitTime() => _seconds;
    }

    public class WaitForEndOfFrame : YieldInstruction
    {
        public override float GetWaitTime() => 0; // **次のフレームで再開**
    }
}
