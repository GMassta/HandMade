namespace _Content.Scripts.Gameplay.Settings
{
    public interface ISettingsStorage
    {
        GameSettings Load();
        void Save(GameSettings settings);
    }
}