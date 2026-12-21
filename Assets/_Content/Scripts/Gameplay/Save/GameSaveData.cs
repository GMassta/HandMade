namespace _Content.Scripts.Gameplay.Save
{
    public sealed class GameSaveData
    {
        public int Version { get; set; } = 1;
        public long SavedAtUnixSeconds { get; set; }
        public string SceneId { get; set; } = string.Empty;
    }
}