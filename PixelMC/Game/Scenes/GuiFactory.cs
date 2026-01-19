using PixelMC.Framework.UI;
using PixelMC.Framework.Extension;
using Microsoft.Xna.Framework;

namespace PixelMC.Scenes
{
    public static class GuiFactory
    {
        public static Widget CreateSplitContainer(Rectangle bound, string panelATitle, Widget panelAContent,
            string panelBTitle, Widget panelBContent)
        {
            return new LayoutTile()
            {
                UnitBound = bound,
                Dock = Dock.Fill,
                Children =
                {
                    new WidgetPanel()
                    {
                        UnitBound = new Rectangle(0, 0, 400, 480),
                        Anchor = Anchor.Center,
                        Origine = Anchor.Left,
                        Dock = Dock.Left,
                        Content = new LayoutDock()
                        {
                            Children =
                            {
                                new WidgetLabel {Text = panelATitle, Font = Resources.FontAlagard, Dock = Dock.Top},
                                panelAContent
                            }
                        }
                    },
                    new WidgetPanel()
                    {
                        UnitBound = new Rectangle(0, 0, 400, 480),
                        Anchor = Anchor.Center,
                        Origine = Anchor.Right,
                        Dock = Dock.Right,
                        Content = new LayoutDock()
                        {
                            Children =
                            {
                                new WidgetLabel {Text = panelBTitle, Font = Resources.FontAlagard, Dock = Dock.Top},
                                panelBContent
                            }
                        }
                    }
                }
            };
        }
    }
}