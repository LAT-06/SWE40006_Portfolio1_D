using PixelMC.Framework;
using PixelMC.Framework.UI;
using Microsoft.Xna.Framework;

namespace PixelMC.Scenes.Menus
{
    public class Menu : WidgetPanel
    {
        public GameState GameState;
        public bool PauseGame { get; set; } = false;
        public bool EscapeToClose { get; set; } = false;

        public Menu(GameState gameState)
        {
            GameState = gameState;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (Rise.Input.KeyTyped(Microsoft.Xna.Framework.Input.Keys.Escape) && EscapeToClose)
            {
                GameState.CurrentMenu = new MenuInGame(GameState);
            }
        }
    }
}