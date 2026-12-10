using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class Collider
{
    public Rectangle Bounds { get; set; }

    public Collider(Rectangle bounds)
    {
        Bounds = bounds;
    }

    public bool Intersects(Collider other)
    {
        return Bounds.Intersects(other.Bounds);
    }
}