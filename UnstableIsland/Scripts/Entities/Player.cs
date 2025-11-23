using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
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
    internal class Player : GameObject
    {
        //Genel değişkenler
        bool isPlayerAlive = true;
        int playerSpeed = 288;
        int direction = 0;  //0 sağa, 1 yukarı, 2 sola, 3 aşağı

        //Animasyon değişkenleri
        int localAnimationFrame = 0;
        double lastAnimationStep;

        //Nesne taşıma
        bool carryingSomething = false;
        Pickable carriedObject = null;

        Random rnd = new Random();

        public override void Initialize()
        {
            tag = "Player";
            texturePath = "Sprites/player";
            spriteSize = new Vector2(24, 32);
        }

        public override void Update(GameTime gameTime)
        {
            bool walking = false;
            if (isPlayerAlive)
            {
                //YÜRÜME

                Vector2 playerWalkDirection = Vector2.Zero;

                if (Keyboard.GetState().IsKeyDown(Keys.Up)) playerWalkDirection.Y -= 1;
                if (Keyboard.GetState().IsKeyDown(Keys.Down)) playerWalkDirection.Y += 1;
                if (Keyboard.GetState().IsKeyDown(Keys.Right)) playerWalkDirection.X += 1;
                if (Keyboard.GetState().IsKeyDown(Keys.Left)) playerWalkDirection.X -= 1;

                
                //Karakter konumunu değiştirme
                if(playerWalkDirection.Length() > 0)
                {
                    walking = true;

                    //Direction ayarlama
                    if (playerWalkDirection.X != 0) direction = 1 - (int)playerWalkDirection.X;
                    else direction = 2 + (int)playerWalkDirection.Y;

                    //Konum değiştirme
                    playerWalkDirection.Normalize();
                    objectPosition += playerWalkDirection * playerSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                }

                ConfineObject();

                //NESNELER

                if(Keyboard.GetState().IsKeyDown(Keys.Z))
                {
                    if (!carryingSomething)
                    {
                        //Yerden nesneyi alma
                        List<Pickable> pickables = gameManager.ReturnAllOfType<Pickable>();

                        foreach (Pickable pickable in pickables)
                        {
                            if (pickable.objectState == 0 && Vector2.Distance(objectPosition, pickable.objectPosition) < 96)
                            {
                                carriedObject = pickable;
                                carryingSomething = true;
                            }
                        }
                        if (carriedObject != null)
                        {
                            carriedObject.objectState = 1;
                            carriedObject.sortingPriority = 96;
                        }
                    }
                    else
                    {
                        //Nesneyi kafasında taşıma
                        carriedObject.objectPosition = objectPosition + new Vector2(0, -84);
                    }
                }

                //Elindeki nesneyi bırakma
                if (Keyboard.GetState().IsKeyUp(Keys.Z) && carryingSomething)
                {
                    carriedObject.throwSpeed = playerWalkDirection * 720;
                    carriedObject.objectState = 2;
                    carriedObject = null;
                    carryingSomething = false;

                    //Ses oynatma
                    gameManager.soundEffects[1].Play(0.7f + rnd.NextSingle() * 0.2f, rnd.NextSingle() * 0.1f, 0f);
                }
            }

            Animate(walking && isPlayerAlive, carryingSomething && isPlayerAlive, gameTime);
        }

        void Animate(bool isWalking, bool isCarrying, GameTime gameTime)
        {
            if (!isWalking)
            {
                //Yürümezken ilk kareye geçer
                localAnimationFrame = 0;
            }
            else
            {
                //Yürürken sürekli kare değiştirir
                if(lastAnimationStep + 0.15f < gameTime.TotalGameTime.TotalSeconds)
                {
                    localAnimationFrame++;
                    if (localAnimationFrame == 4) localAnimationFrame = 0;

                    lastAnimationStep = gameTime.TotalGameTime.TotalSeconds;

                    //Yürüme sesi
                    if (localAnimationFrame % 2 == 0) gameManager.soundEffects[0].Play(0.4f + rnd.NextSingle() * 0.2f, rnd.NextSingle() * 0.1f, 0f);
                }
            }

            currentFrame = (new int[] { 2, 1, 3, 0 })[direction] * 3 + (new int[] { 0, 1, 0, 2 })[localAnimationFrame] + (isCarrying ? 12 : 0);
        }
    }
}
