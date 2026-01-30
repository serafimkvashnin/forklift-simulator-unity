using System;
using ForkliftSimulator.Core.Interfaces;
using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace ForkliftSimulator.Input
{
    public class ForkliftInputHandler : IForkliftInput, IInitializable, IDisposable
    {
        private readonly ReactiveProperty<float> _horizontal = new(0f);
        private readonly ReactiveProperty<float> _vertical = new(0f);
        private readonly ReactiveProperty<bool> _forkUp = new(false);
        private readonly ReactiveProperty<bool> _forkDown = new(false);
        private readonly ReactiveProperty<bool> _engineToggle = new(false);
        private readonly ReactiveProperty<bool> _handbrake = new(false);

        private ForkliftInputActions _inputActions;
        private readonly CompositeDisposable _disposables = new();

        public IReadOnlyReactiveProperty<float> Horizontal => _horizontal;
        public IReadOnlyReactiveProperty<float> Vertical => _vertical;
        public IReadOnlyReactiveProperty<bool> ForkUp => _forkUp;
        public IReadOnlyReactiveProperty<bool> ForkDown => _forkDown;
        public IReadOnlyReactiveProperty<bool> EngineToggle => _engineToggle;
        public IReadOnlyReactiveProperty<bool> Handbrake => _handbrake;

        public void Initialize()
        {
            _inputActions = new ForkliftInputActions();
            _inputActions.Enable();

            var forkliftMap = _inputActions.Forklift;

            Observable.EveryUpdate()
                .Subscribe(_ =>
                {
                    var moveInput = forkliftMap.Move.ReadValue<Vector2>();
                    _horizontal.Value = moveInput.x;
                    _vertical.Value = moveInput.y;
                })
                .AddTo(_disposables);

            Observable.EveryUpdate()
                .Subscribe(_ => _forkUp.Value = forkliftMap.ForkUp.IsPressed())
                .AddTo(_disposables);

            Observable.EveryUpdate()
                .Subscribe(_ => _forkDown.Value = forkliftMap.ForkDown.IsPressed())
                .AddTo(_disposables);

            Observable.EveryUpdate()
                .Subscribe(_ => _engineToggle.Value = forkliftMap.EngineToggle.WasPressedThisFrame())
                .AddTo(_disposables);

            Observable.EveryUpdate()
                .Subscribe(_ => _handbrake.Value = forkliftMap.Handbrake.IsPressed())
                .AddTo(_disposables);
        }

        public void Dispose()
        {
            _disposables?.Dispose();
            _inputActions?.Disable();
            _inputActions?.Dispose();

            _horizontal?.Dispose();
            _vertical?.Dispose();
            _forkUp?.Dispose();
            _forkDown?.Dispose();
            _engineToggle?.Dispose();
            _handbrake?.Dispose();
        }
    }
}
