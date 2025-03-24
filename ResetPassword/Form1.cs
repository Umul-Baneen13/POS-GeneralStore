namespace ResetPassword
{
    public partial class resetPassword : Form
    {
        public static resetPassword instance;
        public resetPassword()
        {
            InitializeComponent();
            instance = this;
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string username = txtYourUsername.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Please fill in both fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }

        private void resetPassword_Load(object sender, EventArgs e)
        {

        }

        private void txtYourUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
