using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnstableIsland.Scripts.Components;
using UnstableIsland.Scripts.Entities;

namespace UnstableIsland.Scripts.Objects
{
    internal class Rock : Pickable
    {
        public override void Initialize()
        {
            tag = "Rock";
            texturePath = "Sprites/rock";
            spriteSize = new Vector2(16, 16);
        }

        public override void AfterThrown()
        {
            base.AfterThrown();
            objectState = 0;

            //Yakındaki hayvanlara hasar ver
            List<Animal> animals = gameManager.ReturnAllOfType<Animal>();
            foreach (Animal animal in animals)
            {
                if(Vector2.Distance(objectPosition, animal.objectPosition) < 96)
                {
                    animal.health -= 40;
                    animal.spriteColor = Color.Red;

                    //Parçacık efekti
                    ParticleEffect shockParticle = new ParticleEffect();
                    shockParticle.texturePath = "Sprites/effect_shockwave";
                    shockParticle.effectDuration = 0.3f;
                    shockParticle.spriteSize = Vector2.One * 32;
                    shockParticle.objectPosition = animal.objectPosition;
                    gameManager.CreateObject(shockParticle);

                    //Ses efekti
                    gameManager.soundEffects[2].Play(1f, 0f, 0f);
                }
            }
        }
    }
}
