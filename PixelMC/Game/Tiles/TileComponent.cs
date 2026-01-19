using PixelMC.Worlds;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace PixelMC.Tiles
{
    public interface IDrawableTileComponent
    {
        void Draw(Tile tile, SpriteBatch spriteBatch, Coordinates coords, Dictionary<string, object> data, Level level,
            GameTime gameTime);
    }

    public interface IUpdatableTileComponent
    {
        void Update(Tile tile, Coordinates coords, Dictionary<string, object> data, Level level, GameTime gameTime);
    }

    public class TileComponent
    {
        public Tile AttachedTile { get; set; }
    }
}