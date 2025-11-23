using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnstableIsland.Scripts.Components;
using UnstableIsland.Scripts.Objects;

namespace UnstableIsland.Scripts.Entities
{
    internal class Rabbit : Animal
    {
        public override void Initialize()
        {
            tag = "Rabbit";
            texturePath = "Sprites/rabbit";
            bodyTexturePath = "Sprites/deadRabbit";
            spriteSize = new Vector2(32, 32);

            Random rnd = new Random();
            speed = rnd.Next(160, 200);
            maxHealth = 20;
            health = maxHealth;
            starvationWeight = rnd.NextSingle() * 0.1f + 0.25f;
            reproductionWeight = rnd.NextSingle() * 0.2f + 0.3f;
        }

        public override List<GameObject> GetListOfFoods(bool rangeLimit)
        {
            List<Lettuce> lettuceList = gameManager.ReturnAllOfType<Lettuce>();
            List<GameObject> returningList = new List<GameObject>();

            foreach (Lettuce lettuce in lettuceList)
            {
                if(lettuce.objectState == 0 && (Vector2.Distance(lettuce.objectPosition, objectPosition) < 240 || !rangeLimit))
                    returningList.Add(lettuce);
            }

            return returningList;
        }

        public override List<GameObject> GetListOfPredators(bool rangeLimit)
        {
            List<Fox> foxList = gameManager.ReturnAllOfType<Fox>();
            List<GameObject> returningList = new List<GameObject>();

            foreach (Fox fox in foxList)
            {
                if(Vector2.Distance(fox.objectPosition, objectPosition) < 240 ||!rangeLimit)
                    returningList.Add(fox);
            }

            return returningList;
        }

        public override List<GameObject> GetListOfMates(bool rangeLimit)
        {
            List<Rabbit> mateList = gameManager.ReturnAllOfType<Rabbit>();
            List<GameObject> returningList = new List<GameObject>();

            foreach (Rabbit mate in mateList)
            {
                if ((mate.desire > 3 || !rangeLimit) && mate != this)
                    returningList.Add(mate);
            }

            return returningList;
        }

        public override void Reproduce()
        {
            Rabbit baby = new Rabbit();
            baby.objectPosition = objectPosition;

            gameManager.CreateObject(baby);

            //Ses efekti
            float distanceOfCamera = Vector2.Distance(gameManager.cameraPosition, objectPosition);
            if (distanceOfCamera < 560)
            {
                gameManager.soundEffects[5].Play(0.44f + distanceOfCamera * 0.001f, 0f, 0f);
            }
        }

        public override void FoodEaten(Vector2 foodPos)
        {
            base.FoodEaten(foodPos);

            //Parçacık efekti
            ParticleEffect lettuceParticle = new ParticleEffect();
            lettuceParticle.texturePath = "Sprites/effect_lettuce";
            lettuceParticle.spriteSize = Vector2.One * 32;
            lettuceParticle.objectPosition = foodPos;
            gameManager.CreateObject(lettuceParticle);

            //Ses efekti
            float distanceOfCamera = Vector2.Distance(gameManager.cameraPosition, objectPosition);
            if (distanceOfCamera < 560)
            {
                gameManager.soundEffects[4].Play(0.44f + distanceOfCamera * 0.001f, 0f, 0f);
            }
        }
    }
}
