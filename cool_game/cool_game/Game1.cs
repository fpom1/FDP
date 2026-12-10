using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace cool_game;

public class Game1 : Game
{
    GraphicsDeviceManager _graphics;
    SpriteBatch _spriteBatch;
    List<MovingSprite> sprites;
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();

    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        //load content here
        Texture2D texture = Content.Load<Texture2D>("Slimes");

        sprites = new List<MovingSprite>();
        for (int i=0; i<10; i++)
        {
            sprites.Add(new MovingSprite(texture, new Vector2(0,15*i), i));
        }
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic her
        foreach (MovingSprite sprite in sprites)
        {
            sprite.Update();
        }


        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        foreach (MovingSprite sprite in sprites)
        {
            _spriteBatch.Draw(sprite.texture, sprite.Rect, Color.White);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

}

