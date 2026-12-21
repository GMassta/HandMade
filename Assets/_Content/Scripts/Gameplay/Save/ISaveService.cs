namespace _Content.Scripts.Gameplay.Save
{
    public interface ISaveService
    {
        bool Exists { get; }
        void Save(GameSaveData data);
        GameSaveData Load();
        void Delete();
    }
}