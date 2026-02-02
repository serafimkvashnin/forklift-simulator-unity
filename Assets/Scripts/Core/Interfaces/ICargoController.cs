using UnityEngine;

namespace ForkliftSimulator.Core.Interfaces
{
    public interface ICargoController
    {
        Transform SpawnCargo(Vector3 spawnPosition, Vector3 targetPosition);
        void UnloadCargo(Transform cargo);
    }
}
