using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using UnstableIsland.Scripts.Components;
using UnstableIsland.Scripts.Objects;

namespace UnstableIsland.Scripts.Entities
{
    internal class Fox : Animal
    {
        public override void Initialize()
        {
            tag = "Fox";
            texturePath = "Sprites/fox";
            bodyTexturePath = "Sprites/deadFox";
            spriteSize = new Vector2(32, 32);

            Random rnd = new Random();
            speed = rnd.Next(160, 220);
            maxHealth = rnd.Next(45, 80);
            health = maxHealth;
            starvationWeight = rnd.NextSingle() * 0.1f + 0.2f;
            reproductionWeight = rnd.NextSingle() * 0.1f + 0.15f;
        }

        public override List<GameObject> GetListOfFoods(bool rangeLimit)
        {
            List<Rabbit> rabbitList = gameManager.ReturnAllOfType<Rabbit>();
            List<DeadBody> meatList = gameManager.ReturnAllOfType<DeadBody>();
            List<GameObject> returningList = new List<GameObject>();

            foreach (Rabbit rabbit in rabbitList)
            {
                if(Vector2.Distance(rabbit.objectPosition, objectPosition) < 480 || !rangeLimit)
                    returningList.Add(rabbit);
            }

            foreach (DeadBody meat in meatList)
            {
                if ((Vector2.Distance(meat.objectPosition, objectPosition) < 480 || !rangeLimit) && meat.objectState == 0 && meat.tag == "RabbitMeat")
                    returningList.Add(meat);
            }

            return returningList;
        }

        public override List<GameObject> GetListOfMates(bool rangeLimit)
        {
            List<Fox> mateList = gameManager.ReturnAllOfType<Fox>();
            List<GameObject> returningList = new List<GameObject>();

            foreach (Fox mate in mateList)
            {
                if ((mate.desire > 3 || !rangeLimit) && mate != this)
                    returningList.Add(mate);
            }

            return returningList;
        }

        public override List<GameObject> GetListOfPredators(bool rangeLimit)
        {
            List<Bear> bearList = gameManager.ReturnAllOfType<Bear>();
            List<GameObject> returningList = new List<GameObject>();

            foreach (Bear bear in bearList)
            {
                if(Vector2.Distance(bear.objectPosition, objectPosition) < 240 || !rangeLimit)
                    returningList.Add(bear);
            }

            return returningList;
        }

        public override void Reproduce()
        {
            Fox baby = new Fox();
            baby.objectPosition = objectPosition;

            gameManager.CreateObject(baby);

            //Ses efekti
            float distanceOfCamera = Vector2.Distance(gameManager.cameraPosition, objectPosition);
            if (distanceOfCamera < 560)
            {
                gameManager.soundEffects[6].Play(0.44f + distanceOfCamera * 0.001f, 0f, 0f);
            }
        }

        public override void FoodEaten(Vector2 foodPos)
        {
            base.FoodEaten(foodPos);
            gameManager.huntScore++;

            //Parçacık Efekti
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
