using POS_GeneralStore;

namespace ForgotPasswordForm;

public partial class loginForm : Form
{
    public loginForm()
    {
        InitializeComponent();
    }

    private void label2_Click(object sender, EventArgs e)
    {

    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxShowPassword.Checked)
        {
            textBoxPassword.UseSystemPasswordChar = false; 
        }
        else
        {
            textBoxPassword.UseSystemPasswordChar = true;
        }
    }

    private void label5_Click(object sender, EventArgs e)
    {
        forgotPass fp = new forgotPass();
        this.Hide();
        fp.Show();
    }
}
