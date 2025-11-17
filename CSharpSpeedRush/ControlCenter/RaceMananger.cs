using System;
using CSharpSpeedRush.Objects;

///<summary>
/// NEW FILE
///</summary>

namespace CSharpSpeedRush.ControlCenter
{
    /// <summary>
    /// Manages the race state and player actions.
    /// </summary>
    public class RaceManager
    {
        public Car SelectedCar { get; private set; }
        public Track Track { get; private set; }

        public int CurrentLap { get; private set; }
        public int Fuel { get; private set; }
        public int TimeRemaining { get; private set; }
        public int Speed { get; private set; }

        public double DistanceTraveled { get; private set; } // NEW

/// <summary>
/// Indicates if the race is over.
/// </summary>
        public bool RaceOver => 
            CurrentLap > Track.TotalLaps || 
            Fuel <= 0 || 
            TimeRemaining <= 0;

            /// <summary>
            /// Initializes a new instance of the RaceManager class.
            /// </summary>
            /// <param name="car">The car to be used in the race.</param>
        public RaceManager(Car car)
        {
            SelectedCar = car;

            // Track: 5 laps, 120m per lap
            Track = new Track(5, 120);

            Fuel = car.FuelCapacity;
            TimeRemaining = 120;
            Speed = 0;
            CurrentLap = 1;
            DistanceTraveled = 0;
        }

/// <summary>
/// Performs the specified player action.
/// </summary>
/// <param name="action"></param>
        public void PerformAction(PlayerAction action)
        {
            if (RaceOver)
                return;

            TimeRemaining--;
            

            switch (action)
            {
                /// <summary>
                /// Increases speed and reduces fuel.
                /// </summary>
                case PlayerAction.SpeedUp:
                    Speed = Math.Min(Speed + 10, SelectedCar.MaxSpeed);
                    Fuel -= SelectedCar.FuelConsumptionPerTurn;
                    break;
                /// <summary>
                /// Maintains speed and reduces fuel by half.   
                /// </summary>
                case PlayerAction.MaintainSpeed:
                    Fuel -= SelectedCar.FuelConsumptionPerTurn / 2;
                    break;

                /// <summary>
                /// Refuels the car and stops it temporarily.
                /// </summary>
                case PlayerAction.PitStop:
                    Fuel = SelectedCar.FuelCapacity;
                    Speed = 0;
                    TimeRemaining -= 2;
                    break;
            }

            if (Fuel < 0) Fuel = 0;

            //NEW DISTANCE CALCULATION
            double metersPerTurn = Speed * 0.277; // convert km/h → m/s
            DistanceTraveled += metersPerTurn;

            // Check for lap completion
            if (DistanceTraveled >= CurrentLap * Track.LapDistance)
            {
                CurrentLap++;
            }
        }
    }
}
