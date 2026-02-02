using ForkliftSimulator.Core.Configs;
using ForkliftSimulator.Core.Interfaces;
using UnityEngine;
using Zenject;

namespace ForkliftSimulator.Platform
{
    public class SpawnPlatform : MonoBehaviour
    {
        private ICargoController _cargoController;
        private CargoConfig _config;

        [Inject]
        public void Construct(ICargoController cargoController, CargoConfig config)
        {
            _cargoController = cargoController;
            _config = config;
        }

        private void Start()
        {
            SpawnCargo();
        }

        public void SpawnCargo()
        {
            Vector3 spawnPosition = transform.position + Vector3.up * _config.SpawnHeightOffset;

            _cargoController.SpawnCargo(spawnPosition, transform.position);
        }
    }
}
