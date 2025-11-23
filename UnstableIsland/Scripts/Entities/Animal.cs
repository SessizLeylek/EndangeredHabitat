using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnstableIsland.Scripts.Components;
using UnstableIsland.Scripts.Objects;

namespace UnstableIsland.Scripts.Entities
{
    public class Animal : GameObject
    {
        //Genel Değişkenler
        public float starvationWeight = 1f; //Açlıktan ölme hızı
        public float reproductionWeight = 1f;   //Çoğalma hızı

        public float speed = 180;   //Hayvanın hızı
        public float maxHealth = 100;   //Hayvanın azami canı
        public float health = 100;   //Kafasına taş düşerse azalır, tokken artar, sıfırlanırsa hayvan ölür
        public float hunger = 0;    // Açlık 10 olursa hayvan ölür
        public float desire = 0;    //İstek, hayvan tok iken artar, yüksekken yanında hemcinsi varsa sıfırlanır ve hayvan ürer

        private int animalState = 0;    //0 hiçbir şey, 1 yemek istiyor, 2 üremek istiyor, 3 avcıdan kaçıyor
        private float idleDuration = 0; //Hiçbir şey yapmadan bekleme süresi
        private Vector2 targetPosition; //Yürümek için hedeflenen konum

        private GameObject nearestPredator;
        private GameObject nearestFood;
        private GameObject nearestMate;

        Random rnd = new Random();

        //Animasyon değişkenleri
        public string bodyTexturePath = "";
        int localAnimationFrame = 0;
        double lastAnimationStep;
         
        public override void Update(GameTime gameTime)
        {
            GameObject nearestPredator = ReturnNearestFrom(GetListOfPredators(true));
            GameObject nearestFood = ReturnNearestFrom(GetListOfFoods(true));
            GameObject nearestMate = ReturnNearestFrom(GetListOfMates(true));

            //Değerlerin değişimi
            hunger += (float)gameTime.ElapsedGameTime.TotalSeconds * starvationWeight * (GetListOfFoods(false).Count == 0 ? 3f : 1f);
            desire += (float)gameTime.ElapsedGameTime.TotalSeconds * (10 - hunger) * 0.1f * reproductionWeight;
            desire = Math.Clamp(desire, 0, 10);
            health += (float)gameTime.ElapsedGameTime.TotalSeconds * (20 - hunger) * 0.1f;
            health = Math.Clamp(health, 0, maxHealth);

            //Hayvan davranışları kontrolü
            switch (animalState)
            {
                case 0:
                    //BOŞ BOŞ YÜRÜME
                    if (nearestPredator != null)
                    {
                        //Yakında avcı varsa kaçmaya başla
                        animalState = 3;
                    }
                    else
                    {
                        //Açsa yemeyi, toksa üremeyi tercih eder
                        if (hunger > 3 && nearestFood != null)
                        {
                            //Açken yakında yemek varsa ona ilerle
                            animalState = 1;
                        }
                        else if (nearestMate != null && desire > 3)
                        {
                            //Tokken yakında eş varsa ona ilerle
                            animalState = 2;
                        }
                        else if(Vector2.Distance(targetPosition, objectPosition) < 48)
                        {
                            if (idleDuration <= 0)
                            {
                                //Hedef konuma kadar yürüdüyse ve yeterince beklediyse başka hedef konum belirle
                                targetPosition = Vector2.Clamp(objectPosition + new Vector2(rnd.Next(-480, 480), rnd.Next(-480, 480)), new Vector2(-1500, -1500), new Vector2(1500, 1500));
                                idleDuration = rnd.NextSingle() * 1.3f + 0.2f;
                            }
                            else if (idleDuration > 0)
                            {
                                //Bir süre duraksama
                                idleDuration -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                            }
                        }
                    }
                    break;

                case 1:
                    //YEMEĞE DOĞRU İLERLEME
                    if (nearestPredator != null)
                    {
                        animalState = 3;
                    }
                    else if (nearestFood != null)
                    {
                        targetPosition = nearestFood.objectPosition;
                        if(Vector2.Distance(targetPosition, objectPosition) < 48)
                        {
                            //Yemeği yeme
                            animalState = 0;
                            nearestFood.destroyThis = true;
                            FoodEaten(targetPosition);
                            gameManager.dietScore++;
                        }
                    }
                    else
                    {
                        animalState = 0;
                    }
                    break;

                case 2:
                    //EŞE DOĞRU İLERLEME
                    if(nearestPredator != null)
                    {
                        animalState = 3;
                    }
                    else if (nearestMate != null)
                    {
                        targetPosition = nearestMate.objectPosition;
                        if (Vector2.Distance(targetPosition, objectPosition) < 48)
                        {
                            //Üreme
                            Animal mate = (Animal)nearestMate;
                            Debug.WriteLine(tag + objectIndex + " and " + tag + mate.objectIndex + " are mating");
                            if(mate.WannaMate())
                            {
                                desire = 0;
                                animalState = 0;

                                Reproduce();
                                gameManager.bornScore++;
                            }

                            //Parçacıklar
                            ParticleEffect matingParticle = new ParticleEffect();
                            matingParticle.texturePath = "Sprites/effect_mating";
                            matingParticle.spriteSize = Vector2.One * 32;
                            matingParticle.objectPosition = objectPosition;
                            gameManager.CreateObject(matingParticle);
                        }
                    }
                    else
                    {
                        animalState = 0;
                    }
                    break;

                case 3:
                    //AVCIDAN KAÇMA
                    if (nearestPredator != null)
                    {
                        List<GameObject> predators = GetListOfPredators(true);
                        Vector2 headedDirection = Vector2.Zero;
                        foreach(GameObject predator in predators)
                        {
                            headedDirection += objectPosition * 2 - predator.objectPosition;
                        }

                        targetPosition = Vector2.Clamp(headedDirection / predators.Count, new Vector2(-1500, -1500), new Vector2(1500, 1500));
                    }
                    else
                    {
                        animalState = 0;
                    }
                    break;
            }

            //Hareket etme
            bool walking = (Vector2.Distance(targetPosition, objectPosition) > 48);
            if (walking)
            {
                Vector2 movementDirection = Vector2.Clamp(targetPosition - objectPosition, -Vector2.One * 10, Vector2.One * 10);
                movementDirection.Normalize();
                objectPosition += movementDirection * speed * ((30 - hunger) / 20) * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }

            Animate(walking, gameTime);

            //Ölme
            if (!destroyThis)
            {
                bool isDied = false;
                if (hunger > 20)
                {
                    destroyThis = true;
                    gameManager.starveScore++;

                    isDied = true;
                }
                else if (health < 5)
                {
                    destroyThis = true;
                    gameManager.killScore++;

                    ParticleEffect bloodParticle = new ParticleEffect();
                    bloodParticle.texturePath = "Sprites/effect_blood";
                    bloodParticle.effectDuration = 0.5f;
                    bloodParticle.spriteSize = Vector2.One * 32;
                    bloodParticle.objectPosition = objectPosition;
                    gameManager.CreateObject(bloodParticle);

                    isDied = true;
                }

                if (isDied)
                {
                    DeadBody meat = new DeadBody();
                    meat.objectPosition = objectPosition;
                    meat.texturePath = bodyTexturePath;
                    meat.tag = tag + "Meat";
                    gameManager.CreateObject(meat);
                }
            }
        }

