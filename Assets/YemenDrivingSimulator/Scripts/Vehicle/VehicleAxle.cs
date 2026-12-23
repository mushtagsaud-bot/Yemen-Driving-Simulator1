using System;
using UnityEngine;

namespace YemenDrivingSimulator.Vehicle
{
    [Serializable]
    public sealed class VehicleAxle
    {
        [SerializeField] private WheelCollider leftWheel;
        [SerializeField] private WheelCollider rightWheel;
        [SerializeField] private Transform leftWheelVisual;
        [SerializeField] private Transform rightWheelVisual;
        [SerializeField] private bool steering;
        [SerializeField] private bool driven;
        [SerializeField] private bool serviceBrakes = true;
        [SerializeField] private bool handbrake;

        public bool IsConfigured => leftWheel != null && rightWheel != null;
        public bool IsDriven => driven;
        public int DrivenWheelCount => driven && IsConfigured ? 2 : 0;
        public bool LeftWheelGrounded => IsConfigured && leftWheel.isGrounded;
        public bool RightWheelGrounded => IsConfigured && rightWheel.isGrounded;

        public void Configure(
            WheelCollider left,
            WheelCollider right,
            Transform leftVisual,
            Transform rightVisual,
            bool canSteer,
            bool isDriven,
            bool hasServiceBrakes,
            bool hasHandbrake)
        {
            leftWheel = left;
            rightWheel = right;
            leftWheelVisual = leftVisual;
            rightWheelVisual = rightVisual;
            steering = canSteer;
            driven = isDriven;
            serviceBrakes = hasServiceBrakes;
            handbrake = hasHandbrake;
        }

        public void Apply(
            float steeringAngle,
            float motorTorquePerWheel,
            float serviceBrakeTorque,
            float handbrakeTorque)
        {
            if (!IsConfigured)
            {
                return;
            }

            leftWheel.steerAngle = steering ? steeringAngle : 0f;
            rightWheel.steerAngle = steering ? steeringAngle : 0f;

            float motorTorque = driven ? motorTorquePerWheel : 0f;
            leftWheel.motorTorque = motorTorque;
            rightWheel.motorTorque = motorTorque;

            float brakeTorque = (serviceBrakes ? serviceBrakeTorque : 0f)
                                + (handbrake ? handbrakeTorque : 0f);
            leftWheel.brakeTorque = brakeTorque;
            rightWheel.brakeTorque = brakeTorque;
        }

        public void SynchronizeVisuals()
        {
            SynchronizeVisual(leftWheel, leftWheelVisual);
            SynchronizeVisual(rightWheel, rightWheelVisual);
        }

        private static void SynchronizeVisual(WheelCollider wheel, Transform visual)
        {
            if (wheel == null || visual == null)
            {
                return;
            }

            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            visual.SetPositionAndRotation(position, rotation);
        }
    }
}
