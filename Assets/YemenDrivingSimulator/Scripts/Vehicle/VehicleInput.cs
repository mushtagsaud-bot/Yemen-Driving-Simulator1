namespace YemenDrivingSimulator.Vehicle
{
    public readonly struct VehicleInput
    {
        public readonly float Steering;
        public readonly float Throttle;
        public readonly float Brake;
        public readonly float Handbrake;

        public VehicleInput(float steering, float throttle, float brake, float handbrake)
        {
            Steering = ClampSigned(steering);
            Throttle = ClampUnit(throttle);
            Brake = ClampUnit(brake);
            Handbrake = ClampUnit(handbrake);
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
