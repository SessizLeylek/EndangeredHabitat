using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnstableIsland.Scripts.Components
{
    internal class ParticleEffect : GameObject
    {
        public float effectDuration = 0.9f;

        private float elapsedTime = 0;

        public override void Update(GameTime gameTime)
        {
            elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if(elapsedTime > effectDuration / 9)
            {
                elapsedTime = 0;
                if(currentFrame < 8)
                {
                    currentFrame++;
                }
                else
                {
                    destroyThis = true;
                    Debug.WriteLine("A lettuce has been eaten");
                }
            }
        }
    }
}
