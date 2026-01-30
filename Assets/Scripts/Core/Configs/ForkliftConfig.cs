using UnityEngine;

namespace ForkliftSimulator.Core.Configs
{
    [CreateAssetMenu(fileName = "ForkliftConfig", menuName = "ForkliftSimulator/Forklift Config")]
    public class ForkliftConfig : ScriptableObject
    {
        [Header("Engine")]
        [SerializeField] private float _maxFuel = 100f;
        [SerializeField] private float _fuelConsumptionRate = 0.5f;
        [SerializeField] private float _lowFuelThreshold = 0.5f;
        [SerializeField] private float _lowFuelSpeedMultiplier = 0.5f;

        [Header("Physics")]
        [SerializeField] private float _maxSpeed = 20f;
        [SerializeField] private float _maxSteerAngle = 45f;
        [SerializeField] private float _motorTorque = 1500f;
        [SerializeField] private float _brakeTorque = 3000f;
        [SerializeField] private float _reverseTorque = 500f;
        [SerializeField] private float _downforce = 100f;
        [SerializeField] private Vector3 _centerOfMass = new Vector3(0f, -0.5f, 0.3f);
        [Range(0, 1)] [SerializeField] private float _steerHelper = 0.5f;
        [Range(0, 1)] [SerializeField] private float _tractionControl = 0.5f;
        [SerializeField] private float _slipLimit = 0.3f;

        [Header("Fork Mechanism")]
        [SerializeField] private float _forkSpeed = 1f;
        [SerializeField] private float _forkMinHeight = 0f;
        [SerializeField] private float _forkMaxHeight = 3f;
        [SerializeField] private float _mastMaxHeight = 1.5f;

        public float MaxFuel => _maxFuel;
        public float FuelConsumptionRate => _fuelConsumptionRate;
        public float LowFuelThreshold => _lowFuelThreshold;
        public float LowFuelSpeedMultiplier => _lowFuelSpeedMultiplier;

        public float MaxSpeed => _maxSpeed;
        public float MaxSteerAngle => _maxSteerAngle;
        public float MotorTorque => _motorTorque;
        public float BrakeTorque => _brakeTorque;
        public float ReverseTorque => _reverseTorque;
        public float Downforce => _downforce;
        public Vector3 CenterOfMass => _centerOfMass;
        public float SteerHelper => _steerHelper;
        public float TractionControl => _tractionControl;
        public float SlipLimit => _slipLimit;

        public float ForkSpeed => _forkSpeed;
        public float ForkMinHeight => _forkMinHeight;
        public float ForkMaxHeight => _forkMaxHeight;
        public float MastMaxHeight => _mastMaxHeight;
    }
}
