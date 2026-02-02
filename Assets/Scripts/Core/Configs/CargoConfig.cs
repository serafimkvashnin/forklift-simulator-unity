using UnityEngine;

namespace ForkliftSimulator.Core.Configs
{
    [CreateAssetMenu(fileName = "CargoConfig", menuName = "ForkliftSimulator/Cargo Config")]
    public class CargoConfig : ScriptableObject
    {
        [Header("Spawn Animation")]
        [SerializeField] private float _spawnAnimationDuration = 5f;
        [SerializeField] private float _spawnHeightOffset = 10f;
        [SerializeField] private float _spawnRotationSpeed = 360f;

        [Header("Unload Animation")]
        [SerializeField] private float _unloadAnimationDuration = 5f;
        [SerializeField] private float _unloadHeightOffset = 15f;
        [SerializeField] private float _unloadRotationSpeed = 720f;

        public float SpawnAnimationDuration => _spawnAnimationDuration;
        public float SpawnHeightOffset => _spawnHeightOffset;
        public float SpawnRotationSpeed => _spawnRotationSpeed;

        public float UnloadAnimationDuration => _unloadAnimationDuration;
        public float UnloadHeightOffset => _unloadHeightOffset;
        public float UnloadRotationSpeed => _unloadRotationSpeed;
    }
}
