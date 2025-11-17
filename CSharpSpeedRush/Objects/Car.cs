using System;

namespace CSharpSpeedRush.Objects
{
    /// <summary>
    /// Represents a car with speed, fuel capacity, and fuel usage.
    /// </summary>
    public class Car
    {
        /// <summary>
        /// Car's name.
        /// </summary>
        public string Name { get; }
        /// <summary>
        /// Maximum speed of the car.
        /// </summary>
        public int MaxSpeed { get; }
        /// <summary>
        /// Fuel capacity of the car.
        /// </summary>
        public int FuelCapacity { get; }
        /// <summary>
        /// Fuel consumption per turn.
        /// </summary>
        public int FuelConsumptionPerTurn { get; }

        /// <summary>
        /// Initializes a new instance of the Car class.
        /// </summary>
        public Car(string name, int maxSpeed, int fuelCapacity, int fuelConsumption)
        {
            /// <summary>
            /// Constructor for Car class.
            /// </summary>
            Name = name;
            MaxSpeed = maxSpeed;
            FuelCapacity = fuelCapacity;
            FuelConsumptionPerTurn = fuelConsumption;
        }

        // Add this override so the ComboBox shows the car's name
        public override string ToString()
        {
            /// <summary>
            /// Returns the car's name.
            /// </summary>
            return Name;
        }
    }
}
