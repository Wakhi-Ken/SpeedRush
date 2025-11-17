using System;
using System.Windows.Forms;
using CSharpSpeedRush.Objects;

namespace CSharpSpeedRush.Forms
{
    /// <summary>
    /// Form for selecting a car before starting the race.
    /// </summary>
    public partial class CarSelectForm : Form
    {
        /// <summary>
        /// The car selected by the player.
        /// </summary>
        public Car? SelectedCar { get; private set; }
        /// <summary>
        /// Initializes a new instance of the CarSelectForm class.
        /// </summary>
        public CarSelectForm()
        {
            InitializeComponent();
        }
        /// <summary>
        ///     Handles the Start button click event.  
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnStart_Click(object sender, EventArgs e)
        {
            /// <summary>
            /// Retrieves the selected car from the combo box.
            /// </summary>
            SelectedCar = comboCars.SelectedItem as Car;
            if (SelectedCar == null)
            {
                MessageBox.Show("Please select a car.");
                return;
            }
            /// <summary>
            /// Launches the main form with the selected car.
            /// </summary>
            MainForm mainForm = new MainForm(SelectedCar);
            mainForm.Show();
            this.Hide();
        }
    }
}
