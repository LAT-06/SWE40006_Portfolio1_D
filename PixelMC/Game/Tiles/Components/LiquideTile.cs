using PixelMC.Entities;
using PixelMC.Entities.Components;

namespace PixelMC.Tiles.Components
{
    public class LiquideTile : SolideTile
    {
        public override bool CanPassThrought(Entity entity)
        {
            return entity.HasComponent<ComponentSwim>();
        }
    }
}