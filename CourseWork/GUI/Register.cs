using CourseWork.Core;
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

namespace CourseWork
{
	public partial class Register : Form
	{
		public Register()
		{
			InitializeComponent();
		}

		private void Register_Load(object sender, EventArgs e)
		{
			StreamReader langs = null;
			try
			{
				langs = new StreamReader(m_dataFile);
				List<string> langArr = new List<string>();
				while (!langs.EndOfStream)
				{
					string tmp = langs.ReadLine();
					if (tmp != null)
						langArr.Add(tmp);
				}

				//There are no languages
				if (langArr.Count == 0)
				{
					Label error = new Label();
					error.AutoSize = true;
					error.Text = "There are no avaliable languages.";

					MainMenu.Controls.Add(error, 0, 3);
					langs.Close();
					return;
				}

				//Create grid for checkboxes
				var checkPlace = new TableLayoutPanel();
				checkPlace.RowCount = 2;
				if (langArr.Count % 2 == 0)
				{
					checkPlace.ColumnCount = langArr.Count / 2;
				}
				else
				{
					checkPlace.ColumnCount = (langArr.Count + 1) / 2;
				}
				checkPlace.Dock = DockStyle.Fill;

				//calc size of the rows and columns
				int width = 100 / checkPlace.ColumnCount;
				int height = 100 / checkPlace.RowCount;

				//Apply it
				for (int i = 0; i < checkPlace.ColumnCount; ++i)
				{
					checkPlace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
					for (int j = 0; j < checkPlace.RowCount; ++j)
						checkPlace.RowStyles.Add(new RowStyle(SizeType.Percent, height));
				}

				//Adding checkboxes
				checkBoxes = new CheckBox[langArr.Count];
				for (int i = 0; i < langArr.Count; i++)
				{
					checkBoxes[i] = new CheckBox();
					//checkBoxes[i].AutoSize = true;
					checkBoxes[i].Name = langArr[i] == "C++" ? "Cpp" : langArr[i] == "C#" ? "Csharp" : langArr[i];
					checkBoxes[i].Text = langArr[i];
					checkBoxes[i].TextAlign = ContentAlignment.MiddleCenter;
					checkBoxes[i].Name = langArr[i] + "CheckBox";
					checkBoxes[i].Dock = DockStyle.Fill;
					checkBoxes[i].BackColor = Color.AliceBlue;
					checkBoxes[i].CheckedChanged += Checked;
					checkBoxes[i].Padding = new Padding(15);
					checkPlace.Controls.Add(checkBoxes[i], i % (checkPlace.ColumnCount), i / checkPlace.ColumnCount);
				}
				//checkPlace.ColumnStyles[0].SizeType = SizeType.Percent;
				//checkPlace.ColumnStyles[0].Width = 50;
				//checkPlace.ColumnStyles[1].SizeType = SizeType.Percent;
				//checkPlace.ColumnStyles[1].Width = 50;
				MainMenu.Controls.Add(checkPlace, 0, 3);
			}
			catch (Exception ex)
			{
				Label error = new Label();
				error.AutoSize = true;
				error.Text = ex.Message;

				MainMenu.Controls.Add(error, 0, 3);
			}
			finally
			{
				if (langs != null)
					langs.Close();
			}
		}

		private string m_dataFile = "resources\\langs.txt";
		private CheckBox[] checkBoxes;
		private int m_checked = 0;
		private void Checked(object sender, EventArgs e)
		{
			var chk = (CheckBox)sender;
			if (chk.Checked)
			{
				chk.BackColor = Color.Coral;
				m_checked++;
			}
			else
			{
				chk.BackColor = Color.AliceBlue;
				m_checked--;
			}
		}


		private void RegButt_Click(object sender, EventArgs e)
		{
			bool isFieldEmpty = false;
			bool isLangNotChosen = true;

			if (UserNameInput.Text.Length == 0 || LoginInput.Text.Length == 0 || PasswordInput.Text.Length == 0)
				isFieldEmpty = true;

			foreach (var chk in checkBoxes)
				if (chk.Checked == true)
					isLangNotChosen = false;

			if (isFieldEmpty || isLangNotChosen)
				MessageBox.Show((isFieldEmpty ? "Все поля должны быть заполнены!\n" : "") + (isLangNotChosen ? "Вы должны выбрать хотя бы один язык!\n" : ""), "Ошибка заполнения формы", MessageBoxButtons.OK);
			else
			{
				Structures.Langs[] langs = new Structures.Langs[m_checked];
				int i = 0;
				foreach (var chk in checkBoxes)
				{
					if (chk.Checked)
					{
						//<Name>CheckBox, исправляем имя
						string corrName = chk.Name.Remove(chk.Name.Length - 8, 8);
						corrName = corrName == "C++" ? "Cpp" : corrName == "C#" ? "Csharp" : corrName;
						langs[i++] = Converter.StoLT(corrName);
					}
				}
				ProgramUser newUser = new ProgramUser(UserNameInput.Text, LoginInput.Text, Security.GetSha256Hash(PasswordInput.Text), langs);
				bool isValid = Security.isValid(newUser);
				if (!isValid)
				{
					MessageBox.Show("Пользователь с логином " + LoginInput.Text + " уже зарегестрирован в системе. Пожалуйста, придумайте другой логин.", "Пользователь уже существует", MessageBoxButtons.OK);
					return;
				}
				DataTraveler.AddElement<JSONUser>("Users.json", Converter.PUtoJU(newUser));
				MessageBox.Show("Пользователь был успешно добавлен!", "Добро пожаловать!", MessageBoxButtons.OK);
			}
		}

		private void LoginLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			FormHandler.GetInstance().CallForm(Structures.CallForm.Register, Structures.CallForm.Login);
			//Login log = new Login();
			//log.Show();
			//this.Hide();
		}

		private void Register_FormClosed(object sender, FormClosedEventArgs e)
		{
			FormHandler.GetInstance().ClosingAll(Structures.CallForm.Register);
		}
	}
}
