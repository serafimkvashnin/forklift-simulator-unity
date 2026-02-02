using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ForkliftSimulator.Core.Interfaces
{
    public interface ICargoAnimator
    {
        UniTask PlaySpawnAnimation(Transform cargo, Vector3 targetPosition, float duration);
        UniTask PlayUnloadAnimation(Transform cargo, float duration);
    }
}
