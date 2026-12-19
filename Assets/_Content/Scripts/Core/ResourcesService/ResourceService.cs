using System;
using System.Collections.Generic;
using Core.Utils;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace Core.ResourcesService
{
    public class ResourceService : IResourceService, IDisposable
    {
        private readonly Dictionary<string, AsyncOperationHandle> _loadedAssets = new();

        public async UniTask<T> LoadAssetAsync<T>(string key) where T : class
        {
            if (string.IsNullOrEmpty(key))
            {
                CoreLog.Error("Ключ ресурса не может быть пустым");
                return null;
            }

            if (_loadedAssets.TryGetValue(key, out var cachedHandle))
            {
                if (cachedHandle.IsValid() && cachedHandle.IsDone)
                    return cachedHandle.Result as T;
            }

            try
            {
                var handle = Addressables.LoadAssetAsync<T>(key);
                await handle.ToUniTask();

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    _loadedAssets[key] = handle;
                    return handle.Result;
                }

                CoreLog.Error($"Ошибка загрузки ресурса '{key}': {handle.OperationException}");
                return null;
            }
            catch (Exception ex)
            {
                CoreLog.Error($"Исключение при загрузке '{key}': {ex.Message}");
                return null;
            }
        }

        public async UniTask<Sprite> LoadSpriteAsync(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                CoreLog.Error("Ключ спрайта не может быть пустым");
                return null;
            }

            return await LoadAssetAsync<Sprite>(key);
        }

        public async UniTask<Texture> LoadTextureAsync(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                CoreLog.Error("Ключ текстуры не может быть пустым");
                return null;
            }

            return await LoadAssetAsync<Texture>(key);
        }

        public async UniTask<GameObject> LoadGameObjectAsync(string key)
        {
            var prefab = await LoadAssetAsync<GameObject>(key);
            return prefab != null ? Object.Instantiate(prefab) : null;
        }

        public void UnloadAsset<T>(string key) where T : class
        {
            if (_loadedAssets.TryGetValue(key, out var handle))
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                    _loadedAssets.Remove(key);
                }
            }
        }

        public void UnloadAllAssets()
        {
            foreach (var handle in _loadedAssets.Values)
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }
            _loadedAssets.Clear();
        }

        public void Dispose() => UnloadAllAssets();
    }
}