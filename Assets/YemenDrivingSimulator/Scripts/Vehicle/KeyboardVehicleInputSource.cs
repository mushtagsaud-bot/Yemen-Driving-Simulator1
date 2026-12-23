using UnityEngine;

namespace YemenDrivingSimulator.Vehicle
{
    public sealed class KeyboardVehicleInputSource : VehicleInputSource
    {
        private VehicleInput current;
        private TransmissionCommand pendingCommands;

        public override VehicleInput Current => current.WithTransmissionCommands(pendingCommands);

        private void Update()
        {
            float longitudinal = Input.GetAxisRaw("Vertical");
            current = new VehicleInput(
                Input.GetAxisRaw("Horizontal"),
                Mathf.Max(0f, longitudinal),
                Mathf.Max(0f, -longitudinal),
                Input.GetKey(KeyCode.Space) ? 1f : 0f,
                Input.GetKey(KeyCode.LeftShift) ? 1f : 0f);

            if (Input.GetKeyDown(KeyCode.M))
            {
                pendingCommands |= TransmissionCommand.ToggleMode;
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                pendingCommands |= TransmissionCommand.ShiftUp;
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                pendingCommands |= TransmissionCommand.ShiftDown;
            }

            if (Input.GetKeyDown(KeyCode.N))
            {
                pendingCommands |= TransmissionCommand.Neutral;
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                pendingCommands |= TransmissionCommand.Reverse;
            }

            if (Input.GetKeyDown(KeyCode.F))
            {
                pendingCommands |= TransmissionCommand.Drive;
            }
        }

        public override VehicleInput ConsumeFixedStep()
        {
            VehicleInput result = current.WithTransmissionCommands(pendingCommands);
            pendingCommands = TransmissionCommand.None;
            return result;
        }
    }
}
