namespace Final_Project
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
            lbl1 = new Label();
            lbl2 = new Label();
            txtUser = new TextBox();
            btnSubmit = new Button();
            txtPass = new TextBox();
            chbShow = new CheckBox();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbl1.Location = new Point(19, 30);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(114, 25);
            lbl1.TabIndex = 0;
            lbl1.Text = "UserName: ";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbl2.Location = new Point(19, 83);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(107, 25);
            lbl2.TabIndex = 1;
            lbl2.Text = "Password: ";
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 14F);
            txtUser.Location = new Point(121, 27);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "UserName";
            txtUser.Size = new Size(222, 32);
            txtUser.TabIndex = 2;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.Lime;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Location = new Point(130, 117);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(203, 33);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 14F);
            txtPass.Location = new Point(121, 80);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '•';
            txtPass.PlaceholderText = "Password";
            txtPass.Size = new Size(222, 32);
            txtPass.TabIndex = 2;
            // 
            // chbShow
            // 
            chbShow.AutoSize = true;
            chbShow.Location = new Point(349, 89);
            chbShow.Name = "chbShow";
            chbShow.Size = new Size(55, 19);
            chbShow.TabIndex = 6;
            chbShow.Text = "Show";
            chbShow.UseVisualStyleBackColor = true;
            chbShow.CheckedChanged += chbShow_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 204);
            Controls.Add(chbShow);
            Controls.Add(btnSubmit);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(lbl2);
            Controls.Add(lbl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Label lbl2;
        private TextBox txtUser;
        private Button btnSubmit;
        private TextBox txtPass;
        private CheckBox chbShow;
    }
}
