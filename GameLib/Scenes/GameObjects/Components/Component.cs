using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Scenes.GameObjects.Components
{
    public abstract class Component
    {
        private GameObject _owner { get; set; }
        public bool IsActive { get; set; }

        public virtual void SetOwner(GameObject owner)
        {
            _owner = owner;
            IsActive = true;
            Load();
        }
        public GameObject GetOwner()
        {
            return _owner;
        }

        public virtual void Update()
        {

        }
        public virtual void Load()
        {

        }
        public virtual void Start()
        {

        }

    }
}
