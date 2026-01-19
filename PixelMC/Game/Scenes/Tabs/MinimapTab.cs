using PixelMC.Framework;
using PixelMC.Framework.Graphic;
using PixelMC.Framework.UI;
using PixelMC.Scenes.Menus;
using PixelMC.Scenes.Widgets;
using Microsoft.Xna.Framework;

namespace PixelMC.Scenes.Tabs
{
    public class MinimapTab : InventoryTab
    {
        public MinimapTab(GameState gameState) : base(gameState)
        {
            Icon = new Sprite(Resources.TileIcons, new Point(5, 4));

            var title = new WidgetLabel
            {
                Text = "Maps",
                Font = Resources.FontAlagard,
                Dock = Dock.Top
            };

            var minimap = new WidgetMinimap(gameState)
            {
                Dock = Dock.Fill
            };

            Content = new LayoutDock
            {
                Padding = new Spacing(16),
                Children = {title, minimap}
            };
        }
    }
}