namespace LibraryManagement
{
    partial class BorrowControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            panel4 = new Panel();
            txtTotal = new TextBox();
            label13 = new Label();
            txtNumDays = new TextBox();
            label12 = new Label();
            txtAmount = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            panel3 = new Panel();
            txtBookAvailable = new TextBox();
            label9 = new Label();
            label8 = new Label();
            button1 = new Button();
            BookCombo = new ComboBox();
            label4 = new Label();
            MemberCombo = new ComboBox();
            label3 = new Label();
            transactionCombo = new ComboBox();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(878, 93);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Azure;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(17, 20);
            label1.Name = "label1";
            label1.Size = new Size(269, 38);
            label1.TabIndex = 0;
            label1.Text = "Check-Out / Return";
            // 
            // panel2
            // 
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel2.ForeColor = Color.DarkSlateGray;
            panel2.Location = new Point(0, 93);
            panel2.Name = "panel2";
            panel2.Size = new Size(878, 651);
            panel2.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.BackColor = Color.DarkSlateGray;
            panel4.Controls.Add(txtTotal);
            panel4.Controls.Add(label13);
            panel4.Controls.Add(txtNumDays);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(txtAmount);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(label5);
            panel4.Location = new Point(543, 40);
            panel4.Name = "panel4";
            panel4.Size = new Size(319, 569);
            panel4.TabIndex = 1;
            // 
            // txtTotal
            // 
            txtTotal.Enabled = false;
            txtTotal.Location = new Point(30, 455);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(275, 45);
            txtTotal.TabIndex = 14;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.DarkSlateGray;
            label13.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.White;
            label13.Location = new Point(82, 405);
            label13.Name = "label13";
            label13.Size = new Size(148, 30);
            label13.TabIndex = 15;
            label13.Text = "Total Payment";
            // 
            // txtNumDays
            // 
            txtNumDays.Enabled = false;
            txtNumDays.Location = new Point(210, 313);
            txtNumDays.Name = "txtNumDays";
            txtNumDays.Size = new Size(95, 45);
            txtNumDays.TabIndex = 12;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.DarkSlateGray;
            label12.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.White;
            label12.Location = new Point(19, 323);
            label12.Name = "label12";
            label12.Size = new Size(185, 30);
            label12.TabIndex = 13;
            label12.Text = "Numbers of Days:";
            // 
            // txtAmount
            // 
            txtAmount.Enabled = false;
            txtAmount.Location = new Point(210, 245);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(95, 45);
            txtAmount.TabIndex = 10;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.DarkSlateGray;
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.White;
            label11.Location = new Point(19, 255);
            label11.Name = "label11";
            label11.Size = new Size(175, 30);
            label11.TabIndex = 11;
            label11.Text = "Amount per day:";
            label11.Click += label11_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkSlateGray;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(19, 208);
            label10.Name = "label10";
            label10.Size = new Size(142, 32);
            label10.TabIndex = 10;
            label10.Text = "Calculation";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkSlateGray;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(47, 129);
            label7.Name = "label7";
            label7.Size = new Size(213, 30);
            label7.TabIndex = 9;
            label7.Text = "Faculty      -      $0.50";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DarkSlateGray;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(47, 84);
            label6.Name = "label6";
            label6.Size = new Size(215, 30);
            label6.TabIndex = 8;
            label6.Text = "Student     -      $2.00";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkSlateGray;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(19, 37);
            label5.Name = "label5";
            label5.Size = new Size(149, 32);
            label5.TabIndex = 7;
            label5.Text = "Fee Legend:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkSlateGray;
            panel3.Controls.Add(txtBookAvailable);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(BookCombo);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(MemberCombo);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(transactionCombo);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(18, 40);
            panel3.Name = "panel3";
            panel3.Size = new Size(505, 569);
            panel3.TabIndex = 0;
            // 
            // txtBookAvailable
            // 
            txtBookAvailable.Enabled = false;
            txtBookAvailable.Location = new Point(248, 468);
            txtBookAvailable.Name = "txtBookAvailable";
            txtBookAvailable.Size = new Size(68, 45);
            txtBookAvailable.TabIndex = 9;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.DarkSlateGray;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(248, 468);
            label9.Name = "label9";
            label9.Size = new Size(0, 32);
            label9.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.DarkSlateGray;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(22, 476);
            label8.Name = "label8";
            label8.Size = new Size(220, 32);
            label8.TabIndex = 7;
            label8.Text = "Book Availability: ";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(104, 391);
            button1.Name = "button1";
            button1.Size = new Size(276, 34);
            button1.TabIndex = 6;
            button1.Text = "Proceed";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // BookCombo
            // 
            BookCombo.FormattingEnabled = true;
            BookCombo.Location = new Point(52, 313);
            BookCombo.Name = "BookCombo";
            BookCombo.Size = new Size(396, 46);
            BookCombo.TabIndex = 5;
            BookCombo.SelectedIndexChanged += BookCombo_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkSlateGray;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(22, 269);
            label4.Name = "label4";
            label4.Size = new Size(72, 32);
            label4.TabIndex = 4;
            label4.Text = "Book";
            // 
            // MemberCombo
            // 
            MemberCombo.FormattingEnabled = true;
            MemberCombo.Items.AddRange(new object[] { "Faculty", "Student" });
            MemberCombo.Location = new Point(52, 194);
            MemberCombo.Name = "MemberCombo";
            MemberCombo.Size = new Size(396, 46);
            MemberCombo.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkSlateGray;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(22, 150);
            label3.Name = "label3";
            label3.Size = new Size(110, 32);
            label3.TabIndex = 2;
            label3.Text = "Member";
            // 
            // transactionCombo
            // 
            transactionCombo.FormattingEnabled = true;
            transactionCombo.Items.AddRange(new object[] { "Check-Out", "Return" });
            transactionCombo.Location = new Point(52, 68);
            transactionCombo.Name = "transactionCombo";
            transactionCombo.Size = new Size(396, 46);
            transactionCombo.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkSlateGray;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(22, 21);
            label2.Name = "label2";
            label2.Size = new Size(146, 32);
            label2.TabIndex = 0;
            label2.Text = "Transaction";
            // 
            // BorrowControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "BorrowControl";
            Size = new Size(878, 744);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Panel panel4;
        private Panel panel3;
        private Label label2;
        private Button button1;
        private ComboBox BookCombo;
        private Label label4;
        private ComboBox MemberCombo;
        private Label label3;
        private ComboBox transactionCombo;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label9;
        private Label label8;
        private Label label11;
        private Label label10;
        private TextBox txtBookAvailable;
        private TextBox txtTotal;
        private Label label13;
        private TextBox txtNumDays;
        private Label label12;
        private TextBox txtAmount;
    }
}
