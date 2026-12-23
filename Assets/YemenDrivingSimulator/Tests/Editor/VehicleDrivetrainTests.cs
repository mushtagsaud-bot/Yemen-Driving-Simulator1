using NUnit.Framework;
using UnityEngine;
using YemenDrivingSimulator.Vehicle;

namespace YemenDrivingSimulator.Tests
{
    public sealed class VehicleDrivetrainTests
    {
        private GameObject drivetrainObject;
        private VehicleDrivetrain drivetrain;

        [SetUp]
        public void SetUp()
        {
            drivetrainObject = new GameObject("VehicleDrivetrainTests");
            drivetrain = drivetrainObject.AddComponent<VehicleDrivetrain>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(drivetrainObject);
        }

        [Test]
        public void ManualGearChangesRequireTheClutchPedal()
        {
            drivetrain.Simulate(
                new VehicleInput(0f, 0f, 0f, 0f, 0f, TransmissionCommand.ToggleMode),
                0f,
                0.02f);
            drivetrain.Simulate(
                new VehicleInput(0f, 0f, 0f, 0f, 0f, TransmissionCommand.ShiftUp),
                0f,
                0.02f);

            Assert.That(drivetrain.Mode, Is.EqualTo(TransmissionMode.Manual));
            Assert.That(drivetrain.CurrentGear, Is.EqualTo(1));

            drivetrain.Simulate(
                new VehicleInput(0f, 0f, 0f, 0f, 1f, TransmissionCommand.ShiftUp),
                0f,
                0.02f);

            Assert.That(drivetrain.CurrentGear, Is.EqualTo(2));
            Assert.That(
                drivetrain.Simulate(new VehicleInput(0f, 1f, 0f, 0f, 1f), 0f, 0.02f),
                Is.EqualTo(0f));
            Assert.That(
                drivetrain.Simulate(new VehicleInput(0f, 1f, 0f, 0f), 0f, 0.02f),
                Is.GreaterThan(0f));
        }

        [Test]
        public void NeutralDisengagesTheDrivetrain()
        {
            float wheelTorque = drivetrain.Simulate(
                new VehicleInput(0f, 1f, 0f, 0f, 0f, TransmissionCommand.Neutral),
                0f,
                0.02f);

            Assert.That(drivetrain.GearLabel, Is.EqualTo("N"));
            Assert.That(wheelTorque, Is.EqualTo(0f));
        }

        [Test]
        public void ReverseSelectionIsBlockedAboveCrawlSpeedAndDrivesBackwardsAtRest()
        {
            float blockedTorque = drivetrain.Simulate(
                new VehicleInput(0f, 1f, 0f, 0f, 0f, TransmissionCommand.Reverse),
                4f,
                0.02f);

            Assert.That(drivetrain.CurrentGear, Is.EqualTo(1));
            Assert.That(blockedTorque, Is.GreaterThan(0f));

            float reverseTorque = drivetrain.Simulate(
                new VehicleInput(0f, 1f, 0f, 0f, 0f, TransmissionCommand.Reverse),
                0f,
                0.02f);

            Assert.That(drivetrain.CurrentGear, Is.EqualTo(-1));
            Assert.That(reverseTorque, Is.LessThan(0f));
        }

        [Test]
        public void AutomaticTransmissionUpshiftsAsEngineReachesShiftPoint()
        {
            for (int i = 0; i < 80; i++)
            {
                drivetrain.Simulate(new VehicleInput(0f, 1f, 0f, 0f), 100f, 0.02f);
            }

            Assert.That(drivetrain.Mode, Is.EqualTo(TransmissionMode.Automatic));
            Assert.That(drivetrain.CurrentGear, Is.GreaterThan(1));
            Assert.That(drivetrain.CurrentGear, Is.LessThanOrEqualTo(drivetrain.ForwardGearCount));

            int currentGear = drivetrain.CurrentGear;
            drivetrain.Simulate(
                new VehicleInput(0f, 0f, 0f, 0f, 0f, TransmissionCommand.Drive),
                100f,
                0.02f);

            Assert.That(drivetrain.CurrentGear, Is.EqualTo(currentGear));
        }
    }
}
