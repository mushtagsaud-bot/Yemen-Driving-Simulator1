using UnityEngine;

namespace YemenDrivingSimulator.Vehicle
{
    public enum TransmissionMode
    {
        Automatic,
        Manual
    }

    public sealed class VehicleDrivetrain : MonoBehaviour
    {
        [SerializeField] private TransmissionMode transmissionMode = TransmissionMode.Automatic;
        [SerializeField, Min(1f)] private float idleRpm = 850f;
        [SerializeField, Min(100f)] private float maximumRpm = 6500f;
        [SerializeField, Min(1f)] private float upshiftRpm = 5600f;
        [SerializeField, Min(1f)] private float downshiftRpm = 1700f;
        [SerializeField, Min(0f)] private float rpmResponse = 5200f;
        [SerializeField, Min(0.1f)] private float wheelRadius = 0.36f;
        [SerializeField, Min(0.1f)] private float finalDriveRatio = 3.9f;
        [SerializeField, Range(0.1f, 1f)] private float drivetrainEfficiency = 0.88f;
        [SerializeField, Range(0f, 1f)] private float automaticRpmCoupling = 0.82f;
        [SerializeField, Min(0f)] private float maximumWheelTorque = 12000f;
        [SerializeField, Min(0f)] private float reverseRatio = 3.2f;
        [SerializeField] private float[] forwardGearRatios = { 3.55f, 2.15f, 1.48f, 1.12f, 0.86f, 0.68f };
        [SerializeField] private AnimationCurve engineTorqueCurve = new AnimationCurve(
            new Keyframe(800f, 150f),
            new Keyframe(1800f, 270f),
            new Keyframe(3600f, 340f),
            new Keyframe(5200f, 300f),
            new Keyframe(6500f, 210f));

        private int currentGear = 1;
        private float engineRpm = 850f;

        public TransmissionMode Mode => transmissionMode;
        public int CurrentGear => currentGear;
        public int ForwardGearCount => forwardGearRatios == null ? 0 : forwardGearRatios.Length;
        public float EngineRpm => engineRpm;
        public string GearLabel => currentGear < 0 ? "R" : currentGear == 0 ? "N" : currentGear.ToString();

        private void Awake()
        {
            if (forwardGearRatios == null || forwardGearRatios.Length == 0)
            {
                Debug.LogError("Vehicle drivetrain requires at least one forward gear ratio.", this);
                enabled = false;
                return;
            }

            if (engineTorqueCurve == null || engineTorqueCurve.length == 0)
            {
                Debug.LogError("Vehicle drivetrain requires a non-empty engine torque curve.", this);
                enabled = false;
                return;
            }

            engineRpm = idleRpm;
        }

        public float Simulate(VehicleInput input, float signedSpeedKph, float deltaTime)
        {
            ApplyCommands(input, signedSpeedKph);

            float previousRpm = engineRpm;
            float rpmTarget = CalculateRpmTarget(input.Throttle, signedSpeedKph, input.Clutch);
            engineRpm = Mathf.MoveTowards(previousRpm, rpmTarget, rpmResponse * Mathf.Max(0f, deltaTime));

            if (transmissionMode == TransmissionMode.Automatic && currentGear > 0)
            {
                if (engineRpm >= upshiftRpm && currentGear < ForwardGearCount)
                {
                    currentGear++;
                }
                else if (engineRpm <= downshiftRpm && currentGear > 1)
                {
                    currentGear--;
                }
            }

            if (currentGear == 0 || input.Throttle <= 0f)
            {
                return 0f;
            }

            float clutchEngagement = transmissionMode == TransmissionMode.Automatic
                ? 1f
                : 1f - input.Clutch;
            float ratio = currentGear < 0
                ? -reverseRatio
                : forwardGearRatios[currentGear - 1];
            float engineTorque = Mathf.Max(0f, engineTorqueCurve.Evaluate(engineRpm));
            float wheelTorque = engineTorque
                                * input.Throttle
                                * ratio
                                * finalDriveRatio
                                * drivetrainEfficiency
                                * clutchEngagement;

            return Mathf.Clamp(wheelTorque, -maximumWheelTorque, maximumWheelTorque);
        }

