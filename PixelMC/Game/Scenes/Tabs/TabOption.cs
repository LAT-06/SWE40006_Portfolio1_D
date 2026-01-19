using PixelMC;
using PixelMC.Framework;
using PixelMC.Framework.Graphic;
using PixelMC.Framework.UI;
using PixelMC.Scenes.Widgets;
using System.DrawingCore;

namespace PixelMC.Scenes.Tabs
{
    public class TabOption : Tab
    {
        public TabOption()
        {
            // Icon: Hãy thay đổi Point(x, y) để có được icon "3 chấm" chính xác
            Icon = new Sprite(Resources.TileIcons, new Microsoft.Xna.Framework.Point(2, 4));

            var exitButton = new WidgetButton("Exit")
            {
                // Gắn nút này xuống đáy của khung chứa
                Dock = Dock.Bottom,

                // SỬA LỖI: Thay thế 'Margin' bằng 'UnitOffset'.
                // Giá trị Y là -16 sẽ đẩy nút lên trên 16 đơn vị so với vị trí đáy.
                UnitOffset = new Microsoft.Xna.Framework.Point(0, -16)
            }
            .RegisterMouseClickEvent((sender) =>
            {
                Rise.MonoGame.Exit();
            });

            // Sử dụng LayoutDock để có thể gắn nút xuống đáy
            var layout = new LayoutDock()
            {
                Children =
                {
                    exitButton
                }
            };

            Content = layout;
        }
    }
}
