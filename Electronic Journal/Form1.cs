
using Electronic_Journal.Data;
using Electronic_Journal.Models;

namespace Electronic_Journal
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        public AuthenticatedUser? CurrentUser { get; private set; }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Введіть логін.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введіть пароль.");
                txtPassword.Focus();
                return;
            }

            try
            {
                AuthenticatedUser? user =
                    AuthenticationService.Authenticate(username, password);

                if (user == null)
                {
                    MessageBox.Show(
                        "Неправильний логін або пароль.",
                        "Помилка авторизації",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                CurrentUser = user;

                switch (user.Role)
                {
                    case "Admin":
                        this.Hide();

                        using (AdminDashboard dashboard = new AdminDashboard(user))
                        {
                            dashboard.ShowDialog(this);
                        }

                        this.Show();
                        txtPassword.Clear();
                        txtPassword.Focus();
                        break;

                    case "Teacher":
                        this.Hide();

                        using (TeacherDashboard dashboard = new TeacherDashboard(user))
                        {
                            dashboard.ShowDialog(this);
                        }

                        this.Show();
                        txtPassword.Clear();
                        txtPassword.Focus();
                        break;

                    case "Student":
                        this.Hide();

                        using (StudentDashboard dashboard = new StudentDashboard(user))
                        {
                            dashboard.ShowDialog(this);
                        }

                        this.Show();
                        txtPassword.Clear();
                        txtPassword.Focus();
                        break;

                    default:
                        MessageBox.Show(
                            "Невідома роль користувача.",
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не вдалося виконати авторизацію.\n\n" + ex.Message,
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void pnlLogin_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}

