using NUnit.Framework;
using CSharpSpeedRush.Objects;

namespace CSharpSpeedRush.Tests
{
    /// <summary>
    /// Tests for the Car class.
    /// </summary>
    public class CarTests
    {
        [Test]
        /// <summary>
        /// Tests that the Car initializes correctly.
        /// </summary>
        public void Car_ShouldInitialize()
        {
            /// <summary>
            /// Arrange and Act
            /// </summary>
            var car = new Car("TestCar", 200, 100, 10);

            Assert.AreEqual("TestCar", car.Name);
            Assert.AreEqual(200, car.MaxSpeed);
            Assert.AreEqual(100, car.FuelCapacity);
            Assert.AreEqual(10, car.FuelConsumptionPerTurn);
        }
    }
}
