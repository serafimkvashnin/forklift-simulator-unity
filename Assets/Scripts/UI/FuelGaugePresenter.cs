using System;
using DG.Tweening;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace ForkliftSimulator.UI
{
    public class FuelPresenter : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image _fillImage;
        [SerializeField] private Slider _fillSlider;
        [SerializeField] private TextMeshProUGUI _percentageText;
        [SerializeField] private Image _warningIcon;

        [Header("Settings")]
        [SerializeField] private float _animationDuration = 0.3f;
        [SerializeField] private Color _normalColor = Color.green;
        [SerializeField] private Color _lowFuelColor = Color.red;
        [SerializeField] private float _lowFuelThreshold = 0.5f;

        private ForkliftFacade _forklift;
        private CompositeDisposable _disposables = new();
        private Tweener _fillTweener;

        [Inject]
        public void Construct(ForkliftFacade forklift)
        {
            _forklift = forklift;
        }

        private void Start()
        {
            _forklift.FuelLevel
                .Subscribe(UpdateFuelDisplay)
                .AddTo(_disposables);

            _forklift.FuelLevel
                .Select(fuel => fuel / 100f < _lowFuelThreshold)
                .DistinctUntilChanged()
                .Subscribe(showWarning =>
                {
                    _warningIcon.gameObject.SetActive(showWarning);
                    if (showWarning)
                    {
                        _warningIcon.DOFade(0.3f, 0.5f)
                            .SetLoops(-1, LoopType.Yoyo)
                            .SetEase(Ease.InOutSine);
                    }
                    else
                    {
                        _warningIcon.DOKill();
                        var color = _warningIcon.color;
                        color.a = 1f;
                        _warningIcon.color = color;
                    }
                })
                .AddTo(_disposables);
        }

        private void UpdateFuelDisplay(float fuelLevel)
        {
            float normalizedFuel = fuelLevel / 100f;

            _fillTweener?.Kill();
            _fillTweener = _fillSlider.DOValue(normalizedFuel, _animationDuration)
                .SetEase(Ease.OutQuad);

            Color targetColor = normalizedFuel < _lowFuelThreshold ? _lowFuelColor : _normalColor;
            _fillImage.DOColor(targetColor, _animationDuration);

            _percentageText.text = $"{Mathf.RoundToInt(fuelLevel)}%";
        }

        private void OnDestroy()
        {
            _fillTweener?.Kill();
            _disposables?.Dispose();
        }
    }
}
