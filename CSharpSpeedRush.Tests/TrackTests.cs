using NUnit.Framework;
using CSharpSpeedRush.Objects;

namespace CSharpSpeedRush.Tests
{
    /// <summary>
    /// Tests for the Track class.
    /// </summary>
    public class TrackTests
    {
        /// <summary>
        /// Tests that the Track initializes and stores laps and distance correctly.
        /// </summary>
        [Test]
        public void Track_ShouldStoreLapsAndDistance()
        {
            /// <summary>
            /// Arrange and Act
            /// </summary>
            var track = new Track(5, 120); // 5 laps, 120m each

            Assert.AreEqual(5, track.TotalLaps);
            Assert.AreEqual(120, track.LapDistance);
            Assert.AreEqual(600, track.TotalDistance);
        }
    }
}
