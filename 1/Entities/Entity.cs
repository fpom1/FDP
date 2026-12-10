using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public abstract class Entity
{
    public Vector2 Position { get; set; }

    public Collider Collider { get; protected set; }

    public Entity(Vector2 position, int width, int height)
    {
        Position = position;

        Collider = new Collider(
            new Rectangle(
                (int)position.X,
                (int)position.Y,
                width,
                height
            )
        );
    }

    public void UpdateCollider()
{
    Collider.Bounds = new Rectangle(
        (int)Position.X,
        (int)Position.Y,
        Collider.Bounds.Width,
        Collider.Bounds.Height
    );
}

    public virtual void Update(GameTime gameTime)
    {
        Collider.Bounds = new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            Collider.Bounds.Width,
            Collider.Bounds.Height
        );
    }
}