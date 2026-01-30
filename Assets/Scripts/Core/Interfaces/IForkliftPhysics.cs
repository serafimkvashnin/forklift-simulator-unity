namespace ForkliftSimulator.Core.Interfaces
{
    public interface IForkliftPhysics
    {
        float CurrentSpeed { get; }
        void Move(float steering, float acceleration, float brake, float handbrake);
        void SetSpeedMultiplier(float multiplier);
    }
}
