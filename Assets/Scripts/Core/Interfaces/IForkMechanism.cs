using UniRx;

namespace ForkliftSimulator.Core.Interfaces
{
    public interface IForkMechanism
    {
        IReadOnlyReactiveProperty<float> CurrentHeight { get; }
        IReadOnlyReactiveProperty<float> NormalizedHeight { get; }

        void RaiseFork();
        void LowerFork();
        void StopFork();
    }
}
