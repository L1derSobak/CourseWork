using CourseWork.Helpers;
using CourseWork.Users;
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
	public partial class TheoryPicker : Form
	{
		public TheoryPicker()
		{
			InitializeComponent();
		}

		private void TheoryPicker_Load(object sender, EventArgs e)
		{
			var langs = Program.GetUser().LangTokens;
			m_langs = new RadioButton[langs.Length];

			TableLayoutPanel tlp = new TableLayoutPanel();

			tlp.ColumnCount = 1;
			tlp.RowCount = langs.Length;
			tlp.Dock = DockStyle.Fill;

			//calc size of the rows and columns
			int width = 100 / tlp.ColumnCount;
			int height = 100 / tlp.RowCount;

			//Apply it
			for (int i = 0; i < tlp.ColumnCount; ++i)
			{
				tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
				for (int j = 0; j < tlp.RowCount; ++j)
					tlp.RowStyles.Add(new RowStyle(SizeType.Percent, height));
			}

			for (int i = 0; i < langs.Length; ++i)
			{
				m_langs[i] = new RadioButton();
				m_langs[i].Text = langs[i].ToString();
				m_langs[i].TextAlign = ContentAlignment.MiddleCenter;
				m_langs[i].Dock = DockStyle.Fill;
				tlp.Controls.Add(m_langs[i], 0, i);
			}

			Panel.Controls.Add(tlp, 0, 1);
		}

		private RadioButton[] m_langs;

		private void Agree_Click(object sender, EventArgs e)
		{
			foreach (var rb in m_langs)
			{
				if (rb.Checked)
				{
					Program.SetLang(Converter.StoLT(rb.Text));
					break;
				}
			}
			this.Close();
		}

		private void Cancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
