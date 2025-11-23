using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnstableIsland.Scripts.Components
{
    public class AnimateableSprite
    {
        public Texture2D currentSprite;
        public Vector2 spriteSize;
        public int currentFrame = 0;
        public Color spriteColor = Color.White;
        public float sortingPriority = 0;   //-100 ile 100 arasında bir sayı

        private Vector2 frameCount;

        public void ConfigureTexture(Texture2D newTexture) 
        {
            currentSprite = newTexture;
            
            frameCount = new Vector2(currentSprite.Width / spriteSize.X, currentSprite.Height / spriteSize.Y);
        }

        /// <summary>
        /// Returns the sourceRectangle of current frame for spriteBatch.Draw
        /// </summary>
        /// <returns>Coordinates of current frame</returns>
        public Rectangle GetFrameRectangle()
        {
            Vector2 frameTopLeft = new Vector2(spriteSize.X * (currentFrame % frameCount.X), spriteSize.Y * (currentFrame / (int)frameCount.X));
            return new Rectangle((int)frameTopLeft.X, (int)frameTopLeft.Y, (int)spriteSize.X, (int)spriteSize.Y);
        }

    }
}
