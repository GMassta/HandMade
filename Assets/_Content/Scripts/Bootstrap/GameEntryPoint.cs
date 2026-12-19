using VContainer.Unity;

namespace _Content.Scripts.Bootstrap
{
    public class GameEntryPoint : IStartable
    {
        private readonly GameController _input;

        public GameEntryPoint(GameController input) => _input = input;

        public void Start() => _input.Enable();
    }
}