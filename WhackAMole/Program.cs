/*
 * Christopher Zion
 * CST - 250
 * 03/2/26
 * Activity 5
 */
namespace WhackAMole;

using WhackAMole.PresentationLayer;
using System.Configuration;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new FrmStopwatch());
    }
}