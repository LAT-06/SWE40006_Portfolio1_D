using PixelMC.Entities.Components;
using PixelMC.Framework.Extension;
using PixelMC.Framework.Graphic;
using PixelMC.Items;
using PixelMC.Registry;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PixelMC.Entities
{
    public class Belt : Entity
    {
        private static Sprite[] _sprites;

        public Belt()
        {
            SortingOffset = -16;

            if (_sprites == null)
                _sprites = new Sprite[]
                {
                    new Sprite(Resources.TileEntities, new Point(10, 0)),
                    new Sprite(Resources.TileEntities, new Point(10, 1)),
                    new Sprite(Resources.TileEntities, new Point(10, 2)),
                    new Sprite(Resources.TileEntities, new Point(10, 3))
                };

            AddComponent(new ComponentBreakable());
            AddComponent(new ComponentDropable {Items = {new Drop(ITEMS.BELT, 1f, 1, 1)}});
        }

        public override void OnUpdate(GameTime gameTime)
        {
            Level
                .QueryEntity(Coordinates)
                .ForEarch(x => x.GetComponent<ComponentMove>()?.MoveTo(FacingCoordinates, 0.5f));
        }

        public override void OnDraw(SpriteBatch spriteBatch, GameTime gameTime)
        {
            _sprites[(int) Facing].Draw(spriteBatch, new Rectangle((int) X - 8, (int) Y - 8, 16, 16), Color.White);
        }
    }
}