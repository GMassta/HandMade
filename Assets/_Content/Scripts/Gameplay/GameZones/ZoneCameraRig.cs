using Unity.Cinemachine;
using UnityEngine;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class ZoneCameraRig : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera _entrance;
        [SerializeField] private CinemachineCamera _workbench;
        [SerializeField] private CinemachineCamera _storage;

        public CinemachineCamera Get(ZoneId zone) => zone switch
        {
            ZoneId.Entrance => _entrance,
            ZoneId.Workbench => _workbench,
            _ => _storage
        };
    }
}