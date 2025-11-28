using CourseWork.GUI;
using CourseWork.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.Core
{
	internal class FormHandler
	{
		private static FormHandler m_instance;
		private FormHandler()
		{
			m_main = null;
			m_forms = new Dictionary<Structures.CallForm, Form>() {
				{ Structures.CallForm.Daemon,new Daemon()},
				{Structures.CallForm.Login, new Login() },
				{Structures.CallForm.Register, new Register() }
			};
			m_isClosing = false;
			foreach (var form in m_forms.Values)
			{
				if (form != null)
					form.Hide();
			}
		}

		public static FormHandler GetInstance()
		{
			if(m_instance == null)
				m_instance = new FormHandler();
			return m_instance;
		}

		public void SetMain(Structures.CallForm form)
		{
			m_main = m_forms[form];
		}

		public void CallForm(Structures.CallForm sender, Structures.CallForm open)
		{
			m_forms[sender].Hide();
			m_forms[open].Show();
		}

		public void ClosingAll(Structures.CallForm sender)
		{
			if (m_isClosing)
				return;
			m_isClosing = true;
			foreach(var form in m_forms.Values) 
			{ 
				if(form!=m_main && form!=m_forms[sender])
					form.Close(); 
			}
			m_main.Close();
		}

		public Form GetForm(Structures.CallForm form)
		{
			return m_forms[form];
		}

		private Dictionary<Structures.CallForm, Form> m_forms;
		private bool m_isClosing;
		private Form m_main;
	}
}
