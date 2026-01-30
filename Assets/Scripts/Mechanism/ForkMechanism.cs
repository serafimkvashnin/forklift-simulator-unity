using System;
using Cysharp.Threading.Tasks;
using ForkliftSimulator.Core.Configs;
using ForkliftSimulator.Core.Interfaces;
using UniRx;
using UnityEngine;
using Zenject;

namespace ForkliftSimulator.Mechanism
{
    public class ForkMechanism : IForkMechanism, ITickable, IDisposable
    {
        private readonly ForkliftConfig _config;
        private readonly IForkliftInput _input;
        private readonly IForkliftEngine _engine;
        private readonly Transform _forkTransform;
        private readonly Transform _mastTransform;

        private readonly ReactiveProperty<float> _currentHeight = new(0f);
        private readonly ReactiveProperty<float> _normalizedHeight = new(0f);

        private readonly CompositeDisposable _disposables = new();

        private bool _isRaising;
        private bool _isLowering;
        private bool _mastMoving;

        public IReadOnlyReactiveProperty<float> CurrentHeight => _currentHeight;
        public IReadOnlyReactiveProperty<float> NormalizedHeight => _normalizedHeight;

        [Inject]
        public ForkMechanism(
            ForkliftConfig config,
            IForkliftInput input,
            IForkliftEngine engine,
            [Inject(Id = "ForkTransform")] Transform forkTransform,
            [Inject(Id = "MastTransform")] Transform mastTransform)
        {
            _config = config;
            _input = input;
            _engine = engine;
            _forkTransform = forkTransform;
            _mastTransform = mastTransform;

            Initialize();
        }

        private void Initialize()
        {
            _currentHeight.Value = _forkTransform.localPosition.y;
            UpdateNormalizedHeight();

            _input.ForkUp
                .Subscribe(pressed => _isRaising = pressed)
                .AddTo(_disposables);

            _input.ForkDown
                .Subscribe(pressed => _isLowering = pressed)
                .AddTo(_disposables);
        }

        public void Tick()
        {
            if (!_engine.IsRunning.Value) return;

            if (_isRaising)
            {
                RaiseFork();
            }
            else if (_isLowering)
            {
                LowerFork();
            }
        }

        public void RaiseFork()
        {
            if (_currentHeight.Value >= _config.ForkMaxHeight) return;

            float newHeight = Mathf.MoveTowards(
                _currentHeight.Value,
                _config.ForkMaxHeight,
                _config.ForkSpeed * Time.deltaTime);

            SetForkHeight(newHeight);
            UpdateMastPosition();
        }

        public void LowerFork()
        {
            if (_currentHeight.Value <= _config.ForkMinHeight) return;

            float newHeight = Mathf.MoveTowards(
                _currentHeight.Value,
                _config.ForkMinHeight,
                _config.ForkSpeed * Time.deltaTime);

            SetForkHeight(newHeight);
            UpdateMastPosition();
        }

        public void StopFork()
        {
            _isRaising = false;
            _isLowering = false;
        }

        private void SetForkHeight(float height)
        {
            _currentHeight.Value = height;
            UpdateNormalizedHeight();

            Vector3 pos = _forkTransform.localPosition;
            pos.y = height;
            _forkTransform.localPosition = pos;
        }

        private void UpdateMastPosition()
        {
            if (_currentHeight.Value >= _config.MastMaxHeight)
            {
                _mastMoving = true;
                float mastProgress = (_currentHeight.Value - _config.MastMaxHeight) /
                                     (_config.ForkMaxHeight - _config.MastMaxHeight);

                Vector3 mastPos = _mastTransform.localPosition;
                mastPos.y = Mathf.Lerp(0f, _config.MastMaxHeight, mastProgress);
                _mastTransform.localPosition = mastPos;
            }
            else if (_mastMoving)
            {
                Vector3 mastPos = _mastTransform.localPosition;
                mastPos.y = 0f;
                _mastTransform.localPosition = mastPos;
                _mastMoving = false;
            }
        }

        private void UpdateNormalizedHeight()
        {
            _normalizedHeight.Value = Mathf.InverseLerp(
                _config.ForkMinHeight,
                _config.ForkMaxHeight,
                _currentHeight.Value);
        }

        public void Dispose()
        {
            _disposables?.Dispose();
            _currentHeight?.Dispose();
            _normalizedHeight?.Dispose();
        }
    }
}
