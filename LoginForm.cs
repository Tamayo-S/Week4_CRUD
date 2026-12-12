using System;
using System.Windows.Forms;

namespace Week4_CRUD
{
    public partial class LoginForm : Form
    {
        private readonly AuthRepository auth = new AuthRepository();

        public string SignedInUser { get; private set; } = "";

        public LoginForm()
        {
            InitializeComponent();

            btnExit.Click += btnExit_Click;

            lblStatus.ForeColor = System.Drawing.Color.Red;
            lblStatus.Location = new System.Drawing.Point(96, 277);
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            lblStatus.Text = "";

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                username.Length > 100)
            {
                lblStatus.Text = "Invalid username or password";

                AppLogger.Log("WARNING",
                    "Failed login attempt for user: " + username);

                return;
            }

            try
            {
                if (auth.ValidateLogin(username, password))
                {
                    SignedInUser = username;
                    txtPassword.Clear();

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    AppLogger.Log("WARNING",
                        "Failed login attempt for user: " + username);

                    lblStatus.Text = "Invalid username or password";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                AppLogger.Log("ERROR",
                    "Login database connection failed for user: " + username);

                lblStatus.Text = "Unable to connect to the database.";
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}