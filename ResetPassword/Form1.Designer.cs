namespace ResetPassword
{
    partial class resetPassword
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(resetPassword));
            label1 = new Label();
            panel1 = new Panel();
            txtYourUsername = new TextBox();
            label3 = new Label();
            panel2 = new Panel();
            txtNewPassword = new TextBox();
            label2 = new Label();
            btnResetPassword = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Bernard MT Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(508, 54);
            label1.Name = "label1";
            label1.Size = new Size(221, 38);
            label1.TabIndex = 1;
            label1.Text = "Reset Password";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(txtYourUsername);
            panel1.Location = new Point(462, 152);
            panel1.Name = "panel1";
            panel1.Size = new Size(297, 23);
            panel1.TabIndex = 6;
            // 
            // txtYourUsername
            // 
            txtYourUsername.BackColor = Color.FromArgb(255, 182, 79);
            txtYourUsername.BorderStyle = BorderStyle.None;
            txtYourUsername.Location = new Point(8, 3);
            txtYourUsername.Name = "txtYourUsername";
            txtYourUsername.Size = new Size(279, 16);
            txtYourUsername.TabIndex = 3;
            txtYourUsername.TextChanged += txtYourUsername_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(462, 130);
            label3.Name = "label3";
            label3.Size = new Size(176, 19);
            label3.TabIndex = 5;
            label3.Text = "Enter Your Username";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(txtNewPassword);
            panel2.Location = new Point(462, 233);
            panel2.Name = "panel2";
            panel2.Size = new Size(297, 23);
            panel2.TabIndex = 8;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.FromArgb(255, 182, 79);
            txtNewPassword.BorderStyle = BorderStyle.None;
            txtNewPassword.Location = new Point(8, 3);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(279, 16);
            txtNewPassword.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(462, 211);
            label2.Name = "label2";
            label2.Size = new Size(170, 19);
            label2.TabIndex = 7;
            label2.Text = "Enter New Password";
            // 
            // btnResetPassword
            // 
            btnResetPassword.BackColor = Color.Black;
            btnResetPassword.Cursor = Cursors.Hand;
            btnResetPassword.FlatStyle = FlatStyle.Popup;
            btnResetPassword.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(508, 288);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(207, 36);
            btnResetPassword.TabIndex = 54;
            btnResetPassword.Text = "Reset Password";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // resetPassword
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnResetPassword);
            Controls.Add(panel2);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(label3);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "resetPassword";
            Text = "ResetPassword";
            Load += resetPassword_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private TextBox txtYourUsername;
        private Label label3;
        private Panel panel2;
        private TextBox txtNewPassword;
        private Label label2;
        private Button btnResetPassword;
    }
}
