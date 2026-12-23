using UnityEngine;

namespace YemenDrivingSimulator.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class WheelColliderVehicleController : MonoBehaviour
    {
        [SerializeField] private VehicleInputSource inputSource;
        [SerializeField] private VehicleDrivetrain drivetrain;
        [SerializeField] private VehicleAxle[] axles;
        [SerializeField, Min(0f)] private float maxMotorTorque = 1800f;
        [SerializeField, Min(0f)] private float maxBrakeTorque = 3000f;
        [SerializeField, Min(0f)] private float maxHandbrakeTorque = 5000f;
        [SerializeField, Range(0f, 60f)] private float maxSteeringAngle = 32f;
        [SerializeField, Range(0f, 1f)] private float highSpeedSteeringFactor = 0.45f;
        [SerializeField, Min(1f)] private float steeringFadeSpeedKph = 100f;
        [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.35f, 0f);

        private Rigidbody vehicleBody;
        private int drivenWheelCount;

        public float SpeedKph => vehicleBody == null ? 0f : vehicleBody.velocity.magnitude * 3.6f;
        public float SignedSpeedKph => vehicleBody == null
            ? 0f
            : Vector3.Dot(vehicleBody.velocity, transform.forward) * 3.6f;
        public float EngineRpm => drivetrain == null ? 0f : drivetrain.EngineRpm;
        public VehicleDrivetrain Drivetrain => drivetrain;
        public bool IsGrounded => axles != null && AnyWheelGrounded();

        public void Configure(
            VehicleInputSource configuredInputSource,
            VehicleDrivetrain configuredDrivetrain,
            VehicleAxle[] configuredAxles,
            Vector3 configuredCenterOfMass)
        {
            inputSource = configuredInputSource;
            drivetrain = configuredDrivetrain;
            axles = configuredAxles;
            centerOfMassOffset = configuredCenterOfMass;
        }

        private void Awake()
        {
            vehicleBody = GetComponent<Rigidbody>();
            vehicleBody.centerOfMass = centerOfMassOffset;

            if (inputSource == null)
            {
                inputSource = GetComponent<VehicleInputSource>();
            }

            if (drivetrain == null)
            {
                drivetrain = GetComponent<VehicleDrivetrain>();
            }

            if (inputSource == null)
            {
                Debug.LogError($"{nameof(WheelColliderVehicleController)} requires a {nameof(VehicleInputSource)}.", this);
                enabled = false;
                return;
            }

            if (axles == null || axles.Length == 0)
            {
                Debug.LogError($"{nameof(WheelColliderVehicleController)} requires at least one configured axle.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < axles.Length; i++)
            {
                if (axles[i] == null || !axles[i].IsConfigured)
                {
                    Debug.LogError($"Axle {i} must have both left and right WheelColliders assigned.", this);
                    enabled = false;
                    return;
                }

                drivenWheelCount += axles[i].DrivenWheelCount;
            }

            if (drivenWheelCount == 0)
            {
                Debug.LogError("At least one configured axle must be marked as driven.", this);
                enabled = false;
            }
        }

        private void FixedUpdate()
        {
            VehicleInput input = inputSource.ConsumeFixedStep();
            float signedSpeedKph = SignedSpeedKph;
            float speedFactor = Mathf.Clamp01(SpeedKph / steeringFadeSpeedKph);
            float steeringScale = Mathf.Lerp(1f, highSpeedSteeringFactor, speedFactor);
            float steeringAngle = input.Steering * maxSteeringAngle * steeringScale;
            float totalMotorTorque = drivetrain == null
                || !drivetrain.isActiveAndEnabled
                ? input.Throttle * maxMotorTorque
                : drivetrain.Simulate(input, signedSpeedKph, Time.fixedDeltaTime);
            float motorTorquePerWheel = totalMotorTorque / drivenWheelCount;
            float serviceBrakeTorque = input.Brake * maxBrakeTorque;
            float handbrakeTorque = input.Handbrake * maxHandbrakeTorque;

            for (int i = 0; i < axles.Length; i++)
            {
                axles[i].Apply(
                    steeringAngle,
                    motorTorquePerWheel,
                    serviceBrakeTorque,
                    handbrakeTorque);
            }
        }

        private void LateUpdate()
        {
            if (axles == null)
            {
                return;
            }

            for (int i = 0; i < axles.Length; i++)
            {
                if (axles[i] != null)
                {
                    axles[i].SynchronizeVisuals();
                }
            }
        }

        private bool AnyWheelGrounded()
        {
            for (int i = 0; i < axles.Length; i++)
            {
                if (axles[i] != null && axles[i].IsConfigured
                    && (axles[i].LeftWheelGrounded || axles[i].RightWheelGrounded))
                {
                    return true;
                }
            }

            return false;
        }

        private void OnValidate()
        {
            maxMotorTorque = Mathf.Max(0f, maxMotorTorque);
            maxBrakeTorque = Mathf.Max(0f, maxBrakeTorque);
            maxHandbrakeTorque = Mathf.Max(0f, maxHandbrakeTorque);
            steeringFadeSpeedKph = Mathf.Max(1f, steeringFadeSpeedKph);
        }
    }
}
