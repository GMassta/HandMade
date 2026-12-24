using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikeZoneRig : MonoBehaviour
    {
        [SerializeField] private BikeInstance _prefab;
        [SerializeField] private List<BikeZoneVolume> _zones = new();
        [SerializeField] private BikeZoneVolume _issueZone;
        [SerializeField] private BikeZoneVolume _workArea;
        [SerializeField] private BikeZoneHighlighter _highlighter;
        [SerializeField] private Material _ghostMaterial;
        [SerializeField] private float _floorHeight;
        [SerializeField] private float _pickDistance = 100f;
        [SerializeField] private LayerMask _bikeMask;

        public BikeInstance Prefab => _prefab;
        public IReadOnlyList<BikeZoneVolume> Zones => _zones;
        public BikeZoneVolume IssueZone => _issueZone;
        public BikeZoneVolume WorkArea => _workArea;
        public BikeZoneHighlighter Highlighter => _highlighter;
        public Material GhostMaterial => _ghostMaterial;
        public float FloorHeight => _floorHeight;
        public float PickDistance => _pickDistance;
        public LayerMask BikeMask => _bikeMask;
    }
}