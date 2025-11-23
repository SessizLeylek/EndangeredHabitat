using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnstableIsland.Scripts.Objects
{
    internal class DeadBody : Pickable
    {
        private float elapsedTime = 0;

        public override void Initialize()
        {
            spriteSize = new Vector2(32, 32);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if(objectState == 0)
                elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (elapsedTime > 12 && objectState == 0)
            {
                destroyThis = true;

                Seedling seedling = new Seedling();
                seedling.objectPosition = objectPosition;
                gameManager.CreateObject(seedling);
            }
        }

        public override void AfterThrown()
        {
            base.AfterThrown();
            objectState = 0;
        }
    }
}
