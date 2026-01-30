using System;
using DG.Tweening;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace ForkliftSimulator.UI
{
    public class EngineStatePresenter : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image _engineIcon;
        [SerializeField] private TextMeshProUGUI _stateText;

        [Header("Settings")]
        [SerializeField] private Color _engineOnColor = Color.green;
        [SerializeField] private Color _engineOffColor = Color.red;
        [SerializeField] private string _engineOnText = "ON";
        [SerializeField] private string _engineOffText = "OFF";

        private ForkliftFacade _forklift;
        private CompositeDisposable _disposables = new();

        [Inject]
        public void Construct(ForkliftFacade forklift)
        {
            _forklift = forklift;
        }

        private void Start()
        {
            _forklift.IsEngineRunning
                .Subscribe(isRunning =>
                {
                    Color targetColor = isRunning ? _engineOnColor : _engineOffColor;
                    _engineIcon.DOColor(targetColor, 0.2f);
                    _stateText.text = isRunning ? _engineOnText : _engineOffText;
                    _stateText.DOColor(targetColor, 0.2f);
                })
                .AddTo(_disposables);
        }

        private void OnDestroy()
        {
            _disposables?.Dispose();
        }
    }
}
