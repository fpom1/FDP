using System;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cool_game
{
    internal class ScaledSprite : Sprite
    {
        public Rectangle Rect
        {
            get
            {
                return new Rectangle((int)position.X, (int)position.Y, 48*5, 16*5);
            }
        }
        public ScaledSprite(Texture2D texture, Vector2 position) : base(texture, position)
        {
            
        }
    }
}