using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PixelMC.Entities.Components
{
    public interface IEntityComponentOverlay
    {
        void Overlay(SpriteBatch spriteBatch, GameTime gameTime);
    }
}