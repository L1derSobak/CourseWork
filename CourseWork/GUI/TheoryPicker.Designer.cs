namespace CourseWork.GUI
{
	partial class TheoryPicker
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
			Panel = new TableLayoutPanel();
			Invite = new Label();
			ButtonsContainer = new SplitContainer();
			Agree = new Button();
			Cancel = new Button();
			Panel.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)ButtonsContainer).BeginInit();
			ButtonsContainer.Panel1.SuspendLayout();
			ButtonsContainer.Panel2.SuspendLayout();
			ButtonsContainer.SuspendLayout();
			SuspendLayout();
			// 
			// Panel
			// 
			Panel.ColumnCount = 1;
			Panel.ColumnStyles.Add(new ColumnStyle());
			Panel.Controls.Add(Invite, 0, 0);
			Panel.Controls.Add(ButtonsContainer, 0, 2);
			Panel.Dock = DockStyle.Fill;
			Panel.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
			Panel.Location = new Point(0, 0);
			Panel.Name = "Panel";
			Panel.RowCount = 3;
			Panel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			Panel.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
			Panel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			Panel.Size = new Size(800, 450);
			Panel.TabIndex = 0;
			// 
			// Invite
			// 
			Invite.AutoSize = true;
			Invite.Dock = DockStyle.Fill;
			Invite.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
			Invite.Location = new Point(3, 0);
			Invite.Name = "Invite";
			Invite.Size = new Size(794, 90);
			Invite.TabIndex = 0;
			Invite.Text = "Пожалуйста, выберите язык, по которому хотите занматься теорией.";
			Invite.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// ButtonsContainer
			// 
			ButtonsContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			ButtonsContainer.Location = new Point(20, 380);
			ButtonsContainer.Margin = new Padding(20);
			ButtonsContainer.Name = "ButtonsContainer";
			// 
			// ButtonsContainer.Panel1
			// 
			ButtonsContainer.Panel1.Controls.Add(Agree);
			ButtonsContainer.Panel1MinSize = 20;
			// 
			// ButtonsContainer.Panel2
			// 
			ButtonsContainer.Panel2.Controls.Add(Cancel);
			ButtonsContainer.Panel2MinSize = 20;
			ButtonsContainer.Size = new Size(760, 50);
			ButtonsContainer.SplitterDistance = 372;
			ButtonsContainer.TabIndex = 1;
			// 
			// Agree
			// 
			Agree.Dock = DockStyle.Fill;
			Agree.Location = new Point(0, 0);
			Agree.Name = "Agree";
			Agree.Size = new Size(372, 50);
			Agree.TabIndex = 0;
			Agree.Text = "Выбрать";
			Agree.UseVisualStyleBackColor = true;
			Agree.Click += Agree_Click;
			// 
			// Cancel
			// 
			Cancel.Dock = DockStyle.Fill;
			Cancel.Location = new Point(0, 0);
			Cancel.Name = "Cancel";
			Cancel.Size = new Size(384, 50);
			Cancel.TabIndex = 1;
			Cancel.Text = "Отмена";
			Cancel.UseVisualStyleBackColor = true;
			Cancel.Click += Cancel_Click;
			// 
			// TheoryPicker
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(Panel);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "TheoryPicker";
			ShowIcon = false;
			ShowInTaskbar = false;
			Text = "Выбор теории";
			Load += TheoryPicker_Load;
			Panel.ResumeLayout(false);
			Panel.PerformLayout();
			ButtonsContainer.Panel1.ResumeLayout(false);
			ButtonsContainer.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)ButtonsContainer).EndInit();
			ButtonsContainer.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private TableLayoutPanel Panel;
		private Label Invite;
		private SplitContainer ButtonsContainer;
		private Button Agree;
		private Button Cancel;
	}
}