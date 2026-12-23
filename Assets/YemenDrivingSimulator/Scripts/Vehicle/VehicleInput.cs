namespace YemenDrivingSimulator.Vehicle
{
    [System.Flags]
    public enum TransmissionCommand
    {
        None = 0,
        ToggleMode = 1 << 0,
        ShiftUp = 1 << 1,
        ShiftDown = 1 << 2,
        Neutral = 1 << 3,
        Reverse = 1 << 4,
        Drive = 1 << 5
    }

    public readonly struct VehicleInput
    {
        public readonly float Steering;
        public readonly float Throttle;
        public readonly float Brake;
        public readonly float Handbrake;
        public readonly float Clutch;
        public readonly TransmissionCommand TransmissionCommands;

        public VehicleInput(
            float steering,
            float throttle,
            float brake,
            float handbrake,
            float clutch = 0f,
            TransmissionCommand transmissionCommands = TransmissionCommand.None)
        {
            Steering = ClampSigned(steering);
            Throttle = ClampUnit(throttle);
            Brake = ClampUnit(brake);
            Handbrake = ClampUnit(handbrake);
            Clutch = ClampUnit(clutch);
            TransmissionCommands = transmissionCommands;
        }

        public VehicleInput WithTransmissionCommands(TransmissionCommand commands)
        {
            return new VehicleInput(Steering, Throttle, Brake, Handbrake, Clutch, commands);
        }

        private static float ClampSigned(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 0f;
            }

            return UnityEngine.Mathf.Clamp(value, -1f, 1f);
        }

        private static float ClampUnit(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 0f;
            }

            return UnityEngine.Mathf.Clamp01(value);
        }
    }
}
