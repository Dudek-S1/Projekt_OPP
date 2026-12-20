using System;
using System.Windows.Forms;
using Projekt_OPP.Data;

namespace Projekt_OPP
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            /*// To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());*/

            ApplicationConfiguration.Initialize();
            try
            {
                var db = new DatabaseContext("magazyn.db");
                DatabaseInitializer.Inicjalizuj(db);
                Application.Run(new Form1(db));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd uruchamiania aplikacji:\n{ex.Message}",
                    "Błąd krytyczny", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}