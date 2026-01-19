using PixelMC.Worlds;
using Microsoft.Xna.Framework.Graphics;

namespace PixelMC.Tiles.Renderers
{
    public abstract class TileRender
    {
        public Tile Tile { get; set; }

        public abstract void Draw(SpriteBatch spriteBatch, Coordinates coords, Level level);
    }
}