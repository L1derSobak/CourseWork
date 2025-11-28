using CourseWork.Core;
using CourseWork.Users;

namespace CourseWork
{
	public partial class Login : Form
	{
		public Login()
		{
			InitializeComponent();
		}

		private void logn_group_Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void Login_Btn_Click(object sender, EventArgs e)
		{
			if (Login_Input.Text.Length == 0 || Pass_Input.Text.Length == 0)
			{
				Error.Text = "Вы не указали значения некоторых полей!";
				Error.Visible = true;
			}
			else
			{
				Error.Visible = false;
				ProgramUser usr = new ProgramUser("None", Login_Input.Text, Security.GetSha256Hash(Pass_Input.Text), null);
				var isExist = Security.Verify(ref usr);
				if (!isExist)
				{
					MessageBox.Show("Вы неверно ввели логин или пароль.", "Неверные данные", MessageBoxButtons.OK);
					return;
				}
				MessageBox.Show("Вы успешно вошли в систему!", "С вовзращением, " + usr.Username, MessageBoxButtons.OK);
			}
		}

		private void Register_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			FormHandler.GetInstance().CallForm(Helpers.Structures.CallForm.Login, Helpers.Structures.CallForm.Register);
			//Register reg = new Register();
			//reg.Show();
			//this.Hide();
		}

		private void Login_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
			//FormHandler.GetInstance().ClosingAll(Helpers.Structures.CallForm.Login);
		}
	}
}
