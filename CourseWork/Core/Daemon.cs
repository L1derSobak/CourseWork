using CourseWork.Core;
using CourseWork.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseWork.GUI
{
	public partial class Daemon : Form
	{
		public Daemon()
		{
			InitializeComponent();
		}

		private void Daemon_Load(object sender, EventArgs e)
		{
			FormHandler.GetInstance().CallForm(Structures.CallForm.Daemon, Structures.CallForm.Login);
		}

		
	}
}
