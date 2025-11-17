using System;
using System.Windows.Forms;
using CSharpSpeedRush.Forms; // <- your forms namespace

namespace CSharpSpeedRush // match the rest of your project
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Application configuration (high DPI, default font, etc.)
            ApplicationConfiguration.Initialize();

            // Launch CarSelectForm as the first form
            Application.Run(new CarSelectForm());
        }
    }
}
