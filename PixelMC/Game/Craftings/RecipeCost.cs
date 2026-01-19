using PixelMC.Items;

namespace PixelMC.Craftings
{
    public class RecipeCost
    {
        public Item Item { get; }
        public int Count { get; }

        public RecipeCost(Item item, int count)
        {
            Item = item;
            Count = count;
        }
    }
}