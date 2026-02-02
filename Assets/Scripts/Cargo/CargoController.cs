using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using ForkliftSimulator.Core.Configs;
using ForkliftSimulator.Core.Interfaces;
using UnityEngine;
using Zenject;

namespace ForkliftSimulator.Cargo
{
    public class CargoController : ICargoController, IInitializable
    {
        private readonly ICargoAnimator _cargoAnimator;
        private readonly CargoConfig _config;
        private readonly GameObject _cargoPrefab;
        private readonly Dictionary<Transform, Rigidbody> _activeCargos = new();

        [Inject]
        public CargoController(
            ICargoAnimator cargoAnimator,
            CargoConfig config,
            [Inject(Id = "CargoPrefab")] GameObject cargoPrefab)
        {
            _cargoAnimator = cargoAnimator;
            _config = config;
            _cargoPrefab = cargoPrefab;
        }

        public void Initialize()
        {
        }

        public Transform SpawnCargo(Vector3 spawnPosition, Vector3 targetPosition)
        {
            GameObject cargoObject = Object.Instantiate(_cargoPrefab, spawnPosition, Quaternion.identity);
            Transform cargo = cargoObject.transform;
            Rigidbody rb = cargoObject.GetComponent<Rigidbody>();

            _activeCargos[cargo] = rb;

            SpawnCargoAsync(cargo, targetPosition, rb).Forget();

            return cargo;
        }

        public void UnloadCargo(Transform cargo)
        {
            if (!_activeCargos.ContainsKey(cargo))
            {
                return;
            }

            Rigidbody rb = _activeCargos[cargo];
            _activeCargos.Remove(cargo);

            UnloadCargoAsync(cargo, rb).Forget();
        }

        private async UniTaskVoid SpawnCargoAsync(Transform cargo, Vector3 targetPosition, Rigidbody rb)
        {
            rb.isKinematic = true;

            await _cargoAnimator.PlaySpawnAnimation(cargo, targetPosition, _config.SpawnAnimationDuration);

            rb.isKinematic = false;
        }

        private async UniTaskVoid UnloadCargoAsync(Transform cargo, Rigidbody rb)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;

            await _cargoAnimator.PlayUnloadAnimation(cargo, _config.UnloadAnimationDuration);
        }
    }
}
