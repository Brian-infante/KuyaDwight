namespace Final_Project
{
    partial class frmRegister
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
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtFirst = new TextBox();
            txtLast = new TextBox();
            txtAge = new TextBox();
            btnSave = new Button();
            cmbSection = new ComboBox();
            cmbCourse = new ComboBox();
            btnReset = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(12, 62);
            label1.Name = "label1";
            label1.Size = new Size(89, 21);
            label1.TabIndex = 0;
            label1.Text = "FIrst Name:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(12, 97);
            label2.Name = "label2";
            label2.Size = new Size(91, 21);
            label2.TabIndex = 0;
            label2.Text = "Last Name: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(35, 132);
            label3.Name = "label3";
            label3.Size = new Size(66, 21);
            label3.TabIndex = 0;
            label3.Text = "Course: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(33, 167);
            label4.Name = "label4";
            label4.Size = new Size(68, 21);
            label4.TabIndex = 0;
            label4.Text = "Section: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(59, 202);
            label5.Name = "label5";
            label5.Size = new Size(44, 21);
            label5.TabIndex = 0;
            label5.Text = "Age: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label6.Location = new Point(12, 9);
            label6.Name = "label6";
            label6.Size = new Size(378, 30);
            label6.TabIndex = 0;
            label6.Text = "REGISTER STUDENT INFORMATION";
            // 
            // txtFirst
            // 
            txtFirst.Font = new Font("Segoe UI", 12F);
            txtFirst.Location = new Point(107, 54);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(196, 29);
            txtFirst.TabIndex = 1;
            // 
            // txtLast
            // 
            txtLast.Font = new Font("Segoe UI", 12F);
            txtLast.Location = new Point(107, 89);
            txtLast.Name = "txtLast";
            txtLast.Size = new Size(196, 29);
            txtLast.TabIndex = 1;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 12F);
            txtAge.Location = new Point(107, 194);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(196, 29);
            txtAge.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Lime;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnSave.Location = new Point(192, 229);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(132, 41);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // cmbSection
            // 
            cmbSection.Font = new Font("Segoe UI", 12F);
            cmbSection.FormattingEnabled = true;
            cmbSection.Items.AddRange(new object[] { "ACT - 1A", "ACT - 1B", "ACT - 1C", "ACT - 1D", "ACT - 1E", "ACT - 1F" });
            cmbSection.Location = new Point(107, 159);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(196, 29);
            cmbSection.TabIndex = 4;
            cmbSection.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbCourse
            // 
            cmbCourse.Font = new Font("Segoe UI", 12F);
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cmbCourse.Location = new Point(107, 124);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(196, 29);
            cmbCourse.TabIndex = 4;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.Red;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnReset.Location = new Point(93, 236);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 29);
            btnReset.TabIndex = 5;
            btnReset.Text = "RESET";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += button1_Click;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 298);
            Controls.Add(btnReset);
            Controls.Add(cmbCourse);
            Controls.Add(cmbSection);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(txtLast);
            Controls.Add(txtFirst);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmRegister";
            Text = "frmRegister";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtFirst;
        private TextBox txtLast;
        private TextBox txtAge;
        private Button btnSave;
        private ComboBox cmbSection;
        private ComboBox cmbCourse;
        private Button btnReset;
    }
}