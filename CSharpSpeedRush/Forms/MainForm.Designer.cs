using System.Drawing;
using System.Windows.Forms;

namespace CSharpSpeedRush.Forms
{
    /// <summary>
    /// Designer code for MainForm.
    /// </summary>
    partial class MainForm
    {
        /// <summary>
        /// UI components for the MainForm.
        /// </summary>
        private Label lblLap;
        private Label lblFuel;
        private Label lblTime;
        private Label lblSpeed;
        private Label lblLapProgress;

        private ProgressBar pbFuel;
        private ProgressBar pbTime;

        private Button btnSpeedUp;
        private Button btnMaintain;
        private Button btnPitStop;
        private Button btnRaceAgain;

        /// <summary>
        /// Initializes the components of the MainForm.
        /// </summary>
        private void InitializeComponent()
        {
            /// <summary>
            /// Form settings
            /// </summary>
            this.Text = "Speed Rush - Race - The 2025 Grand Prinx";
            this.ClientSize = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 30); // dark background

            /// <summary>
            /// Labels and Progress Bars
            /// </summary>
            lblLap = new Label { Location = new Point(20, 20), Width = 200, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            lblLapProgress = new Label { Location = new Point(20, 45), Width = 200, ForeColor = Color.White, Font = new Font("Segoe UI", 9) };

            /// <summary>
            /// Fuel
            /// </summary>
            lblFuel = new Label { Location = new Point(250, 20), Width = 200, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            pbFuel = new ProgressBar { Location = new Point(250, 45), Width = 200, Maximum = 100 };

            /// <summary>
            /// Time
            /// </summary>
            lblTime = new Label { Location = new Point(20, 80), Width = 200, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            pbTime = new ProgressBar { Location = new Point(20, 105), Width = 430, Maximum = 120 };

            /// <summary>
            /// Speed
            /// </summary>
            lblSpeed = new Label { Location = new Point(20, 140), Width = 200, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            /// <summary>
            /// Action Buttons
            /// </summary>
            btnSpeedUp = new Button
            {
                /// <summary>
                /// Speed Up Button
                /// </summary>
                Text = "Speed Up",
                Location = new Point(20, 180),
                Width = 100,
                BackColor = Color.FromArgb(0, 100, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnSpeedUp.Click += BtnSpeedUp_Click;

            btnMaintain = new Button
            {
                /// <summary>
                /// Maintain Speed Button
                /// </summary>
                Text = "Maintain Speed",
                Location = new Point(140, 180),
                Width = 120,
                BackColor = Color.FromArgb(0, 150, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnMaintain.Click += BtnMaintain_Click;

            btnPitStop = new Button
            {
                /// <summary>
                /// Pit Stop Button
                /// </summary>
                Text = "Pit Stop",
                Location = new Point(280, 180),
                Width = 100,
                BackColor = Color.FromArgb(255, 100, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnPitStop.Click += BtnPitStop_Click;

            
            btnRaceAgain = new Button
            {   
                /// <summary>
                /// Race Again Button
                /// </summary>
                Text = "Race Again",
                Location = new Point(400, 180),
                Width = 100,
                BackColor = Color.FromArgb(100, 0, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                /// <summary>
                /// Initially hidden
                /// </summary>
                Visible = false
            };
            btnRaceAgain.Click += BtnRaceAgain_Click;

            /// <summary>
            /// Add controls to the form
            /// </summary>
            this.Controls.Add(lblLap);
            this.Controls.Add(lblLapProgress);
            this.Controls.Add(lblFuel);
            this.Controls.Add(pbFuel);
            this.Controls.Add(lblTime);
            this.Controls.Add(pbTime);
            this.Controls.Add(lblSpeed);
            this.Controls.Add(btnSpeedUp);
            this.Controls.Add(btnMaintain);
            this.Controls.Add(btnPitStop);
            this.Controls.Add(btnRaceAgain);
        }
    }
}
