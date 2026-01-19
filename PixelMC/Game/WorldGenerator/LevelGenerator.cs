using PixelMC.Registry;
using PixelMC.Worlds;
using System.Collections.Generic;

namespace PixelMC.WorldGenerator
{
    public class LevelGenerator
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "none";
        public LevelProperties Properties { get; set; } = LEVELS.SURFACE;
        public List<LevelFeature> Features { get; set; } = new List<LevelFeature>();
    }
}