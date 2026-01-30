using UniRx;

namespace ForkliftSimulator.Core.Interfaces
{
    public interface IForkliftEngine
    {
        IReadOnlyReactiveProperty<bool> IsRunning { get; }
        IReadOnlyReactiveProperty<float> FuelLevel { get; }
        IReadOnlyReactiveProperty<float> SpeedMultiplier { get; }

        void ToggleEngine();
        void ConsumeFuel(float amount);
    }
}
