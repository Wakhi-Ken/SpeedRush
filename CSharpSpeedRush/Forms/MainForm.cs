using System;
using System.Windows.Forms;
using CSharpSpeedRush.Objects;
using CSharpSpeedRush.ControlCenter;

namespace CSharpSpeedRush.Forms
{
    /// <summary>
    /// Main form for the racing game.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// The race manager handling race logic.
        /// </summary>
        private RaceManager race;
        private bool raceFinishedShown = false;
        /// <summary>
        /// Initializes a new instance of the MainForm class with the selected car.
        /// </summary>
        /// <param name="selectedCar">The car selected by the player.</param>   
        public MainForm(Car selectedCar)
        {
            race = new RaceManager(selectedCar);
            InitializeComponent();
            UpdateUI();
        }

        /// <summary>
        ///     Handles the Speed Up button click event.    
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSpeedUp_Click(object sender, EventArgs e)
        {
            race.PerformAction(PlayerAction.SpeedUp);
            UpdateUI();
        }

    
        /// <summary>
        ///     Handles the Maintain Speed button click event.    
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnMaintain_Click(object sender, EventArgs e)
        {
            race.PerformAction(PlayerAction.MaintainSpeed);
            UpdateUI();
        }

        /// <summary>
        ///     Handles the Pit Stop button click event.    
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnPitStop_Click(object sender, EventArgs e)
        {
            race.PerformAction(PlayerAction.PitStop);
            UpdateUI();
        }

        /// <summary>
        ///     Handles the Race Again button click event.    
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnRaceAgain_Click(object sender, EventArgs e)
        {
            /// <summary>
            /// Show the car selection form again.
            /// </summary>
            CarSelectForm cs = new CarSelectForm();
            cs.Show();

            /// <summary>
            /// Close the current main form.
            /// </summary>
            this.Close();
        }

        /// <summary>
        /// Updates the UI elements based on the current race state.
        /// </summary>

        private void UpdateUI()
        {
            lblLap.Text = $"Lap: {race.CurrentLap}/5";

            /// <summary>
            /// Update lap progress bar.
            /// </summary>
            int totalBars = 10;
            int completedBars = Math.Min((race.CurrentLap * totalBars) / 5, totalBars);
            string bar = "[" + new string('=', completedBars) + ">" + new string(' ', totalBars - completedBars) + "]";
            lblLapProgress.Text = $"Progress: {bar}";

            /// <summary>
            /// Update fuel, time, and speed displays.
            /// </summary>

            lblFuel.Text = $"Fuel: {race.Fuel}/{race.SelectedCar.FuelCapacity}";
            pbFuel.Maximum = race.SelectedCar.FuelCapacity;
            pbFuel.Value = race.Fuel;

            /// <summary>
            /// Update time remaining display.
            /// </summary>
            lblTime.Text = $"Time Left: {race.TimeRemaining}";
            pbTime.Maximum = 120;
            pbTime.Value = Math.Max(race.TimeRemaining, 0);

            lblSpeed.Text = $"Speed: {race.Speed} km/h";

            /// <summary>
            /// Check for race completion.
            /// </summary>
            if (race.RaceOver && !raceFinishedShown)
            {
                raceFinishedShown = true;
                /// <summary>
                /// Show race completion message.
                /// </summary>
                int totalTimeTaken = 120 - race.TimeRemaining;
                MessageBox.Show(
                    $"Race Finished!\nTotal Time: {totalTimeTaken} seconds\nWhat a run!",
                    "Race Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                /// <summary>
                /// Disable action buttons.
                /// </summary>
                btnSpeedUp.Enabled = false;
                btnMaintain.Enabled = false;
                btnPitStop.Enabled = false;

                /// <summary>
                /// Show Race Again button.
                /// </summary>
                btnRaceAgain.Visible = true;
            }
        }
    }
}
