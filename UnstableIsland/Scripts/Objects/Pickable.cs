using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnstableIsland.Scripts.Components;

namespace UnstableIsland.Scripts.Objects
{
    internal class Pickable : GameObject
    {
        public int objectState = 0; //0 yerde, 1 oyuncunun elinde, 2 fırlatılıyor, 3 yok
        public Vector2 throwSpeed = Vector2.Zero;
        float throwDuration = 0;

        public override void Update(GameTime gameTime)
        {
            if(objectState == 2)
            {
                if(throwDuration < 0.4f)
                {
                    //Fırlatılma sürecinde hareket eder
                    float elapsedTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
                    throwDuration += elapsedTime;
                    objectPosition += throwSpeed * elapsedTime;
                    throwSpeed += Vector2.UnitY * elapsedTime * 768;
                }
                else
                {
                    //Fırlatıldıktan sonra durur
                    objectState = 3;
                    throwDuration = 0;
                    AfterThrown();
                }
            }

            if(objectState != 1) ConfineObject();
        }

        public virtual void AfterThrown()
        {
            sortingPriority = 0;
        }

    }
}
