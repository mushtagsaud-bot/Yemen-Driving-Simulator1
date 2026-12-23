using NUnit.Framework;
using YemenDrivingSimulator.Vehicle;

namespace YemenDrivingSimulator.Tests
{
    public sealed class VehicleInputTests
    {
        [Test]
        public void ConstructorClampsSteeringAndPedalInputs()
        {
            VehicleInput input = new VehicleInput(2f, -0.5f, 1.5f, 0.25f);

            Assert.That(input.Steering, Is.EqualTo(1f));
            Assert.That(input.Throttle, Is.EqualTo(0f));
            Assert.That(input.Brake, Is.EqualTo(1f));
            Assert.That(input.Handbrake, Is.EqualTo(0.25f));
        }

        [Test]
        public void ConstructorPreservesReverseSteeringRange()
        {
            VehicleInput input = new VehicleInput(-0.6f, 0.8f, 0f, 0f);

            Assert.That(input.Steering, Is.EqualTo(-0.6f));
            Assert.That(input.Throttle, Is.EqualTo(0.8f));
        }

        [Test]
        public void ConstructorReplacesNonFiniteInputsWithZero()
        {
            VehicleInput input = new VehicleInput(float.NaN, float.PositiveInfinity, 0f, float.NegativeInfinity);

            Assert.That(input.Steering, Is.EqualTo(0f));
            Assert.That(input.Throttle, Is.EqualTo(0f));
            Assert.That(input.Handbrake, Is.EqualTo(0f));
        }
    }
}