        private void ApplyCommands(VehicleInput input, float signedSpeedKph)
        {
            TransmissionCommand commands = input.TransmissionCommands;
            if ((commands & TransmissionCommand.ToggleMode) != 0)
            {
                transmissionMode = transmissionMode == TransmissionMode.Automatic
                    ? TransmissionMode.Manual
                    : TransmissionMode.Automatic;

                if (transmissionMode == TransmissionMode.Automatic && currentGear == 0)
                {
                    currentGear = 1;
                }
            }

            if ((commands & TransmissionCommand.Neutral) != 0)
            {
                currentGear = 0;
            }

            if ((commands & TransmissionCommand.Reverse) != 0 && Mathf.Abs(signedSpeedKph) < 3f)
            {
                if (transmissionMode == TransmissionMode.Automatic || input.Clutch >= 0.5f)
                {
                    currentGear = -1;
                }
            }

            if ((commands & TransmissionCommand.Drive) != 0
                && currentGear <= 0
                && Mathf.Abs(signedSpeedKph) < 3f)
            {
                if (transmissionMode == TransmissionMode.Automatic)
                {
                    currentGear = 1;
                }
                else if (input.Clutch >= 0.5f)
                {
                    currentGear = 1;
                }
            }

            if (transmissionMode != TransmissionMode.Manual || input.Clutch < 0.5f)
            {
                return;
            }

            if ((commands & TransmissionCommand.ShiftUp) != 0)
            {
                currentGear = Mathf.Clamp(currentGear + 1, 1, ForwardGearCount);
            }
            else if ((commands & TransmissionCommand.ShiftDown) != 0)
            {
                currentGear = currentGear <= 1 ? 0 : currentGear - 1;
            }
        }

        private float CalculateRpmTarget(float throttle, float signedSpeedKph, float clutchPedal)
        {
            float freeRevRpm = Mathf.Lerp(idleRpm, maximumRpm, throttle);
            if (currentGear == 0)
            {
                return freeRevRpm;
            }

            float wheelRpm = Mathf.Abs(signedSpeedKph / 3.6f) / (2f * Mathf.PI * wheelRadius) * 60f;
            float selectedRatio = currentGear < 0 ? reverseRatio : forwardGearRatios[currentGear - 1];
            float coupledRpm = Mathf.Max(idleRpm, wheelRpm * selectedRatio * finalDriveRatio);
            float coupling = transmissionMode == TransmissionMode.Automatic
                ? automaticRpmCoupling
                : 1f - clutchPedal;

            return Mathf.Clamp(Mathf.Lerp(freeRevRpm, coupledRpm, coupling), idleRpm, maximumRpm);
        }

        private void OnValidate()
        {
            idleRpm = Mathf.Max(1f, idleRpm);
            maximumRpm = Mathf.Max(idleRpm + 1f, maximumRpm);
            upshiftRpm = Mathf.Clamp(upshiftRpm, idleRpm, maximumRpm);
            downshiftRpm = Mathf.Clamp(downshiftRpm, idleRpm, upshiftRpm);
            wheelRadius = Mathf.Max(0.1f, wheelRadius);
            finalDriveRatio = Mathf.Max(0.1f, finalDriveRatio);
            reverseRatio = Mathf.Max(0.1f, reverseRatio);
            maximumWheelTorque = Mathf.Max(0f, maximumWheelTorque);

            if (forwardGearRatios != null)
            {
                for (int i = 0; i < forwardGearRatios.Length; i++)
                {
                    if (float.IsNaN(forwardGearRatios[i]) || float.IsInfinity(forwardGearRatios[i]))
                    {
                        forwardGearRatios[i] = 0.1f;
                    }

                    forwardGearRatios[i] = Mathf.Max(0.1f, forwardGearRatios[i]);
                }
            }
        }
    }
}
