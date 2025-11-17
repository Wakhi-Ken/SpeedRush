using CSharpSpeedRush.Objects; 

namespace CSharpSpeedRush.Objects
{
    /// <summary>
    /// Represents the race track with laps and distance.
    /// </summary>
    public class Track
    {
        /// <summary>
        /// Total number of laps in the track.
        /// </summary>
        public int TotalLaps { get; }
        /// <summary>
        /// Distance of one lap in meters.
        /// </summary>
        public int LapDistance { get; }
        public int TotalDistance => TotalLaps * LapDistance;

        /// <summary>
        /// Initializes a new instance of the Track class.
        /// </summary>
        public Track(int totalLaps = 5, int lapDistance = 120)
        {
            /// <summary>
            /// Constructor for Track class.
            /// </summary>
            TotalLaps = totalLaps;
            LapDistance = lapDistance;
        }
    }
}
