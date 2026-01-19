using PixelMC.Entities;
using PixelMC.Tiles;

namespace PixelMC.Items.Tags
{
    public abstract class InteractItemTag : ItemTag
    {
        public abstract void InteracteOn(Entity user, Coordinates pos);
    }
}