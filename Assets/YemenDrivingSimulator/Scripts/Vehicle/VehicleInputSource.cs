using UnityEngine;

namespace YemenDrivingSimulator.Vehicle
{
    public abstract class VehicleInputSource : MonoBehaviour
    {
        public abstract VehicleInput Current { get; }

        public virtual VehicleInput ConsumeFixedStep()
        {
            return Current;
        }
    }
}
