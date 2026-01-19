using PixelMC.Storage;

namespace PixelMC.Entities.Components
{
    public interface IEntityComponentSaveLoad
    {
        void OnGameSave(EntityStorage store);

        void OnGameLoad(EntityStorage store);
    }
}