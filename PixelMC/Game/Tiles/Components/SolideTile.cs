using PixelMC.Entities;

namespace PixelMC.Tiles.Components
{
    public class SolideTile : TileComponent
    {
        public virtual bool CanPassThrought(Entity entity)
        {
            return false;
        }
    }
}