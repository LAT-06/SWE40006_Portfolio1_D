using System.Collections.Generic;
using PixelMC.Craftings;

namespace PixelMC.Entities.Components
{
    public class ComponentCraftingStation : EntityComponent
    {
        public List<Recipe> Recipes { get; }

        public ComponentCraftingStation(List<Recipe> recipes)
        {
            Recipes = recipes;
        }
    }
}