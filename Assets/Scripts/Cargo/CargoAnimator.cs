using Cysharp.Threading.Tasks;
using DG.Tweening;
using ForkliftSimulator.Core.Configs;
using ForkliftSimulator.Core.Interfaces;
using UnityEngine;
using Zenject;

namespace ForkliftSimulator.Cargo
{
    public class CargoAnimator : ICargoAnimator
    {
        private readonly CargoConfig _config;

        [Inject]
        public CargoAnimator(CargoConfig config)
        {
            _config = config;
        }

        public async UniTask PlaySpawnAnimation(Transform cargo, Vector3 targetPosition, float duration)
        {
            Vector3 startPosition = targetPosition + Vector3.up * _config.SpawnHeightOffset;
            cargo.position = startPosition;

            Sequence sequence = DOTween.Sequence();

            sequence.Append(cargo.DOMove(targetPosition, duration).SetEase(Ease.OutQuad));

            sequence.Join(cargo.DORotate(
                new Vector3(0f, _config.SpawnRotationSpeed * duration, 0f),
                duration,
                RotateMode.FastBeyond360
            ).SetEase(Ease.Linear));

            await sequence.AsyncWaitForCompletion();
        }

        public async UniTask PlayUnloadAnimation(Transform cargo, float duration)
        {
            Vector3 startPosition = cargo.position;
            Vector3 endPosition = startPosition + Vector3.up * _config.UnloadHeightOffset;

            Sequence sequence = DOTween.Sequence();

            sequence.Append(cargo.DOMove(endPosition, duration).SetEase(Ease.InQuad));

            sequence.Join(cargo.DORotate(
                new Vector3(
                    _config.UnloadRotationSpeed * duration,
                    _config.UnloadRotationSpeed * duration,
                    _config.UnloadRotationSpeed * duration
                ),
                duration,
                RotateMode.FastBeyond360
            ).SetEase(Ease.InQuad));

            sequence.Join(cargo.DOScale(Vector3.zero, duration).SetEase(Ease.InQuad));

            await sequence.AsyncWaitForCompletion();

            Object.Destroy(cargo.gameObject);
        }
    }
}
