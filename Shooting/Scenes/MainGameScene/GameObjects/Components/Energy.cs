using System;
using System.Collections.Generic;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Components
{
    internal class Energy: Component
    {
        public float EnergyValue;
        public float MaxEnergyValue;

        public override void Load()
        {
            base.Load();
            EnergyValue = 100f;
            MaxEnergyValue = 100f;
        }

        public void ConsumeEnergy(float deltaValue)
        {
            EnergyValue += deltaValue;
        }


    }
}
