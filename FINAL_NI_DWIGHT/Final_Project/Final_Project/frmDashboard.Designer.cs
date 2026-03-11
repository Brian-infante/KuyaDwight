namespace Final_Project
{
    partial class frmDashboard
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
            btnRegister = new Button();
            btnStudent = new Button();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(49, 138);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(286, 112);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "REGISTER STUDENT";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnStudent
            // 
            btnStudent.Location = new Point(437, 138);
            btnStudent.Name = "btnStudent";
            btnStudent.Size = new Size(286, 112);
            btnStudent.TabIndex = 0;
            btnStudent.Text = "STUDENT LIST";
            btnStudent.UseVisualStyleBackColor = true;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStudent);
            Controls.Add(btnRegister);
            Name = "frmDashboard";
            Text = "frmDashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegister;
        private Button btnStudent;
    }
}