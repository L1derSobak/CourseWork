using CourseWork.Core;
using CourseWork.GUI;
using CourseWork.Helpers;

namespace CourseWork
{
    internal static class Program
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
            FormHandler.GetInstance().SetMain(Structures.CallForm.Daemon);
            Application.Run(FormHandler.GetInstance().GetForm(Structures.CallForm.Daemon));
        }
    }
}