        void Animate(bool isWalking, GameTime gameTime)
        {
            if (!isWalking)
            {
                //Yürümezken ilk kareye geçer
                localAnimationFrame = 0;
            }
            else
            {
                //Yürürken sürekli kare değiştirir
                if (lastAnimationStep + 0.15f < gameTime.TotalGameTime.TotalSeconds)
                {
                    localAnimationFrame++;
                    if (localAnimationFrame == 4) localAnimationFrame = 0;

                    lastAnimationStep = gameTime.TotalGameTime.TotalSeconds;
                }
            }

            bool walkingRight = (targetPosition.X > objectPosition.X);
            currentFrame = localAnimationFrame + (walkingRight ? 0 : 4);

            //Renk değişimi, zamanla beyaza döner
            if (spriteColor != Color.White)
            {
                byte elapsedByteTime = (byte)(gameTime.ElapsedGameTime.TotalMilliseconds * 2.5f);
                spriteColor = new Color(Math.Clamp(spriteColor.R + elapsedByteTime, (byte)0, (byte)255), Math.Clamp(spriteColor.G + elapsedByteTime, (byte)0, (byte)255), Math.Clamp(spriteColor.B + elapsedByteTime, (byte)0, (byte)255));
            }
        }


        private GameObject ReturnNearestFrom(List<GameObject> objectList)
        {
            GameObject nearestOne = null;
            float nearestDistance = 1920;

            foreach(GameObject gameObject in objectList)
            {
                if(Vector2.Distance(objectPosition, gameObject.objectPosition) < nearestDistance)
                {
                    nearestOne = gameObject;
                    nearestDistance = Vector2.Distance(objectPosition, gameObject.objectPosition);
                }
            }

            return nearestOne;
        }

        public virtual List<GameObject> GetListOfFoods(bool rangeLimit)
        {
            List<GameObject> emptyList = new List<GameObject>();
            return emptyList;
        }

        public virtual List<GameObject> GetListOfPredators(bool rangeLimit)
        {
            List<GameObject> emptyList = new List<GameObject>();
            return emptyList;
        }

        public virtual List<GameObject> GetListOfMates(bool rangeLimit)
        {
            List<GameObject> emptyList = new List<GameObject>();
            return emptyList;
        }

        public bool WannaMate()
        {
            bool wannaMate = desire > 3 && nearestPredator == null;
            if (wannaMate)
            {
                desire = 0;
                if(animalState == 2) animalState = 0;

                //Parçacıklar
                ParticleEffect matingParticle = new ParticleEffect();
                matingParticle.texturePath = "Sprites/effect_mating";
                matingParticle.spriteSize = Vector2.One * 32;
                matingParticle.objectPosition = objectPosition;
                gameManager.CreateObject(matingParticle);
            }

            return wannaMate;
        }

        public virtual void Reproduce()
        {

        }

        public virtual void FoodEaten(Vector2 foodPos)
        {
            hunger -= rnd.NextSingle() * 4 + 4;
            if (hunger < 0) hunger = 0;
        }
    }
}
