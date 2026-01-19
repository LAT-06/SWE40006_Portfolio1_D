using PixelMC.Entities;

namespace PixelMC.Tiles.Components
{
    public class GroundTile : TileComponent
    {
        public float MoveSpeed { get; set; } = 1f;

        public virtual void SteppedOn(Entity entity, Coordinates coords)
        {
        }
    }
}