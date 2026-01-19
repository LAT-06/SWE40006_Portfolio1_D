using PixelMC.Entities.Components;
using PixelMC.Entities.Components.AI;
using PixelMC.Entities.Components.AI.Behaviors;
using PixelMC.Framework.Graphic;
using PixelMC.Items;
using PixelMC.Registry;
using Microsoft.Xna.Framework;

namespace PixelMC.Entities
{
    public class Fish : Entity
    {
        public Fish()
        {
            AddComponent(new Agent(new BehaviorAnimal() { NaturalEnvironment = { TILES.WATER }, MoveSpeedWandering = 0.5f }));
            AddComponent(new RendererSprite(Resources.Sprites["entity/fish"]));
            AddComponent(new ComponentBreakable());
            AddComponent(new ComponentDropable {Items = {new Drop(ITEMS.RAW_FISH, 1f, 1, 1)}});
            AddComponent(new ComponentMove());
            AddComponent(new ComponentSwim {IsSwimingPainfull = false, ShowAnimation = false});
            AddComponent(new ComponentDropExperience(3));
        }
    }
}