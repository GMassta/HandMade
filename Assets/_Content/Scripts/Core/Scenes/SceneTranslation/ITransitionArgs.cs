namespace Core.Scenes.SceneTranslation
{
    public interface ITransitionArgs
    {
        void Set<TArgs>(TArgs args) where TArgs : class;
        TArgs Take<TArgs>() where TArgs : class;
        void Clear();
    }
}