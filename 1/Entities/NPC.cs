using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _1;

public class NPC
{
    private Texture2D NPCTexture;
    private Texture2D NPC2Texture;
    private Texture2D currentTexture;
    private Vector2 spritePos = new Vector2(100, 100);
    private float speed = 100f;
    private float animationTimer = 0f;
    private float animationSpeed = 0.15f;
    private float movementTimer = 0f;
    private float movementDuration = 3f;
    private int direction = 0;

    public NPC(Texture2D NPCTexture, Texture2D NPC2Texture)
    {
        this.NPCTexture = NPCTexture;
        this.NPC2Texture = NPC2Texture;

        currentTexture = NPCTexture;
    }

    public Rectangle Bounds => new Rectangle(
    (int)spritePos.X,
    (int)spritePos.Y,
    64,
    64
);



public void Update(GameTime gameTime, Hero hero)
{
    float deltaTime =
        (float)gameTime.ElapsedGameTime.TotalSeconds;

    Vector2 movement = Vector2.Zero;

    // Calculate the next position
    Vector2 newPos = spritePos;

    switch (direction)
    {
        case 0:
            movement.X = speed * deltaTime;
            break;

        case 1:
            movement.Y = speed * deltaTime;
            break;

        case 2:
            movement.X = -speed * deltaTime;
            break;

        case 3:
            movement.Y = -speed * deltaTime;
            break;
    }

    newPos += movement;

    Rectangle newBounds = new Rectangle(
        (int)newPos.X,
        (int)newPos.Y,
        64,
        64
    );

    // Move and animate only if the NPC won't collide with the hero
    if (!newBounds.Intersects(hero.Bounds))
    {
        spritePos = newPos;

        // The NPC is moving, so animate between textures
        animationTimer += deltaTime;

        if (animationTimer >= animationSpeed)
        {
            animationTimer -= animationSpeed;

            currentTexture = currentTexture == NPCTexture
                ? NPC2Texture
                : NPCTexture;
        }

        // Track movement duration
        movementTimer += deltaTime;

        if (movementTimer >= movementDuration)
        {
            movementTimer -= movementDuration;
            direction = (direction + 1) % 4;
        }
    }
    else
    {
        // Reset to the default texture when blocked
        currentTexture = NPCTexture;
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