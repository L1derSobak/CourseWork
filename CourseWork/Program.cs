using CourseWork.Core;
using CourseWork.GUI;
using CourseWork.Helpers;
using CourseWork.Users;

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
		public static void SetUser(ProgramUser pu)
		{
			m_currentUser = pu;
		}
		public static ProgramUser GetUser()
		{
			return m_currentUser;
		}

        public static void SetLang(Structures.Langs langs)
        {
            m_currLang = langs;
        }

        public static Structures.Langs GetLang()
        {
            return m_currLang;
        }

		static ProgramUser m_currentUser = null;
        static Structures.Langs m_currLang;
	}
}