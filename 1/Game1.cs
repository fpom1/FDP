using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _1;

public class Game1 : Game
{
    private GraphicsDeviceManager graphics;
    private SpriteBatch spriteBatch;

    private Hero hero;
    private NPC npc;
        public Game1()
    {
        graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);

        // Load the Hero's textures
        Texture2D heroTexture =
            Content.Load<Texture2D>("2D/Hero");
        Texture2D hero2Texture =
            Content.Load<Texture2D>("2D/Hero2");

        // Create the Hero object
        hero = new Hero(heroTexture, hero2Texture);

        //load npc1's textures
        Texture2D NPC_1Texture = 
            Content.Load<Texture2D>("2D/NPC");
        Texture2D NPC_2Texture = 
            Content.Load<Texture2D>("2D/NPC2");
        //create npc1
        npc = new NPC(NPC_1Texture, NPC_2Texture);



    }

protected override void Update(GameTime gameTime)
{
    hero.Update(gameTime, npc);

    if (Keyboard.GetState().IsKeyDown(Keys.E)
    && hero.IsFacingNPC(npc))
{
    hero.spritePos = new Vector2(200,200);
}

    npc.Update(gameTime, hero);

    base.Update(gameTime);
}

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        spriteBatch.Begin();

        // Draw the Hero
        hero.Draw(spriteBatch);
        // Draw npc1

        npc.Draw(spriteBatch);

        spriteBatch.End();

        base.Draw(gameTime);
    }
}