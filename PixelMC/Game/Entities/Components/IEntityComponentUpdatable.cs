using Microsoft.Xna.Framework;

namespace PixelMC.Entities.Components
{
    public interface IEntityComponentUpdatable
    {
        void Update(GameTime gameTime);
    }
}