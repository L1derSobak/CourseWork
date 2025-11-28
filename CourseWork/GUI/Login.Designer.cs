namespace CourseWork
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			Main_Menu = new TableLayoutPanel();
			Program_Name = new Label();
			Description = new Label();
			Register_Link = new LinkLabel();
			DataInput = new TableLayoutPanel();
			Pass_Input = new TextBox();
			Login_Label = new Label();
			label2 = new Label();
			Login_Input = new TextBox();
			LoginGroup = new TableLayoutPanel();
			Login_Btn = new Button();
			Error = new Label();
			Main_Menu.SuspendLayout();
			DataInput.SuspendLayout();
			LoginGroup.SuspendLayout();
			SuspendLayout();
			// 
			// Main_Menu
			// 
			Main_Menu.ColumnCount = 1;
			Main_Menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			Main_Menu.Controls.Add(Program_Name, 0, 0);
			Main_Menu.Controls.Add(Description, 0, 1);
			Main_Menu.Controls.Add(Register_Link, 0, 4);
			Main_Menu.Controls.Add(DataInput, 0, 2);
			Main_Menu.Controls.Add(LoginGroup, 0, 3);
			Main_Menu.Dock = DockStyle.Fill;
			Main_Menu.Location = new Point(0, 0);
			Main_Menu.Name = "Main_Menu";
			Main_Menu.RowCount = 5;
			Main_Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
			Main_Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			Main_Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
			Main_Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			Main_Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
			Main_Menu.Size = new Size(800, 450);
			Main_Menu.TabIndex = 0;
			// 
			// Program_Name
			// 
			Program_Name.AutoSize = true;
			Program_Name.Dock = DockStyle.Fill;
			Program_Name.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
			Program_Name.Location = new Point(3, 0);
			Program_Name.Name = "Program_Name";
			Program_Name.Size = new Size(794, 67);
			Program_Name.TabIndex = 1;
			Program_Name.Text = "Цифровой справочник приветствует вас!!";
			Program_Name.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// Description
			// 
			Description.AutoSize = true;
			Description.Dock = DockStyle.Fill;
			Description.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			Description.Location = new Point(3, 67);
			Description.Name = "Description";
			Description.Size = new Size(794, 90);
			Description.TabIndex = 2;
			Description.Text = "Добро пожаловать в \"Цифровой справочник\" - программу для изучения языков программирование с закреплением и практикой.\r\nДля начала работы войдите в систему.";
			Description.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// Register_Link
			// 
			Register_Link.AutoSize = true;
			Register_Link.Dock = DockStyle.Fill;
			Register_Link.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			Register_Link.Location = new Point(3, 427);
			Register_Link.Name = "Register_Link";
			Register_Link.Size = new Size(794, 23);
			Register_Link.TabIndex = 0;
			Register_Link.TabStop = true;
			Register_Link.Text = "Нажмите сюда, если у вас нет ещё учётной записи.\r\n";
			Register_Link.TextAlign = ContentAlignment.MiddleCenter;
			Register_Link.LinkClicked += Register_Link_LinkClicked;
			// 
			// DataInput
			// 
			DataInput.ColumnCount = 2;
			DataInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			DataInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			DataInput.Controls.Add(Pass_Input, 1, 1);
			DataInput.Controls.Add(Login_Label, 0, 0);
			DataInput.Controls.Add(label2, 0, 1);
			DataInput.Controls.Add(Login_Input, 1, 0);
			DataInput.Dock = DockStyle.Fill;
			DataInput.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			DataInput.Location = new Point(3, 160);
			DataInput.Name = "DataInput";
			DataInput.RowCount = 2;
			DataInput.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			DataInput.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			DataInput.Size = new Size(794, 174);
			DataInput.TabIndex = 3;
			// 
			// Pass_Input
			// 
			Pass_Input.Dock = DockStyle.Fill;
			Pass_Input.Font = new Font("Verdana", 12F, FontStyle.Italic, GraphicsUnit.Point, 204);
			Pass_Input.Location = new Point(400, 90);
			Pass_Input.Name = "Pass_Input";
			Pass_Input.PlaceholderText = "*ваш пароль*";
			Pass_Input.Size = new Size(391, 27);
			Pass_Input.TabIndex = 3;
			Pass_Input.TextAlign = HorizontalAlignment.Center;
			// 
			// Login_Label
			// 
			Login_Label.AutoSize = true;
			Login_Label.Dock = DockStyle.Fill;
			Login_Label.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			Login_Label.Location = new Point(3, 0);
			Login_Label.Name = "Login_Label";
			Login_Label.Size = new Size(391, 87);
			Login_Label.TabIndex = 0;
			Login_Label.Text = "Логин:";
			Login_Label.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Dock = DockStyle.Fill;
			label2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			label2.Location = new Point(3, 87);
			label2.Name = "label2";
			label2.Size = new Size(391, 87);
			label2.TabIndex = 1;
			label2.Text = "Пароль:";
			label2.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// Login_Input
			// 
			Login_Input.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
			Login_Input.Font = new Font("Verdana", 12F, FontStyle.Italic, GraphicsUnit.Point, 204);
			Login_Input.Location = new Point(400, 3);
			Login_Input.Name = "Login_Input";
			Login_Input.PlaceholderText = "*ваш логин*";
			Login_Input.Size = new Size(391, 27);
			Login_Input.TabIndex = 2;
			Login_Input.TextAlign = HorizontalAlignment.Center;
			// 
			// LoginGroup
			// 
			LoginGroup.ColumnCount = 1;
			LoginGroup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			LoginGroup.Controls.Add(Login_Btn, 0, 1);
			LoginGroup.Controls.Add(Error, 0, 0);
			LoginGroup.Dock = DockStyle.Fill;
			LoginGroup.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			LoginGroup.Location = new Point(3, 340);
			LoginGroup.Name = "LoginGroup";
			LoginGroup.RowCount = 2;
			LoginGroup.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
			LoginGroup.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
			LoginGroup.Size = new Size(794, 84);
			LoginGroup.TabIndex = 4;
			// 
			// Login_Btn
			// 
			Login_Btn.Dock = DockStyle.Fill;
			Login_Btn.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			Login_Btn.Location = new Point(3, 36);
			Login_Btn.Name = "Login_Btn";
			Login_Btn.Size = new Size(788, 45);
			Login_Btn.TabIndex = 0;
			Login_Btn.Text = "Войти";
			Login_Btn.UseVisualStyleBackColor = true;
			Login_Btn.Click += Login_Btn_Click;
			// 
			// Error
			// 
			Error.AutoSize = true;
			Error.Dock = DockStyle.Fill;
			Error.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			Error.ForeColor = Color.Red;
			Error.Location = new Point(3, 0);
			Error.Name = "Error";
			Error.Size = new Size(788, 33);
			Error.TabIndex = 1;
			Error.Text = "Error";
			Error.TextAlign = ContentAlignment.MiddleCenter;
			Error.Visible = false;
			// 
			// Login
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(Main_Menu);
			Name = "Login";
			Text = "Вход в систему";
			FormClosed += Login_FormClosed;
			Main_Menu.ResumeLayout(false);
			Main_Menu.PerformLayout();
			DataInput.ResumeLayout(false);
			DataInput.PerformLayout();
			LoginGroup.ResumeLayout(false);
			LoginGroup.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private TableLayoutPanel Main_Menu;
		private Label Program_Name;
		private Label Description;
		private LinkLabel Register_Link;
		private TableLayoutPanel DataInput;
		private TableLayoutPanel LoginGroup;
		private Label Login_Label;
		private Label label2;
		private TextBox Login_Input;
		private Button Login_Btn;
		private Label Error;
		private TextBox Pass_Input;
	}
}
