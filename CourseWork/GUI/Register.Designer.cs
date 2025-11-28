namespace CourseWork
{
	partial class Register
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			MainMenu = new TableLayoutPanel();
			Welcome = new Label();
			label2 = new Label();
			RegButt = new Button();
			LoginLink = new LinkLabel();
			DataInputGroup = new TableLayoutPanel();
			PasswordInput = new TextBox();
			LoginInput = new TextBox();
			PasswordLabel = new Label();
			LoginLabel = new Label();
			UserNameLabel = new Label();
			UserNameInput = new TextBox();
			MainMenu.SuspendLayout();
			DataInputGroup.SuspendLayout();
			SuspendLayout();
			// 
			// MainMenu
			// 
			MainMenu.ColumnCount = 1;
			MainMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			MainMenu.Controls.Add(Welcome, 0, 0);
			MainMenu.Controls.Add(label2, 0, 1);
			MainMenu.Controls.Add(RegButt, 0, 4);
			MainMenu.Controls.Add(LoginLink, 0, 5);
			MainMenu.Controls.Add(DataInputGroup, 0, 2);
			MainMenu.Dock = DockStyle.Fill;
			MainMenu.Location = new Point(0, 0);
			MainMenu.Margin = new Padding(4);
			MainMenu.Name = "MainMenu";
			MainMenu.RowCount = 6;
			MainMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
			MainMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
			MainMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			MainMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
			MainMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
			MainMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
			MainMenu.Size = new Size(1143, 540);
			MainMenu.TabIndex = 0;
			// 
			// Welcome
			// 
			Welcome.AutoSize = true;
			Welcome.Dock = DockStyle.Fill;
			Welcome.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			Welcome.Location = new Point(4, 0);
			Welcome.Margin = new Padding(4, 0, 4, 0);
			Welcome.Name = "Welcome";
			Welcome.Size = new Size(1135, 54);
			Welcome.TabIndex = 1;
			Welcome.Text = "Рады приветствовать в электронном учебнике!";
			Welcome.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Dock = DockStyle.Fill;
			label2.Location = new Point(4, 54);
			label2.Margin = new Padding(4, 0, 4, 0);
			label2.Name = "label2";
			label2.Size = new Size(1135, 81);
			label2.TabIndex = 2;
			label2.Text = "Для начала работы в системе, пожалуйста, введите, как к вам обращаться, а также придумайте логин и паролью";
			label2.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// RegButt
			// 
			RegButt.AutoSize = true;
			RegButt.Dock = DockStyle.Fill;
			RegButt.Location = new Point(4, 463);
			RegButt.Margin = new Padding(4);
			RegButt.Name = "RegButt";
			RegButt.Size = new Size(1135, 46);
			RegButt.TabIndex = 3;
			RegButt.Text = "Зарегестрироваться";
			RegButt.UseVisualStyleBackColor = true;
			RegButt.Click += RegButt_Click;
			// 
			// LoginLink
			// 
			LoginLink.AutoSize = true;
			LoginLink.Dock = DockStyle.Fill;
			LoginLink.Location = new Point(4, 513);
			LoginLink.Margin = new Padding(4, 0, 4, 0);
			LoginLink.Name = "LoginLink";
			LoginLink.Size = new Size(1135, 27);
			LoginLink.TabIndex = 4;
			LoginLink.TabStop = true;
			LoginLink.Text = "Я уже смешарик";
			LoginLink.TextAlign = ContentAlignment.MiddleCenter;
			LoginLink.LinkClicked += LoginLink_LinkClicked;
			// 
			// DataInputGroup
			// 
			DataInputGroup.ColumnCount = 2;
			DataInputGroup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.8986778F));
			DataInputGroup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71.10132F));
			DataInputGroup.Controls.Add(PasswordInput, 1, 2);
			DataInputGroup.Controls.Add(LoginInput, 1, 1);
			DataInputGroup.Controls.Add(PasswordLabel, 0, 2);
			DataInputGroup.Controls.Add(LoginLabel, 0, 1);
			DataInputGroup.Controls.Add(UserNameLabel, 0, 0);
			DataInputGroup.Controls.Add(UserNameInput, 1, 0);
			DataInputGroup.Dock = DockStyle.Fill;
			DataInputGroup.Location = new Point(4, 139);
			DataInputGroup.Margin = new Padding(4);
			DataInputGroup.Name = "DataInputGroup";
			DataInputGroup.RowCount = 3;
			DataInputGroup.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
			DataInputGroup.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
			DataInputGroup.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
			DataInputGroup.Size = new Size(1135, 100);
			DataInputGroup.TabIndex = 5;
			// 
			// PasswordInput
			// 
			PasswordInput.Dock = DockStyle.Fill;
			PasswordInput.Location = new Point(331, 73);
			PasswordInput.Margin = new Padding(3, 3, 15, 3);
			PasswordInput.Name = "PasswordInput";
			PasswordInput.Size = new Size(789, 27);
			PasswordInput.TabIndex = 9;
			// 
			// LoginInput
			// 
			LoginInput.Dock = DockStyle.Fill;
			LoginInput.Location = new Point(331, 38);
			LoginInput.Margin = new Padding(3, 3, 15, 3);
			LoginInput.Name = "LoginInput";
			LoginInput.Size = new Size(789, 27);
			LoginInput.TabIndex = 8;
			// 
			// PasswordLabel
			// 
			PasswordLabel.AutoSize = true;
			PasswordLabel.Dock = DockStyle.Fill;
			PasswordLabel.Location = new Point(3, 70);
			PasswordLabel.Name = "PasswordLabel";
			PasswordLabel.Size = new Size(322, 30);
			PasswordLabel.TabIndex = 7;
			PasswordLabel.Text = "Ваш пароль:";
			PasswordLabel.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// LoginLabel
			// 
			LoginLabel.AutoSize = true;
			LoginLabel.Dock = DockStyle.Fill;
			LoginLabel.Location = new Point(3, 35);
			LoginLabel.Name = "LoginLabel";
			LoginLabel.Size = new Size(322, 35);
			LoginLabel.TabIndex = 6;
			LoginLabel.Text = "Ваш логин:";
			LoginLabel.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// UserNameLabel
			// 
			UserNameLabel.AutoSize = true;
			UserNameLabel.Dock = DockStyle.Fill;
			UserNameLabel.Location = new Point(3, 0);
			UserNameLabel.Name = "UserNameLabel";
			UserNameLabel.Size = new Size(322, 35);
			UserNameLabel.TabIndex = 0;
			UserNameLabel.Text = "Ваше имя:";
			UserNameLabel.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// UserNameInput
			// 
			UserNameInput.Dock = DockStyle.Fill;
			UserNameInput.Location = new Point(331, 3);
			UserNameInput.Margin = new Padding(3, 3, 15, 3);
			UserNameInput.Name = "UserNameInput";
			UserNameInput.Size = new Size(789, 27);
			UserNameInput.TabIndex = 3;
			// 
			// Register
			// 
			AutoScaleDimensions = new SizeF(10F, 18F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1143, 540);
			Controls.Add(MainMenu);
			Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			Margin = new Padding(4);
			Name = "Register";
			Text = "Регистрация";
			FormClosed += Register_FormClosed;
			Load += Register_Load;
			MainMenu.ResumeLayout(false);
			MainMenu.PerformLayout();
			DataInputGroup.ResumeLayout(false);
			DataInputGroup.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private TableLayoutPanel MainMenu;
		private Label Welcome;
		private Label label2;
		private Button RegButt;
		private LinkLabel LoginLink;
		private TableLayoutPanel DataInputGroup;
		private Label UserNameLabel;
		private TextBox UserNameInput;
		private Label PasswordLabel;
		private Label LoginLabel;
		private TextBox PasswordInput;
		private TextBox LoginInput;
	}
}