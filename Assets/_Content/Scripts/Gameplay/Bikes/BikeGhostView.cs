using System;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikeGhostView : IDisposable
    {
        private readonly BikeZoneRig _rig;
        private BikeInstance _instance;

        public BikeGhostView(BikeZoneRig rig) => _rig = rig;

        public void Show(Vector3 position)
        {
            EnsureInstance();
            if (_instance == null)
                return;

            _instance.gameObject.SetActive(true);
            _instance.transform.position = position;
        }

        public void Move(Vector3 position)
        {
            if (_instance == null)
                return;

            _instance.transform.position = position;
        }

        public void Hide()
        {
            if (_instance == null)
                return;

            _instance.gameObject.SetActive(false);
        }

        public void Dispose()
        {
            if (_instance == null)
                return;

            UnityEngine.Object.Destroy(_instance.gameObject);
            _instance = null;
        }

        private void EnsureInstance()
        {
            if (_instance != null || _rig.Prefab == null)
                return;

            _instance = UnityEngine.Object.Instantiate(_rig.Prefab);
            _instance.enabled = false;

            foreach (var collider in _instance.GetComponentsInChildren<Collider>())
                collider.enabled = false;

            foreach (var renderer in _instance.GetComponentsInChildren<Renderer>())
                renderer.sharedMaterial = _rig.GhostMaterial;

            _instance.gameObject.SetActive(false);
        }
    }
}