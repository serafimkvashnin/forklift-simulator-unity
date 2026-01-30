using System;
using ForkliftSimulator.Core.Interfaces;
using UniRx;
using Zenject;

namespace ForkliftSimulator
{
    public class ForkliftFacade : ITickable, IDisposable
    {
        private readonly IForkliftInput _input;
        private readonly IForkliftEngine _engine;
        private readonly IForkliftPhysics _physics;
        private readonly IForkMechanism _forkMechanism;

        private readonly CompositeDisposable _disposables = new();

        public IReadOnlyReactiveProperty<bool> IsEngineRunning => _engine.IsRunning;
        public IReadOnlyReactiveProperty<float> FuelLevel => _engine.FuelLevel;
        public IReadOnlyReactiveProperty<float> SpeedMultiplier => _engine.SpeedMultiplier;
        public IReadOnlyReactiveProperty<float> ForkHeight => _forkMechanism.CurrentHeight;
        public IReadOnlyReactiveProperty<float> NormalizedForkHeight => _forkMechanism.NormalizedHeight;

        public float CurrentSpeed => _physics.CurrentSpeed;

        [Inject]
        public ForkliftFacade(
            IForkliftInput input,
            IForkliftEngine engine,
            IForkliftPhysics physics,
            IForkMechanism forkMechanism)
        {
            _input = input;
            _engine = engine;
            _physics = physics;
            _forkMechanism = forkMechanism;

            Initialize();
        }

        private void Initialize()
        {
            _engine.SpeedMultiplier
                .Subscribe(multiplier => _physics.SetSpeedMultiplier(multiplier))
                .AddTo(_disposables);
        }

        public void Tick()
        {
            if (!_engine.IsRunning.Value)
            {
                _physics.Move(0f, 0f, 1f, 1f);
                return;
            }

            float horizontal = _input.Horizontal.Value;
            float vertical = _input.Vertical.Value;
            bool handbrake = _input.Handbrake.Value;

            _physics.Move(horizontal, vertical, 0f, handbrake ? 1f : 0f);

            if (UnityEngine.Mathf.Abs(vertical) > 0.1f)
            {
                _engine.ConsumeFuel(0.1f * UnityEngine.Time.deltaTime);
            }
        }

        public void Dispose()
        {
            _disposables?.Dispose();
        }
    }
}
