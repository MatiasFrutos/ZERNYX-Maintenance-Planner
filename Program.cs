/*
  ============================================================
  ZERNYX MAINTENANCE PLANNER
  Archivo: Program.cs

  Desarrollo realizado por Matías Isaac Frutos Gonzales
  a través de ZERNYX.

  Punto de entrada principal de la aplicación.
  ============================================================
*/

using System;
using System.Windows.Forms;

namespace ZERNYX_Maintenance_Planner
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}