using System;
using System.Drawing;
using System.Windows.Forms;
using CSharpSpeedRush.Objects;

namespace CSharpSpeedRush.Forms
{
    /// <summary>
    /// Designer code for CarSelectForm.
    /// </summary>
    partial class CarSelectForm
    {
        private ComboBox comboCars;
        private Button btnStart;
        private Label lblTitle;

        private void InitializeComponent()
        {
            /// <summary>
            /// Initializes the components of the CarSelectForm.
            /// </summary>
            // Form settings
            this.Text = "Welcome to The 2025 Grand Prinx Please Select Your F1 Car";
            this.ClientSize = new Size(650, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 30); // Dark background

            /// <summary>
            /// Title label for the form.
            /// </summary>
            lblTitle = new Label
            {
                Text = "Choose Your Racing F1 Car:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(225, 40)
            };

            /// <summary>
            /// ComboBox for car selection
            /// </summary>
            comboCars = new ComboBox
            {
                Location = new Point(75, 100),
                Width = 500,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            /// <summary>
            /// Populate ComboBox with car options.
            /// </summary> 
            comboCars.Items.Add(new Car("Ferrari F1, Speed: 80km/h, Fuel: 120L, FuelConsumptionPerTurn: 1", 80, 120, 1));
            comboCars.Items.Add(new Car("Mercedes F1, Speed: 150km/h, Fuel: 80L, FuelConsumptionPerTurn: 3", 150, 80, 3));
            comboCars.Items.Add(new Car("McLaren F1, Speed: 100km/h, Fuel: 200L, FuelConsumptionPerTurn: 4", 100, 200, 4));
            comboCars.Items.Add(new Car("Red Bull Racing F1, Speed: 160km/h, Fuel: 100L, FuelConsumptionPerTurn: 2", 160, 100, 2));
            comboCars.Items.Add(new Car("AlphaTauri F1, Speed: 140km/h, Fuel: 90L, FuelConsumptionPerTurn: 3", 140, 90, 3));
            comboCars.Items.Add(new Car("Alfa Romeo F1, Speed: 130km/h, Fuel: 85L, FuelConsumptionPerTurn: 3", 130, 85, 3));
            comboCars.Items.Add(new Car("Aston Martin F1, Speed: 135km/h, Fuel: 95L, FuelConsumptionPerTurn: 2", 135, 95, 2));
            comboCars.Items.Add(new Car("Williams F1, Speed: 125km/h, Fuel: 80L, FuelConsumptionPerTurn: 4", 125, 80, 4));
            comboCars.SelectedIndex = 0;

            /// <summary>
            /// Start button to begin the race
            /// </summary>
            btnStart = new Button
            {
                Text = "Start The GrandPrinx Race",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 100, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 40),
                Location = new Point(225, 150)
            };
            btnStart.Click += BtnStart_Click;

            /// <summary>
            /// Add controls to the form.
            /// </summary>
            this.Controls.Add(lblTitle);
            this.Controls.Add(comboCars);
            this.Controls.Add(btnStart);

            /// <summary>
            /// ToolTip for car selection.
            /// </summary>
            ToolTip tt = new ToolTip();
            tt.SetToolTip(comboCars, "Select the F1 car you want to race with");
        }
    }
}
