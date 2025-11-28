namespace CourseWork.GUI
{
	partial class MainMenu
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
			Menu = new TableLayoutPanel();
			ProgName = new Label();
			Generate = new Label();
			tableLayoutPanel1 = new TableLayoutPanel();
			button4 = new Button();
			button3 = new Button();
			button2 = new Button();
			button1 = new Button();
			Menu.SuspendLayout();
			tableLayoutPanel1.SuspendLayout();
			SuspendLayout();
			// 
			// Menu
			// 
			Menu.ColumnCount = 1;
			Menu.ColumnStyles.Add(new ColumnStyle());
			Menu.Controls.Add(ProgName, 0, 0);
			Menu.Controls.Add(Generate, 0, 1);
			Menu.Controls.Add(tableLayoutPanel1, 0, 2);
			Menu.Dock = DockStyle.Fill;
			Menu.Location = new Point(0, 0);
			Menu.Margin = new Padding(4);
			Menu.Name = "Menu";
			Menu.RowCount = 4;
			Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
			Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			Menu.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			Menu.Size = new Size(1143, 540);
			Menu.TabIndex = 0;
			// 
			// ProgName
			// 
			ProgName.AutoSize = true;
			ProgName.Dock = DockStyle.Fill;
			ProgName.Font = new Font("Verdana", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
			ProgName.Location = new Point(3, 0);
			ProgName.Name = "ProgName";
			ProgName.Size = new Size(1137, 54);
			ProgName.TabIndex = 0;
			ProgName.Text = "Электронный учебник приветствует вас!";
			ProgName.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// Generate
			// 
			Generate.AutoSize = true;
			Generate.Dock = DockStyle.Fill;
			Generate.Location = new Point(3, 54);
			Generate.Name = "Generate";
			Generate.Size = new Size(1137, 108);
			Generate.TabIndex = 1;
			Generate.Text = "label1";
			Generate.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 1;
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			tableLayoutPanel1.Controls.Add(button4, 0, 3);
			tableLayoutPanel1.Controls.Add(button3, 0, 2);
			tableLayoutPanel1.Controls.Add(button2, 0, 1);
			tableLayoutPanel1.Controls.Add(button1, 0, 0);
			tableLayoutPanel1.Dock = DockStyle.Fill;
			tableLayoutPanel1.Location = new Point(3, 165);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 4;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
			tableLayoutPanel1.Size = new Size(1137, 264);
			tableLayoutPanel1.TabIndex = 2;
			// 
			// button4
			// 
			button4.Dock = DockStyle.Fill;
			button4.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			button4.Location = new Point(145, 201);
			button4.Margin = new Padding(145, 3, 145, 3);
			button4.Name = "button4";
			button4.Size = new Size(847, 60);
			button4.TabIndex = 3;
			button4.Text = "Выход";
			button4.UseVisualStyleBackColor = true;
			button4.Click += button4_Click;
			// 
			// button3
			// 
			button3.Dock = DockStyle.Fill;
			button3.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			button3.Location = new Point(145, 135);
			button3.Margin = new Padding(145, 3, 145, 3);
			button3.Name = "button3";
			button3.Size = new Size(847, 60);
			button3.TabIndex = 2;
			button3.Text = "Интерпретатор";
			button3.UseVisualStyleBackColor = true;
			// 
			// button2
			// 
			button2.Dock = DockStyle.Fill;
			button2.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			button2.Location = new Point(145, 69);
			button2.Margin = new Padding(145, 3, 145, 3);
			button2.Name = "button2";
			button2.Size = new Size(847, 60);
			button2.TabIndex = 1;
			button2.Text = "Тесты";
			button2.UseVisualStyleBackColor = true;
			// 
			// button1
			// 
			button1.Dock = DockStyle.Fill;
			button1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			button1.Location = new Point(145, 3);
			button1.Margin = new Padding(145, 3, 145, 3);
			button1.Name = "button1";
			button1.Size = new Size(847, 60);
			button1.TabIndex = 0;
			button1.Text = "Теория";
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// MainMenu
			// 
			AutoScaleDimensions = new SizeF(10F, 18F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1143, 540);
			Controls.Add(Menu);
			Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			Margin = new Padding(4);
			Name = "MainMenu";
			Text = "Электронный учебник";
			FormClosed += MainMenu_FormClosed;
			Load += MainMenu_Load;
			Menu.ResumeLayout(false);
			Menu.PerformLayout();
			tableLayoutPanel1.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private TableLayoutPanel Menu;
		private Label ProgName;
		private Label Generate;
		private TableLayoutPanel tableLayoutPanel1;
		private Button button4;
		private Button button3;
		private Button button2;
		private Button button1;
	}
}