using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemVodenjaKnjiznice.Classes;

namespace SistemVodenjaKnjiznice.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            cmbRole.DataSource = Enum.GetValues(typeof(Role));
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Session.Logout();
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Role role = (Role)cmbRole.SelectedIndex;
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            bool success = Session.Login(role, username, password);
            if (!success)
            {
                MessageBox.Show(
                    "Napačno uporabniško ime ali geslo.",
                    "Napaka pri prijavi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void inputChanged(object sender, EventArgs e)
        {
            bool isValid =
                !string.IsNullOrWhiteSpace(txtUsername.Text) &&
                !string.IsNullOrWhiteSpace(txtPassword.Text) &&
                cmbRole.SelectedItem != null;

            btnLogin.Enabled = isValid;
        }

        private void btnRegistration_Click(object sender, EventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.ShowDialog();
        }
    }
}
