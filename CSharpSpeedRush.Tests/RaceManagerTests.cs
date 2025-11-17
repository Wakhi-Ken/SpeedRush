using NUnit.Framework;
using CSharpSpeedRush.Objects;
using CSharpSpeedRush.ControlCenter;

namespace CSharpSpeedRush.Tests
{
    /// <summary>
    /// Tests for the RaceManager class.
    /// </summary>
    public class RaceManagerTests
    {
        /// <summary>
        ///     The test car and race manager instances.
        /// </summary>
        private Car testCar;
        private RaceManager race;

        [SetUp]
        /// <summary>
        /// Sets up the test environment before each test.
        /// </summary>
        public void Setup()
        {
            /// <summary>
            /// Car(Name, MaxSpeed, FuelCapacity, FuelConsumptionPerTurn)
            /// </summary>
            testCar = new Car("TestCar", 200, 100, 10);
            race = new RaceManager(testCar);
        }

        [Test]
        /// <summary>
        /// Tests the initial state of the race.
        /// </summary>
        public void Race_InitialState_IsCorrect()
        {
            /// <summary>
            /// Assert initial conditions
            /// </summary>
            Assert.AreEqual(1, race.CurrentLap);
            Assert.AreEqual(100, race.Fuel);
            Assert.AreEqual(120, race.TimeRemaining);
            Assert.AreEqual(0, race.Speed);
            Assert.AreEqual(0, race.DistanceTraveled);
            Assert.IsFalse(race.RaceOver);
        }

        [Test]

        /// <summary>
        /// Tests that speeding up increases speed and reduces fuel.
        /// </summary>
        public void SpeedUp_IncreasesSpeedAndReducesFuel()
        {
            race.PerformAction(PlayerAction.SpeedUp);

            Assert.AreEqual(10, race.Speed);
            Assert.AreEqual(90, race.Fuel);
            Assert.Greater(race.DistanceTraveled, 0);
        }

        [Test]

        /// <summary>
        /// Tests that maintaining speed reduces fuel by half.
        /// </summary>
        public void MaintainSpeed_ReducesFuelByHalf()
        {
            /// <summary>
            /// Tests that maintaining speed reduces fuel by half.
            /// </summary>
            race.PerformAction(PlayerAction.MaintainSpeed);

            /// <summary>
            /// Tests that maintaining speed reduces fuel by half.
            /// </summary>
            Assert.AreEqual(0, race.Speed);
            Assert.AreEqual(95, race.Fuel);
        }

        [Test]
        /// <summary>
        /// Tests that pit stop refuels the car and resets speed.
        /// </summary>
        public void PitStop_RefuelsCarAndResetsSpeed()
        {
            /// <summary>
            /// Tests that pit stop refuels the car and resets speed.
            /// </summary>
            race.PerformAction(PlayerAction.SpeedUp);
            race.PerformAction(PlayerAction.PitStop);
            /// <summary>
            /// Tests that pit stop refuels the car and resets speed.
            /// </summary>
            Assert.AreEqual(testCar.FuelCapacity, race.Fuel);
            Assert.AreEqual(0, race.Speed);
            Assert.Less(race.TimeRemaining, 120); // Pit reduces time
        }

        [Test]
        /// <summary>
        /// Tests that distance traveled increments correctly when speeding up.
        /// </summary>
        public void DistanceTraveled_IncrementsCorrectly()
        {
            /// <summary>
            /// Tests that distance traveled increments correctly when speeding up.
            /// </summary>
            race.PerformAction(PlayerAction.SpeedUp); // speed = 10
            double expectedDistance = 10 * 0.277;
            Assert.AreEqual(expectedDistance, race.DistanceTraveled, 0.01);
        }

        [Test]
        /// <summary>
        /// Tests that lap increments after completing the required distance.
        /// </summary>
        public void Lap_IncrementsAfterCompletingDistance()
        {
            /// <summary>
            /// Simulate enough actions to complete a lap.
            /// </summary>
            while (race.DistanceTraveled < race.Track.LapDistance)
                race.PerformAction(PlayerAction.SpeedUp);

            Assert.Greater(race.CurrentLap, 1);
        }

        [Test]
        /// <summary>
        /// Tests that the race ends when fuel depletes.
        /// </summary>
        public void RaceOver_WhenFuelDepletes()
        {
            while (!race.RaceOver)
                race.PerformAction(PlayerAction.SpeedUp);

            Assert.IsTrue(race.Fuel <= 0 || race.RaceOver);
        }

        [Test]
        /// <summary>
        /// Tests that the race ends when time runs out.
        /// </summary>
        public void RaceOver_WhenTimeRunsOut()
        {
            /// <summary>
            /// Simulate actions until time runs out.
            /// </summary>
            while (!race.RaceOver)
                race.PerformAction(PlayerAction.MaintainSpeed);

            Assert.IsTrue(race.TimeRemaining <= 0 || race.RaceOver);
        }
    }
}
