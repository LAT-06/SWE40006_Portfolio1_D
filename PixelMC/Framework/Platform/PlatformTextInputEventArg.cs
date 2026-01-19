using Microsoft.Xna.Framework.Input;
using System;

namespace PixelMC.Framework.Platform
{
    public class PlatformTextInputEventArg : EventArgs
    {
        public char Character { get; }
        public Keys Key { get; }

        public PlatformTextInputEventArg(char character, Keys key = Keys.None)
        {
            Character = character;
            Key = key;
        }
    }
}