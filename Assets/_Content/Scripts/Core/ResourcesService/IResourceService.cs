using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core.ResourcesService
{
    public interface IResourceService
    {
        UniTask<T> LoadAssetAsync<T>(string key) where T : class;
        UniTask<Sprite> LoadSpriteAsync(string key);
        UniTask<Texture> LoadTextureAsync(string key);
        UniTask<GameObject> LoadGameObjectAsync(string key);
        void UnloadAsset<T>(string key) where T : class;
        void UnloadAllAssets();
    }
}