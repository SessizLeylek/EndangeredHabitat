using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnstableIsland.Scripts.Objects
{
    internal class Lettuce : Pickable
    {
        public override void Initialize()
        {
            tag = "Lettuce";
            texturePath = "Sprites/lettuce";
            spriteSize = new Vector2(16, 16);
        }

        public override void AfterThrown()
        {
            base.AfterThrown();
            objectState = 0;
        }
    }
}
