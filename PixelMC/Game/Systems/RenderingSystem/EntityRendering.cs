using PixelMC.Entities;
using PixelMC.Entities.Components;
using PixelMC.Worlds;
using Microsoft.Xna.Framework;

namespace PixelMC.Systems.RenderingSystem
{
    public class SpriteRenderSystem : EntityDrawSystem
    {
        public SpriteRenderSystem()
        {
            Filter.AnyOf(typeof(RendererSprite), typeof(RendererCreature));
        }

        public override void Draw(Entity entity, LevelSpriteBatchPool pool, GameTime gameTime)
        {
            entity.GetComponent<Renderer>().Render(pool.Entities, entity, entity.Position, gameTime);
        }
    }
}