using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnstableIsland.Scripts.Components
{
    public class GameObject : AnimateableSprite
    {
        public Game1 gameManager;
        public int objectIndex = 0;
        public string tag = "";
        public string texturePath;
        public Vector2 objectPosition = Vector2.Zero;
        public bool destroyThis = false;

        public virtual void Initialize()
        {

        }

        public virtual void Update(GameTime gameTime)
        {

        }

        public virtual void ConfineObject()
        {
            objectPosition = Vector2.Clamp(objectPosition, new Vector2(-1500, -1500), new Vector2(1500, 1500));
        }
    }
}
