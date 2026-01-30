using System;
using ForkliftSimulator.Core.Configs;
using ForkliftSimulator.Core.Interfaces;
using UnityEngine;
using Zenject;

namespace ForkliftSimulator.Physics
{
    public class ForkliftPhysics : IForkliftPhysics
    {
        private readonly ForkliftConfig _config;
        private readonly Rigidbody _rigidbody;
        private readonly WheelCollider[] _wheelColliders;
        private readonly Transform[] _wheelMeshes;

        private float _speedMultiplier = 1f;
        private float _currentTorque;
        private float _steerAngle;
        private float _oldRotation;

        public float CurrentSpeed => _rigidbody.linearVelocity.magnitude * 3.6f;

        [Inject]
        public ForkliftPhysics(
            ForkliftConfig config,
            Rigidbody rigidbody,
            [Inject(Id = "WheelColliders")] WheelCollider[] wheelColliders,
            [Inject(Id = "WheelMeshes")] Transform[] wheelMeshes)
        {
            _config = config;
            _rigidbody = rigidbody;
            _wheelColliders = wheelColliders;
            _wheelMeshes = wheelMeshes;

            Initialize();
        }

        private void Initialize()
        {
            _rigidbody.centerOfMass = _config.CenterOfMass;
            _currentTorque = _config.MotorTorque * (1 - _config.TractionControl);
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            _speedMultiplier = multiplier;
        }

        public void Move(float steering, float acceleration, float brake, float handbrake)
        {
            UpdateWheelMeshes();

            steering = Mathf.Clamp(steering, -1f, 1f);
            acceleration = Mathf.Clamp(acceleration, -1f, 1f);
            brake = Mathf.Clamp(brake, 0f, 1f);
            handbrake = Mathf.Clamp(handbrake, 0f, 1f);

            ApplySteering(steering);
            ApplyDrive(acceleration, brake);
            ApplyHandbrake(handbrake);
            ApplyDownforce();
            ApplySteerHelper();
            ApplyTractionControl();
            CapSpeed();
        }

        private void UpdateWheelMeshes()
        {
            for (int i = 0; i < _wheelColliders.Length && i < _wheelMeshes.Length; i++)
            {
                _wheelColliders[i].GetWorldPose(out Vector3 position, out Quaternion rotation);
                _wheelMeshes[i].position = position;
                _wheelMeshes[i].rotation = rotation;
            }
        }

        private void ApplySteering(float steering)
        {
            _steerAngle = -steering * _config.MaxSteerAngle;

            if (_wheelColliders.Length >= 4)
            {
                _wheelColliders[2].steerAngle = _steerAngle;
                _wheelColliders[3].steerAngle = _steerAngle;
            }
        }

        private void ApplyDrive(float acceleration, float brake)
        {
            float effectiveTorque = _currentTorque * _speedMultiplier;

            if (acceleration > 0)
            {
                float thrustTorque = acceleration * (effectiveTorque / _wheelColliders.Length);
                foreach (var wheel in _wheelColliders)
                {
                    wheel.motorTorque = thrustTorque;
                    wheel.brakeTorque = 0f;
                }
            }
            else if (acceleration < 0)
            {
                float reverseTorque = Mathf.Abs(acceleration) * _config.ReverseTorque * _speedMultiplier;
                foreach (var wheel in _wheelColliders)
                {
                    wheel.motorTorque = -reverseTorque;
                    wheel.brakeTorque = 0f;
                }
            }
            else
            {
                foreach (var wheel in _wheelColliders)
                {
                    wheel.motorTorque = 0f;
                }
            }

            if (brake > 0f)
            {
                foreach (var wheel in _wheelColliders)
                {
                    wheel.brakeTorque = _config.BrakeTorque * brake;
                }
            }
        }

        private void ApplyHandbrake(float handbrake)
        {
            if (handbrake <= 0f) return;

            if (_wheelColliders.Length >= 4)
            {
                float hbTorque = handbrake * float.MaxValue;
                _wheelColliders[2].brakeTorque = hbTorque;
                _wheelColliders[3].brakeTorque = hbTorque;
            }
        }

        private void ApplyDownforce()
        {
            _rigidbody.AddForce(-_rigidbody.transform.up * _config.Downforce * _rigidbody.linearVelocity.magnitude);
        }

        private void ApplySteerHelper()
        {
            foreach (var wheel in _wheelColliders)
            {
                wheel.GetGroundHit(out WheelHit hit);
                if (hit.normal == Vector3.zero)
                    return;
            }

            float currentRotation = _rigidbody.transform.eulerAngles.y;
            if (Mathf.Abs(_oldRotation - currentRotation) < 10f)
            {
                float turnAdjust = (currentRotation - _oldRotation) * _config.SteerHelper;
                Quaternion velRotation = Quaternion.AngleAxis(turnAdjust, Vector3.up);
                _rigidbody.linearVelocity = velRotation * _rigidbody.linearVelocity;
            }
            _oldRotation = currentRotation;
        }

        private void ApplyTractionControl()
        {
            foreach (var wheel in _wheelColliders)
            {
                wheel.GetGroundHit(out WheelHit hit);

                if (hit.forwardSlip >= _config.SlipLimit && _currentTorque >= 0)
                {
                    _currentTorque -= 10 * _config.TractionControl;
                }
                else
                {
                    _currentTorque += 10 * _config.TractionControl;
                    if (_currentTorque > _config.MotorTorque)
                    {
                        _currentTorque = _config.MotorTorque;
                    }
                }
            }
        }

        private void CapSpeed()
        {
            float speed = _rigidbody.linearVelocity.magnitude * 3.6f;
            float maxSpeed = _config.MaxSpeed * _speedMultiplier;

            if (speed > maxSpeed)
            {
                _rigidbody.linearVelocity = (maxSpeed / 3.6f) * _rigidbody.linearVelocity.normalized;
            }
        }
    }
}
