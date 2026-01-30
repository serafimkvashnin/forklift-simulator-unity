using UniRx;

namespace ForkliftSimulator.Core.Interfaces
{
    public interface IForkliftInput
    {
        IReadOnlyReactiveProperty<float> Horizontal { get; }
        IReadOnlyReactiveProperty<float> Vertical { get; }
        IReadOnlyReactiveProperty<bool> ForkUp { get; }
        IReadOnlyReactiveProperty<bool> ForkDown { get; }
        IReadOnlyReactiveProperty<bool> EngineToggle { get; }
        IReadOnlyReactiveProperty<bool> Handbrake { get; }
    }
}
