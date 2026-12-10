using System;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cool_game
{
    internal class ColoredSprite : ScaledSprite
    {
        public Color color;

        public ColoredSprite(Texture2D texture, Vector2 position, Color color) : base(texture, position)
        {
            this.color = color;
        }
    }
}