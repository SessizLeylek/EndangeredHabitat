using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnstableIsland.Scripts.Components;
using UnstableIsland.Scripts.Objects;

namespace UnstableIsland.Scripts.Entities
{
    internal class Bear : Animal
    {
        public override void Initialize()
        {
            tag = "Bear";
            texturePath = "Sprites/bear";
            bodyTexturePath = "Sprites/deadBear";
            spriteSize = new Vector2(32, 32);
            speed = 150;

            Random rnd = new Random();
            speed = rnd.Next(140, 180);
            maxHealth = rnd.Next(85, 120);
            health = maxHealth;
            starvationWeight = rnd.NextSingle() * 0.2f + 0.2f;
            reproductionWeight = rnd.NextSingle() * 0.05f + 0.1f;
        }

        public override List<GameObject> GetListOfFoods(bool rangeLimit)
        {
            List<Fox> foxList = gameManager.ReturnAllOfType<Fox>();
            List<DeadBody> meatList = gameManager.ReturnAllOfType<DeadBody>();
            List<GameObject> returningList = new List<GameObject>();

            foreach (Fox fox in foxList)
            {
                if(Vector2.Distance(fox.objectPosition, objectPosition) < 480 || !rangeLimit)
                    returningList.Add(fox);
            }

            foreach (DeadBody meat in meatList)
            {
                if ((Vector2.Distance(meat.objectPosition, objectPosition) < 480 || !rangeLimit) && meat.objectState == 0 && meat.tag == "FoxMeat")
                    returningList.Add(meat);
            }

            return returningList;
        }

        public override List<GameObject> GetListOfMates(bool rangeLimit)
        {
            List<Bear> mateList = gameManager.ReturnAllOfType<Bear>();
            List<GameObject> returningList = new List<GameObject>();

            foreach (Bear mate in mateList)
            {
                if ((mate.desire > 3 || !rangeLimit) && mate != this)
                    returningList.Add(mate);
            }

            return returningList;
        }

        public override void Reproduce()
        {
            Bear baby = new Bear();
            baby.objectPosition = objectPosition;

            gameManager.CreateObject(baby);

            //Ses efekti
            float distanceOfCamera = Vector2.Distance(gameManager.cameraPosition, objectPosition);
            if (distanceOfCamera < 560)
            {
                gameManager.soundEffects[7].Play(0.44f + distanceOfCamera * 0.001f, 0f, 0f);
            }
        }

        public override void FoodEaten(Vector2 foodPos)
        {
            base.FoodEaten(foodPos);
            gameManager.huntScore++;

            ParticleEffect bloodParticle = new ParticleEffect();
            bloodParticle.texturePath = "Sprites/effect_blood";
            bloodParticle.effectDuration = 0.5f;
            bloodParticle.spriteSize = Vector2.One * 32;
            bloodParticle.objectPosition = foodPos;
            gameManager.CreateObject(bloodParticle);

            //Ses efekti
            float distanceOfCamera = Vector2.Distance(gameManager.cameraPosition, objectPosition);
            if (distanceOfCamera < 560)
            {
                gameManager.soundEffects[3].Play(0.44f + distanceOfCamera * 0.001f, 0f, 0f);
            }
        }
    }
}
