using PixelMC.Framework;
using PixelMC.Framework.Graphic;
using PixelMC.Framework.UI;
using PixelMC.Scenes.Widgets;
using Microsoft.Xna.Framework;

namespace PixelMC.Scenes.Tabs
{
    public class EquipmentTab : Tab
    {
        public EquipmentTab()
        {
            Icon = new Sprite(Resources.TileIcons, new Point(4, 4));
            Content = new LayoutDock()
            {
                Padding = new Spacing(16),
                Children =
                {
                    new WidgetLabel
                    {
                        Text = "Equipment",
                        Font = Resources.FontAlagard,
                        Dock = Dock.Top
                    },
                }
            };
        }
    }
}