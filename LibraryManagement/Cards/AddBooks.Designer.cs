namespace LibraryManagement.Cards
{
    partial class AddBooks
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
            label1 = new Label();
            label2 = new Label();
            txtTitle = new TextBox();
            button1 = new Button();
            panel1 = new Panel();
            label5 = new Label();
            txtISBN = new TextBox();
            label4 = new Label();
            Checklist = new CheckedListBox();
            label3 = new Label();
            txtQuantity = new NumericUpDown();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtQuantity).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Azure;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(19, 18);
            label1.Name = "label1";
            label1.Size = new Size(214, 38);
            label1.TabIndex = 1;
            label1.Text = "Add New Book";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Azure;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(63, 60);
            label2.Name = "label2";
            label2.Size = new Size(60, 32);
            label2.TabIndex = 2;
            label2.Text = "Title";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = SystemColors.GradientInactiveCaption;
            txtTitle.Location = new Point(89, 95);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(514, 31);
            txtTitle.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Location = new Point(188, 377);
            button1.Name = "button1";
            button1.Size = new Size(317, 44);
            button1.TabIndex = 6;
            button1.Text = "Save Book";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Azure;
            panel1.Controls.Add(txtQuantity);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtISBN);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(Checklist);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtTitle);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(678, 444);
            panel1.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Azure;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(383, 131);
            label5.Name = "label5";
            label5.Size = new Size(106, 32);
            label5.TabIndex = 10;
            label5.Text = "Quantity";
            // 
            // txtISBN
            // 
            txtISBN.BackColor = SystemColors.GradientInactiveCaption;
            txtISBN.Location = new Point(89, 166);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(246, 31);
            txtISBN.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Azure;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(63, 131);
            label4.Name = "label4";
            label4.Size = new Size(65, 32);
            label4.TabIndex = 8;
            label4.Text = "ISBN";
            // 
            // Checklist
            // 
            Checklist.BackColor = Color.Azure;
            Checklist.FormattingEnabled = true;
            Checklist.Location = new Point(89, 244);
            Checklist.Name = "Checklist";
            Checklist.Size = new Size(514, 116);
            Checklist.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Azure;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(79, 209);
            label3.Name = "label3";
            label3.Size = new Size(87, 32);
            label3.TabIndex = 5;
            label3.Text = "Author";
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = SystemColors.InactiveCaption;
            txtQuantity.Location = new Point(383, 166);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(220, 31);
            txtQuantity.TabIndex = 12;
            // 
            // AddBooks
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(678, 444);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "AddBooks";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Books";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtQuantity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtTitle;
        private Button button1;
        private Panel panel1;
        private Label label3;
        private Label label5;
        private TextBox txtISBN;
        private Label label4;
        private CheckedListBox Checklist;
        private NumericUpDown txtQuantity;
    }
}