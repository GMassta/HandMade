namespace Core.Scenes
{
    public readonly struct SceneLoadProgress
    {
        public readonly float Value;
        public SceneLoadProgress(float v) => Value = v;
    }

    public readonly struct SceneLoadCompleted
    {
        public readonly string SceneId;
        public SceneLoadCompleted(string id) => SceneId = id;
    }
}