using HelpDesk.Common;
using HelpDesk.Common.Models;
using System.Linq;
using System.Windows.Forms;

namespace HelpDeskWinFormsApp
{
    public partial class RegistrationForm : Form
    {
        private readonly IProvider provider;

        public RegistrationForm(IProvider provider)
        {
            InitializeComponent();

            this.provider = provider;
        }

        private void RegistrationForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.Cancel || DialogResult == DialogResult.Abort)
            {
                return;
            }

            if (passwordTextBox.Text != replyPasswordTextBox.Text)
            {
                MessageBox.Show("Пароли не совпадают попробуйте еще раз!", 
                    "Ошибка",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);

                e.Cancel = true;

                replyPasswordTextBox.Clear();

                return;
            }

            if (!IsValidEmail(emailTextBox.Text))
            {
                MessageBox.Show("Введите корректный email (например, user@example.com)",
                       "Ошибка",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Warning);

                e.Cancel = true;
                emailTextBox.Clear();
                return;
            }

            var user = new User
            {
                Name = nameTextBox.Text,
                Login = loginTextBox.Text,
                Password = Methods.GetHashMD5(passwordTextBox.Text),
                Email = emailTextBox.Text
            };

            provider.AddUser(user);
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            if (!email.Contains('@'))
            {
                return false;
            }

            var atIndex = email.IndexOf("@");
            var afterAt = email.Substring(atIndex + 1);

            if (!afterAt.Contains("."))
            {
                return false;
            }

            if (afterAt.IndexOf('.') == 0)
            {
                return false;
            }

            return true;
        }
    }
}
