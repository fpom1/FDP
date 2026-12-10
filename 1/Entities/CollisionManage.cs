using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
public class CollisionManager
{
    public void MoveAndCollide(
        Entity entity,
        Vector2 movement,
        List<Rectangle> walls)
    {
        // Move horizontally first
        entity.Position = new Vector2(
            entity.Position.X + movement.X,
            entity.Position.Y
        );

        entity.UpdateCollider();

        foreach (Rectangle wall in walls)
        {
            if (entity.Collider.Bounds.Intersects(wall))
            {
                Rectangle bounds = entity.Collider.Bounds;

                if (movement.X > 0)
                {
                    entity.Position = new Vector2(
                        wall.Left - bounds.Width,
                        entity.Position.Y
                    );
                }
                else if (movement.X < 0)
                {
                    entity.Position = new Vector2(
                        wall.Right,
                        entity.Position.Y
                    );
                }

                entity.UpdateCollider();
            }
        }

        // Move vertically second
        entity.Position = new Vector2(
            entity.Position.X,
            entity.Position.Y + movement.Y
        );

        entity.UpdateCollider();

        foreach (Rectangle wall in walls)
        {
            if (entity.Collider.Bounds.Intersects(wall))
            {
                Rectangle bounds = entity.Collider.Bounds;

                if (movement.Y > 0)
                {
                    entity.Position = new Vector2(
                        entity.Position.X,
                        wall.Top - bounds.Height
                    );
                }
                else if (movement.Y < 0)
                {
                    entity.Position = new Vector2(
                        entity.Position.X,
                        wall.Bottom
                    );
                }

                entity.UpdateCollider();
            }
        }
    }
}