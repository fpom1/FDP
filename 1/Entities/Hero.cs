
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _1;

public class Hero
{
    private Texture2D heroTexture;
    private Texture2D hero2Texture;
    private Texture2D currentTexture;
    public Vector2 spritePos = new Vector2(200, 200);
    private float speed = 200f;
    private float animationTimer = 0f;
    private float animationSpeed = 0.15f;
    private bool isMoving = false;

    // Direction the hero is facing
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    public Direction FacingDirection { get; private set; }
        = Direction.Down;

    public Hero(Texture2D heroTexture, Texture2D hero2Texture)
    {
        this.heroTexture = heroTexture;
        this.hero2Texture = hero2Texture;

        currentTexture = heroTexture;
    }

    public Rectangle Bounds => new Rectangle(
        (int)spritePos.X,
        (int)spritePos.Y,
        64,
        64
    );

    // Check whether the NPC is in front of the hero

    public bool IsFacingNPC(NPC npc)
    {
        Rectangle heroBounds = Bounds;
        Rectangle npcBounds = npc.Bounds;

        // Check if the NPC is directly in front
        // and overlaps the hero's width or height.

        switch (FacingDirection)
        {
            case Direction.Up:
                return npcBounds.Bottom <= heroBounds.Top
                    && npcBounds.Bottom >= heroBounds.Top - 10
                    && npcBounds.Right > heroBounds.Left
                    && npcBounds.Left < heroBounds.Right;

            case Direction.Down:
                return npcBounds.Top >= heroBounds.Bottom
                    && npcBounds.Top <= heroBounds.Bottom + 10
                    && npcBounds.Right > heroBounds.Left
                    && npcBounds.Left < heroBounds.Right;

            case Direction.Left:
                return npcBounds.Right <= heroBounds.Left
                    && npcBounds.Right >= heroBounds.Left - 10
                    && npcBounds.Bottom > heroBounds.Top
                    && npcBounds.Top < heroBounds.Bottom;

            case Direction.Right:
                return npcBounds.Left >= heroBounds.Right
                    && npcBounds.Left <= heroBounds.Right + 10
                    && npcBounds.Bottom > heroBounds.Top
                    && npcBounds.Top < heroBounds.Bottom;

            default:
                return false;
        }
    }


    public void Update(GameTime gameTime, NPC npc)
    {
        float deltaTime =
            (float)gameTime.ElapsedGameTime.TotalSeconds;

        KeyboardState keyboardState = Keyboard.GetState();

        Vector2 movement = Vector2.Zero;

        if (keyboardState.IsKeyDown(Keys.Right))
        {
            movement.X += 1;
            FacingDirection = Direction.Right;
        }

        if (keyboardState.IsKeyDown(Keys.Left))
        {
            movement.X -= 1;
            FacingDirection = Direction.Left;
        }

        if (keyboardState.IsKeyDown(Keys.Down))
        {
            movement.Y += 1;
            FacingDirection = Direction.Down;
        }

        if (keyboardState.IsKeyDown(Keys.Up))
        {
            movement.Y -= 1;
            FacingDirection = Direction.Up;
        }

        isMoving = movement != Vector2.Zero;

        if (movement != Vector2.Zero)
            movement.Normalize();

        movement *= speed * deltaTime;

        // Move horizontally
        Vector2 newPos = spritePos;
        newPos.X += movement.X;

        Rectangle newBounds = new Rectangle(
            (int)newPos.X, (int)newPos.Y, 64, 64);

        if (!newBounds.Intersects(npc.Bounds))
            spritePos.X = newPos.X;

        // Move vertically
        newPos = spritePos;
        newPos.Y += movement.Y;

        newBounds = new Rectangle(
            (int)newPos.X, (int)newPos.Y, 64, 64);

        if (!newBounds.Intersects(npc.Bounds))
            spritePos.Y = newPos.Y;

        // Animate while moving
        if (isMoving)
        {
            animationTimer += deltaTime;

            if (animationTimer >= animationSpeed)
            {
                animationTimer -= animationSpeed;

                currentTexture = currentTexture == heroTexture
                    ? hero2Texture
                    : heroTexture;
            }
        }
        else
        {
            currentTexture = heroTexture;
            animationTimer = 0f;
        }
        
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(
            currentTexture,
            Bounds,
            Color.White
        );
    }
}
