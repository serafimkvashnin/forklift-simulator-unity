using ForkliftSimulator.Cargo;
using ForkliftSimulator.Core.Interfaces;
using UnityEngine;
using Zenject;

namespace ForkliftSimulator.Platform
{
    public class UnloadPlatform : MonoBehaviour
    {
        private ICargoController _cargoController;

        [Inject]
        public void Construct(ICargoController cargoController)
        {
            _cargoController = cargoController;
        }

        private void OnTriggerEnter(Collider other)
        {
            CargoMarker marker = other.GetComponentInParent<CargoMarker>();
            if (marker == null) return;

            _cargoController.UnloadCargo(marker.transform);
        }
    }
}
