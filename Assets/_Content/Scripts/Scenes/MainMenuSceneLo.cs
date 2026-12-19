using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Content.Scripts.Scenes
{
    public class MainMenuSceneLo: MonoBehaviour
    {
        private async void Awake()
        {
            for (int i = 0; i < 1000000; i++)
            {
                Debug.Log($"WORK {i}");
                await UniTask.Yield();
            }
        }
    }
}