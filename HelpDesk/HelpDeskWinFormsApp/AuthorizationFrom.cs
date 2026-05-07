using HelpDesk.Common;
using HelpDesk.Common.Models;
using System;
using System.Windows.Forms;

namespace HelpDeskWinFormsApp
{
    public partial class AuthorizationFrom : Form
    {
        public bool RegistrationChoice { get; private set; } = false;
        private readonly IProvider provider;

        public AuthorizationFrom(IProvider provider)
        {
            InitializeComponent();
            this.provider = provider;
        }

        private void AuthorizationFrom_Shown(object sender, EventArgs e)
        {
            AddFirstEmployee();
            UnlockTextBox();
        }

        private void AuthorizationFrom_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.Cancel ||
                e.CloseReason == CloseReason.UserClosing)
            {
                return;
            }

            if (!ValidateUser())
            {
                e.Cancel = true;
            }
        }

        private void RegistrationButton_Click(object sender, EventArgs e)
        {
            RegistrationChoice = true;
            cancelButton.PerformClick();
        }

        private void UnlockTextBox()
        {
            LoginTextBox.Enabled = true;
            PasswordTextBox.Enabled = true;
            loginButton.Enabled = true;
            registrationButton.Enabled = true;
        }

        private void AddFirstEmployee()
        {
            var isEmptyUsers = provider.GetAllUsers();

            if (isEmptyUsers == null || isEmptyUsers.Count == 0)
            {
                var employee = new User
                {
                    Name = "startAdmin",
                    Login = "admin",
                    Password = Methods.GetHashMD5("admin"),
                    Email = "admin@admin.admin",
                    IsEmployee = true,
                    Department = "Разработка",
                    Function = "Разработчик"
                };

                provider.AddUser(employee);
            }
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private bool ValidateUser()
        {
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text))
            {
                ShowValidationError("Введите логин", LoginTextBox);
                return false;
            }

            if (LoginTextBox.Text.Contains(' '))
            {
                ShowValidationError("Логин не должен содержать пробелы", LoginTextBox);
                return false;
            }

            if (LoginTextBox.Text.Trim().Length > 50)
            {
                ShowValidationError("Логин слишком длинный (максимум 50 символов)", LoginTextBox);
                return false;
            }

            if (string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                ShowValidationError("Введите пароль", PasswordTextBox);
                return false;
            }

            if (!provider.IsCorrectLoginPassword(LoginTextBox.Text.Trim(), PasswordTextBox.Text))
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                PasswordTextBox.Clear();
                PasswordTextBox.Focus();
                return false;
            }

            return true;
        }

        private static void ShowValidationError(string message, Control controlToFocus)
        {
            MessageBox.Show(message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            controlToFocus.Focus();
        }
    }
}
