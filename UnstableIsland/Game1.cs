using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnstableIsland.Scripts.Components;
using UnstableIsland.Scripts.Entities;
using UnstableIsland.Scripts.Objects;

namespace UnstableIsland
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public int timeScore = 0;
        public int bornScore = 0;
        public int starveScore = 0;
        public int dietScore = 0;
        public int huntScore = 0;
        public int killScore = 0;
        private int totalAnimalCount = 0;

        List<GameObject> _gameObjects = new List<GameObject>();
        List<GameObject> upcomingObjects = new List<GameObject>();

        SpriteFont _font;
        Texture2D grassTexture;
        Texture2D minimapBackground;
        Texture2D minimapMarker;
        Texture2D gameTitle;

        public SoundEffect[] soundEffects = new SoundEffect[8];
        Song ambiance;

        Dictionary<string, Texture2D> textureDict = new Dictionary<string, Texture2D>();
        Dictionary<string, Color> markerColors = new Dictionary<string, Color>() { { "Player", new Color(129, 64, 245) }, { "Rock", new Color(200, 200, 200) }, { "Lettuce", new Color(40, 245, 76) }, { "Rabbit", new Color(244, 191, 134) }, { "Fox", new Color(244, 144, 36) }, { "Bear", new Color(140, 80, 16) }, { "RabbitMeat", new Color(214, 161, 104) }, { "FoxMeat", new Color(214, 114, 6) }, { "BearMeat", new Color(110, 50, 0) }, { "Seedling", new Color(20, 125, 38) } };

        public Vector2 cameraPosition = Vector2.Zero;
        Vector2 cameraOffset = new Vector2(384, 384);

        bool gameStarted = false;

        Random rnd = new Random();

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;

            _graphics.PreferredBackBufferHeight = 768;
            _graphics.PreferredBackBufferWidth = 768;
            Window.Title = "ENDANGERED HABITAT";
            Window.IsBorderless= true;

            Debug.WriteLine("----------------------");
            Debug.WriteLine("Debugging Started");
            Debug.WriteLine("----------------------");
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            soundEffects[0] = Content.Load<SoundEffect>("Sounds/step");
            soundEffects[1] = Content.Load<SoundEffect>("Sounds/throw");
            soundEffects[2] = Content.Load<SoundEffect>("Sounds/rock_hit");
            soundEffects[3] = Content.Load<SoundEffect>("Sounds/bite_animal");
            soundEffects[4] = Content.Load<SoundEffect>("Sounds/bite_lettuce");
            soundEffects[5] = Content.Load<SoundEffect>("Sounds/rabbit");
            soundEffects[6] = Content.Load<SoundEffect>("Sounds/fox");
            soundEffects[7] = Content.Load<SoundEffect>("Sounds/bear");
            ambiance = Content.Load<Song>("Sounds/ambiance");

            MediaPlayer.Play(ambiance);
            MediaPlayer.Volume = 0.3f;
            MediaPlayer.IsRepeating = true;

            foreach (GameObject gameObject in _gameObjects)
            {
                if (!textureDict.ContainsKey(gameObject.texturePath))
                    textureDict.Add(gameObject.texturePath, Content.Load<Texture2D>(gameObject.texturePath));

                gameObject.ConfigureTexture(textureDict[gameObject.texturePath]);
            }

            _font = Content.Load<SpriteFont>("font");
            grassTexture = Content.Load<Texture2D>("Sprites/grass");
            minimapBackground = Content.Load<Texture2D>("Sprites/minimap_bg");
            minimapMarker = Content.Load<Texture2D>("Sprites/minimap_marker");
            gameTitle = Content.Load<Texture2D>("Sprites/gameTitle");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            List<GameObject> listOfExecution = new List<GameObject>(); // Döngü sonrası silinecek olan objelerin listesi

            foreach(GameObject gameObject in _gameObjects)
            {
                if(gameObject.tag == "Player")
                {
                    //Kamera oyuncuyu takip eder
                    cameraPosition = Vector2.Clamp(Vector2.Lerp(cameraPosition, gameObject.objectPosition, 0.1f), new Vector2(-1200, -1200), new Vector2(1200, 1200));
                }

                gameObject.objectIndex = _gameObjects.IndexOf(gameObject);
                gameObject.Update(gameTime);

                if (gameObject.destroyThis)
                    listOfExecution.Add(gameObject);
            }

            foreach(GameObject gameObject in listOfExecution)
            {
                _gameObjects.Remove(gameObject);
            }

            totalAnimalCount = ReturnAllOfType<Animal>().Count();
            if(totalAnimalCount > 0)
            {
                timeScore += (int)Math.Round(gameTime.ElapsedGameTime.TotalSeconds * 100);
            }
            else if(Keyboard.GetState().IsKeyDown(Keys.R) && gameStarted)
            {
                //Skoru ve nesneleri sıfırlama
                timeScore = 0;
                bornScore = 0;
                starveScore = 0;
                dietScore = 0;
                huntScore = 0;
                killScore = 0;

                RespawnObjects();
            }

            if (!gameStarted && Keyboard.GetState().GetPressedKeyCount() > 0)
            {
                //Oyunu başlatma
                gameStarted = true;

                RespawnObjects();
            }

            ConfigureNewObjects();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin(SpriteSortMode.FrontToBack, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, null);

            //Arayüz
            if(gameStarted)
                _spriteBatch.Draw(minimapBackground, Vector2.One * 612, new Rectangle(0, 0, 48, 48), Color.White, 0, Vector2.Zero, 3, SpriteEffects.None, 1);

            //Objeleri çizme
            foreach(GameObject gameObject in _gameObjects)
            {
                //Obje
                bool isObjectParticle = gameObject is ParticleEffect;
                float layerDepth = isObjectParticle? 1 : ((gameObject.objectPosition.Y + gameObject.sortingPriority) / 3200) + 0.5f;

                if(!isObjectParticle || (PositionRelativeToCamera(gameObject.objectPosition) - cameraOffset).Length() < 560)
                    _spriteBatch.Draw(gameObject.currentSprite, PositionRelativeToCamera(gameObject.objectPosition), gameObject.GetFrameRectangle(), gameObject.spriteColor, 0, new Vector2(gameObject.spriteSize.X / 2, gameObject.spriteSize.Y), 3, SpriteEffects.None, layerDepth);


                //Haritadaki yansıması
                if (!isObjectParticle)
                _spriteBatch.Draw(minimapMarker, Vector2.One * 696 + (gameObject.objectPosition * 0.045f), new Rectangle(0, 0, 2, 2), markerColors[gameObject.tag], 0, Vector2.One * 6, 3, SpriteEffects.None, 1);

            }

            //Arka planı çizme
            for (int ix = -1; ix < 9; ix++)
            {
                for (int iy = -1; iy < 9; iy++)
                {
                    _spriteBatch.Draw(grassTexture, new Vector2(ix * 96 - (cameraPosition.X % 96), iy * 96 - (cameraPosition.Y % 96)), new Rectangle(0, 0, 32, 32), Color.White, 0, Vector2.Zero, 3, SpriteEffects.None, 0);
                }
            }

            if (gameStarted)
            {
                if (totalAnimalCount > 0)
                {
                    //Hayvan Miktarlarını yazdırma
                    _spriteBatch.DrawString(_font, "Rabbits: " + ReturnAllOfType<Rabbit>().Count, new Vector2(450, 690), Color.Black, 0, Vector2.Zero, 1, SpriteEffects.None, 1);
                    _spriteBatch.DrawString(_font, "Foxes: " + ReturnAllOfType<Fox>().Count, new Vector2(450, 715), Color.Black, 0, Vector2.Zero, 1, SpriteEffects.None, 1);
                    _spriteBatch.DrawString(_font, "Bears: " + ReturnAllOfType<Bear>().Count, new Vector2(450, 740), Color.Black, 0, Vector2.Zero, 1, SpriteEffects.None, 1);
                }
                else
                {
                    //Hiç hayvan kalmayınca oyun sonu yazısını yazdırma
                    string[] endGameTexts = new string[] { "All Animals Became Extinct", "", "The ecosystem has survived for " + (timeScore / 100f) + " seconds", bornScore + " animals were borned", huntScore + " animals have been hunted by their predators", dietScore + " foods have been digested", starveScore + " animals starved to death", killScore + " animals have been slain by you", "\n", "Press R to Restart the Ecosystem" };
                    for (int i = 0; i < endGameTexts.Length; i++)
                    {
                        Vector2 textSize = _font.MeasureString(endGameTexts[i]);
                        _spriteBatch.DrawString(_font, endGameTexts[i], new Vector2(384, 270 + i * 25), Color.White, 0, textSize / 2, 1, SpriteEffects.None, 1);
                    }
                }
            }
            else
            {
                //Oyun başlangıç yazısını yazdırma
                string[] endGameTexts = new string[] { "Witness an island full of animals", "Watch foxes chase rabbits or bears breed", "Wander around, help the ecosystem survive or destroy it", "", "Arrow Keys : Walk", "Z : Pick up and Throw Stuff", "Esc : Exit", "", "Press Any Key To Start"};
                for (int i = 0; i < endGameTexts.Length; i++)
                {
                    Vector2 textSize = _font.MeasureString(endGameTexts[i]);
                    _spriteBatch.DrawString(_font, endGameTexts[i], new Vector2(384, 320 + i * 25), Color.White, 0, textSize / 2, 1, SpriteEffects.None, 1);
                }

                _spriteBatch.Draw(gameTitle, new Vector2(384, 180), new Rectangle(0, 0, 192, 64), Color.White, 0, new Vector2(96, 32), 3, SpriteEffects.None, 1);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        public void CreateObject(GameObject newObject)
        {
            //Yeni obje oluşturulur
            newObject.gameManager = this;
            newObject.Initialize();
            upcomingObjects.Add(newObject);

            //Dokuyu yükle
            if (!textureDict.ContainsKey(newObject.texturePath))
                textureDict.Add(newObject.texturePath, Content.Load<Texture2D>(newObject.texturePath));

            newObject.ConfigureTexture(textureDict[newObject.texturePath]);
        }

        public void ConfigureNewObjects()
        {
            foreach (GameObject newObject in upcomingObjects)
            {
                _gameObjects.Add(newObject);
            }
            upcomingObjects.RemoveRange(0, upcomingObjects.Count);
        }

        public List<T> ReturnAllOfType<T>()
        {
            List<T> filteredList = _gameObjects.OfType<T>().ToList();
            return filteredList;
        }

        private Vector2 PositionRelativeToCamera(Vector2 position)
        {
            return position - cameraPosition + cameraOffset;
        }

        private void RespawnObjects()
        {
            //Tüm objeleri silip tekrardan ekler
            if(_gameObjects.Count > 0)
                _gameObjects.RemoveRange(0, _gameObjects.Count);

            for (int i = 0; i < 15; i++)
            {

                Lettuce lettuce = new Lettuce();
                lettuce.objectPosition = new Vector2(rnd.Next(-1500, 1500), rnd.Next(-1500, 1500));
                CreateObject(lettuce);

                if (i < 12)
                {
                    Rock rock = new Rock();
                    rock.objectPosition = new Vector2(rnd.Next(-1500, 1500), rnd.Next(-1500, 1500));
                    CreateObject(rock);


                    Rabbit rabbit = new Rabbit();
                    rabbit.objectPosition = new Vector2(rnd.Next(-1500, 1500), rnd.Next(-1500, 1500));
                    CreateObject(rabbit);

                    if (i < 8)
                    {
                        Fox fox = new Fox();
                        fox.objectPosition = new Vector2(rnd.Next(-1500, 1500), rnd.Next(-1500, 1500));
                        CreateObject(fox);

                        if (i < 5)
                        {
                            Bear bear = new Bear();
                            bear.objectPosition = new Vector2(rnd.Next(-1500, 1500), rnd.Next(-1500, 1500));
                            CreateObject(bear);

                        }
                    }
                }
            }

            Player player = new Player();
            CreateObject(player);

            ConfigureNewObjects();
        }
    }
}