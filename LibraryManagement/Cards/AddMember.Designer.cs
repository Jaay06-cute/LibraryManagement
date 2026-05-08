namespace LibraryManagement.Cards
{
    partial class AddMember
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
            panel1 = new Panel();
            button1 = new Button();
            label3 = new Label();
            MemberCombo = new ComboBox();
            txtName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Azure;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(MemberCombo);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(678, 444);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Location = new Point(177, 313);
            button1.Name = "button1";
            button1.Size = new Size(317, 44);
            button1.TabIndex = 6;
            button1.Text = "Save Member";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Azure;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(80, 204);
            label3.Name = "label3";
            label3.Size = new Size(168, 32);
            label3.TabIndex = 5;
            label3.Text = "Member Type:";
            label3.Click += label3_Click;
            // 
            // MemberCombo
            // 
            MemberCombo.FormattingEnabled = true;
            MemberCombo.Items.AddRange(new object[] { "Student", "Faculty" });
            MemberCombo.Location = new Point(89, 251);
            MemberCombo.Name = "MemberCombo";
            MemberCombo.Size = new Size(514, 33);
            MemberCombo.TabIndex = 4;
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.GradientInactiveCaption;
            txtName.Location = new Point(89, 134);
            txtName.Name = "txtName";
            txtName.Size = new Size(514, 31);
            txtName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Azure;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(80, 99);
            label2.Name = "label2";
            label2.Size = new Size(90, 32);
            label2.TabIndex = 2;
            label2.Text = "Name: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Azure;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(27, 30);
            label1.Name = "label1";
            label1.Size = new Size(257, 38);
            label1.TabIndex = 1;
            label1.Text = "Add New Member";
            label1.Click += label1_Click;
            // 
            // AddMember
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(678, 444);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "AddMember";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Memeber";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox MemberCombo;
        private TextBox txtName;
        private Button button1;
    }
}