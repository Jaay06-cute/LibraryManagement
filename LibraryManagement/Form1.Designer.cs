namespace LibraryManagement
{
    partial class Form1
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
            pnlSide = new Panel();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label2 = new Label();
            label1 = new Label();
            pnlMain = new Panel();
            pnlSide.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSide
            // 
            pnlSide.BackColor = Color.DarkSlateGray;
            pnlSide.Controls.Add(button4);
            pnlSide.Controls.Add(button3);
            pnlSide.Controls.Add(button2);
            pnlSide.Controls.Add(button1);
            pnlSide.Controls.Add(label2);
            pnlSide.Controls.Add(label1);
            pnlSide.Dock = DockStyle.Left;
            pnlSide.Location = new Point(0, 0);
            pnlSide.Name = "pnlSide";
            pnlSide.Size = new Size(300, 744);
            pnlSide.TabIndex = 0;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkSlateGray;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(32, 302);
            button4.Name = "button4";
            button4.Size = new Size(236, 39);
            button4.TabIndex = 5;
            button4.Text = "Author";
            button4.UseVisualStyleBackColor = false;
            button4.Click += btnAuthor;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkSlateGray;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(32, 242);
            button3.Name = "button3";
            button3.Size = new Size(236, 39);
            button3.TabIndex = 4;
            button3.Text = "Books";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnBooks;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkSlateGray;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(32, 181);
            button2.Name = "button2";
            button2.Size = new Size(236, 39);
            button2.TabIndex = 3;
            button2.Text = "Members";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnMembers;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSlateGray;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(32, 121);
            button1.Name = "button1";
            button1.Size = new Size(236, 39);
            button1.TabIndex = 2;
            button1.Text = "Borrow";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnBorrow;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(-26, 59);
            label2.Name = "label2";
            label2.Size = new Size(354, 32);
            label2.TabIndex = 1;
            label2.Text = "__________________________________";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(211, 38);
            label1.TabIndex = 0;
            label1.Text = "Library System";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.Azure;
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(300, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(878, 744);
            pnlMain.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 744);
            Controls.Add(pnlMain);
            Controls.Add(pnlSide);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            ImeMode = ImeMode.On;
            IsMdiContainer = true;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "Form1";
            SizeGripStyle = SizeGripStyle.Show;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            pnlSide.ResumeLayout(false);
            pnlSide.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSide;
        private Label label1;
        private Panel pnlMain;
        private Label label2;
        private Button button1;
        private Button button4;
        private Button button3;
        private Button button2;
    }
}
