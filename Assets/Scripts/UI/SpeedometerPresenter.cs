using System;
using DG.Tweening;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace ForkliftSimulator.UI
{
    public class SpeedometerPresenter : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _speedText;

        [Header("Settings")]
        [SerializeField] private float _maxSpeed = 20f;
        [SerializeField] private float _updateInterval = 0.1f;

        private ForkliftFacade _forklift;
        private CompositeDisposable _disposables = new();

        [Inject]
        public void Construct(ForkliftFacade forklift)
        {
            _forklift = forklift;
        }

        private void Start()
        {
            Observable.Interval(TimeSpan.FromSeconds(_updateInterval))
                .Subscribe(_ => UpdateSpeedometer())
                .AddTo(_disposables);
        }

        private void UpdateSpeedometer()
        {
            float speed = _forklift.CurrentSpeed;
            _speedText.text = $"{Mathf.RoundToInt(speed)} km/h";
        }

        private void OnDestroy()
        {
            _disposables?.Dispose();
        }
    }
}
