using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnstableIsland.Scripts.Components;

namespace UnstableIsland.Scripts.Objects
{
    internal class Seedling : GameObject
    {
        private float elapsedTime = 0;

        public override void Initialize()
        {
            tag = "Seedling";
            texturePath = "Sprites/lettuceSeedling";
            spriteSize = new Vector2(32, 32);
        }

        public override void Update(GameTime gameTime)
        {
            elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if(elapsedTime >= 40)
            {
                destroyThis = true;

                Lettuce lettuce = new Lettuce();
                lettuce.objectPosition = objectPosition;
                gameManager.CreateObject(lettuce);
            }
            else
            {
                currentFrame = (int)Math.Floor(elapsedTime / 10);
            }
        }
    }
}
