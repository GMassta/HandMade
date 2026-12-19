using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Core.Scenes
{
    [CreateAssetMenu(fileName = "SceneCatalog", menuName = "Core/Scenes/SceneCatalog", order = 0)]
    public class SceneCatalog : ScriptableObject
    {
        [SerializeField] private List<SceneDefinition> scenes = new();

        private Dictionary<string, SceneDefinition> _map;

        public SceneDefinition GetById(string id)
        {
            _map ??= scenes.ToDictionary(s => s.SceneId);
            return !_map.TryGetValue(id, out var def)
                ? throw new KeyNotFoundException($"Scene '{id}' не найдена в каталоге")
                : def;
        }
    }
}