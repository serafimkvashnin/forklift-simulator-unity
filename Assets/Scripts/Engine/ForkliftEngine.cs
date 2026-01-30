using System;
using ForkliftSimulator.Core.Configs;
using ForkliftSimulator.Core.Interfaces;
using UniRx;
using Zenject;

namespace ForkliftSimulator.Engine
{
    public class ForkliftEngine : IForkliftEngine, IInitializable, ITickable, IDisposable
    {
        private readonly ForkliftConfig _config;
        private readonly IForkliftInput _input;

        private readonly ReactiveProperty<bool> _isRunning = new(false);
        private readonly ReactiveProperty<float> _fuelLevel = new(100f);
        private readonly ReactiveProperty<float> _speedMultiplier = new(1f);

        private readonly CompositeDisposable _disposables = new();

        public IReadOnlyReactiveProperty<bool> IsRunning => _isRunning;
        public IReadOnlyReactiveProperty<float> FuelLevel => _fuelLevel;
        public IReadOnlyReactiveProperty<float> SpeedMultiplier => _speedMultiplier;

        [Inject]
        public ForkliftEngine(ForkliftConfig config, IForkliftInput input)
        {
            _config = config;
            _input = input;
        }

        public void Initialize()
        {
            _fuelLevel.Value = _config.MaxFuel;

            _input.EngineToggle
                .Where(pressed => pressed)
                .Subscribe(_ => ToggleEngine())
                .AddTo(_disposables);

            _fuelLevel
                .Subscribe(fuel =>
                {
                    float normalizedFuel = fuel / _config.MaxFuel;
                    _speedMultiplier.Value = normalizedFuel < _config.LowFuelThreshold
                        ? _config.LowFuelSpeedMultiplier
                        : 1f;
                })
                .AddTo(_disposables);

            _fuelLevel
                .Where(fuel => fuel <= 0f)
                .Subscribe(_ =>
                {
                    _isRunning.Value = false;
                    _fuelLevel.Value = 0f;
                })
                .AddTo(_disposables);
        }

        public void Tick()
        {
            if (!_isRunning.Value) return;

            ConsumeFuel(_config.FuelConsumptionRate * UnityEngine.Time.deltaTime);
        }

        public void ToggleEngine()
        {
            if (_fuelLevel.Value <= 0f && !_isRunning.Value)
                return;

            _isRunning.Value = !_isRunning.Value;
        }

        public void ConsumeFuel(float amount)
        {
            if (!_isRunning.Value) return;

            _fuelLevel.Value = UnityEngine.Mathf.Max(0f, _fuelLevel.Value - amount);
        }

        public void Dispose()
        {
            _disposables?.Dispose();
            _isRunning?.Dispose();
            _fuelLevel?.Dispose();
            _speedMultiplier?.Dispose();
        }
    }
}
