using PixelMC.Entities;
using PixelMC.Tiles;
using System;

namespace PixelMC.Items.Tags
{
    public class ActionItemTag : InteractItemTag
    {
        public Action<Entity, Coordinates> Action;

        public override void InteracteOn(Entity user, Coordinates pos)
        {
            Action.Invoke(user, pos);
        }
    }
}