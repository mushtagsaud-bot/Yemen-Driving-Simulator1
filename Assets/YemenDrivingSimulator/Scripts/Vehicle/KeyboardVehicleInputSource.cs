using UnityEngine;

namespace YemenDrivingSimulator.Vehicle
{
    public sealed class KeyboardVehicleInputSource : VehicleInputSource
    {
        private VehicleInput current;

        public override VehicleInput Current => current;

        private void Update()
        {
            float longitudinal = Input.GetAxisRaw("Vertical");
            current = new VehicleInput(
                Input.GetAxisRaw("Horizontal"),
                Mathf.Max(0f, longitudinal),
                Mathf.Max(0f, -longitudinal),
                Input.GetKey(KeyCode.Space) ? 1f : 0f);
        }
    }
}
