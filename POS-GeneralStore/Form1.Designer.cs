namespace ForgotPasswordForm;

partial class loginForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginForm));
        label1 = new Label();
        label2 = new Label();
        panel2 = new Panel();
        textBoxPassword = new TextBox();
        label4 = new Label();
        checkBoxShowPassword = new CheckBox();
        mainForm = new Label();
        panel1 = new Panel();
        textBox2 = new TextBox();
        label3 = new Label();
        label6 = new Label();
        comboBox1 = new ComboBox();
        panel3 = new Panel();
        btnResetPassword = new Button();
        panel2.SuspendLayout();
        panel1.SuspendLayout();
        panel3.SuspendLayout();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.BackColor = Color.Transparent;
        label1.Font = new Font("Bernard MT Condensed", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.Location = new Point(527, 54);
        label1.Name = "label1";
        label1.Size = new Size(154, 44);
        label1.TabIndex = 0;
        label1.Text = "Welcome";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.BackColor = Color.Transparent;
        label2.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.Location = new Point(508, 98);
        label2.Name = "label2";
        label2.Size = new Size(197, 21);
        label2.TabIndex = 1;
        label2.Text = "Please enter your details";
        label2.Click += label2_Click;
        // 
        // panel2
        // 
        panel2.BackColor = Color.Black;
        panel2.Controls.Add(textBoxPassword);
        panel2.Location = new Point(475, 223);
        panel2.Name = "panel2";
        panel2.Size = new Size(297, 23);
        panel2.TabIndex = 10;
        // 
        // textBoxPassword
        // 
        textBoxPassword.BackColor = Color.FromArgb(255, 182, 79);
        textBoxPassword.BorderStyle = BorderStyle.None;
        textBoxPassword.Location = new Point(8, 3);
        textBoxPassword.Name = "textBoxPassword";
        textBoxPassword.Size = new Size(279, 16);
        textBoxPassword.TabIndex = 3;
        textBoxPassword.UseSystemPasswordChar = true;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.BackColor = Color.Transparent;
        label4.Font = new Font("Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label4.Location = new Point(475, 201);
        label4.Name = "label4";
        label4.Size = new Size(84, 19);
        label4.TabIndex = 9;
        label4.Text = "Password";
        // 
        // checkBoxShowPassword
        // 
        checkBoxShowPassword.AutoSize = true;
        checkBoxShowPassword.BackColor = Color.Transparent;
        checkBoxShowPassword.Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        checkBoxShowPassword.ForeColor = Color.FromArgb(64, 64, 64);
        checkBoxShowPassword.Location = new Point(719, 201);
        checkBoxShowPassword.Name = "checkBoxShowPassword";
        checkBoxShowPassword.Size = new Size(53, 20);
        checkBoxShowPassword.TabIndex = 11;
        checkBoxShowPassword.Text = "Show";
        checkBoxShowPassword.UseVisualStyleBackColor = false;
        checkBoxShowPassword.CheckedChanged += checkBox1_CheckedChanged;
        // 
        // mainForm
        // 
        mainForm.AutoSize = true;
        mainForm.BackColor = Color.Transparent;
        mainForm.Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        mainForm.ForeColor = Color.FromArgb(64, 64, 64);
        mainForm.Location = new Point(679, 249);
        mainForm.Name = "mainForm";
        mainForm.Size = new Size(93, 16);
        mainForm.TabIndex = 12;
        mainForm.Text = "Forgot Password?";
        mainForm.Click += label5_Click;
        // 
        // panel1
        // 
        panel1.BackColor = Color.Black;
        panel1.Controls.Add(textBox2);
        panel1.Location = new Point(475, 162);
        panel1.Name = "panel1";
        panel1.Size = new Size(297, 23);
        panel1.TabIndex = 14;
        // 
        // textBox2
        // 
        textBox2.BackColor = Color.FromArgb(255, 182, 79);
        textBox2.BorderStyle = BorderStyle.None;
        textBox2.Location = new Point(8, 3);
        textBox2.Name = "textBox2";
        textBox2.Size = new Size(279, 16);
        textBox2.TabIndex = 3;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.BackColor = Color.Transparent;
        label3.Font = new Font("Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.Location = new Point(477, 140);
        label3.Name = "label3";
        label3.Size = new Size(88, 19);
        label3.TabIndex = 13;
        label3.Text = "Username";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.BackColor = Color.Transparent;
        label6.Font = new Font("Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label6.Location = new Point(475, 262);
        label6.Name = "label6";
        label6.Size = new Size(97, 19);
        label6.TabIndex = 15;
        label6.Text = "Select Role";
        // 
        // comboBox1
        // 
        comboBox1.BackColor = Color.FromArgb(255, 182, 79);
        comboBox1.FlatStyle = FlatStyle.Flat;
        comboBox1.FormattingEnabled = true;
        comboBox1.Items.AddRange(new object[] { "Admin", "Cashier" });
        comboBox1.Location = new Point(8, 3);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new Size(279, 23);
        comboBox1.TabIndex = 16;
        // 
        // panel3
        // 
        panel3.BackColor = Color.Black;
        panel3.Controls.Add(comboBox1);
        panel3.Location = new Point(475, 284);
        panel3.Name = "panel3";
        panel3.Size = new Size(297, 30);
        panel3.TabIndex = 17;
        // 
        // btnResetPassword
        // 
        btnResetPassword.BackColor = Color.Black;
        btnResetPassword.Cursor = Cursors.Hand;
        btnResetPassword.FlatStyle = FlatStyle.Popup;
        btnResetPassword.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnResetPassword.ForeColor = Color.White;
        btnResetPassword.Location = new Point(518, 332);
        btnResetPassword.Name = "btnResetPassword";
        btnResetPassword.Size = new Size(207, 36);
        btnResetPassword.TabIndex = 55;
        btnResetPassword.Text = "Log In";
        btnResetPassword.UseVisualStyleBackColor = false;
        // 
        // loginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
        BackgroundImageLayout = ImageLayout.Stretch;
        ClientSize = new Size(800, 450);
        Controls.Add(btnResetPassword);
        Controls.Add(panel3);
        Controls.Add(label6);
        Controls.Add(panel1);
        Controls.Add(label3);
        Controls.Add(mainForm);
        Controls.Add(checkBoxShowPassword);
        Controls.Add(panel2);
        Controls.Add(label4);
        Controls.Add(label2);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.None;
        Name = "loginForm";
        Text = "Login Form";
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        panel3.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private Label label2;
    private Panel panel2;
    private TextBox textBoxPassword;
    private Label label4;
    private CheckBox checkBoxShowPassword;
    private Label mainForm;
    private Panel panel1;
    private TextBox textBox2;
    private Label label3;
    private Label label6;
    private ComboBox comboBox1;
    private Panel panel3;
    private Button btnResetPassword;
}
