using UnityEngine;

namespace _Content.Scripts.Gameplay.Visitors
{
    public sealed class VisitorStageRig : MonoBehaviour
    {
        [SerializeField] private CharacterPoolDefinition _pool;
        [SerializeField] private VisitorAgent2D _agent;

        public CharacterPoolDefinition Pool => _pool;
        public VisitorAgent2D Agent => _agent;
    }
}