using SistemVodenjaKnjiznice.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistration_Click(object sender, EventArgs e)
        {
            string fistName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            bool success = Session.RegisterGuest(fistName, lastName, email, phone, username, password);
            if (!success)
            {
                MessageBox.Show(
                    "Registracija ni uspela. Preverite vnešene podatke in poskusite znova.",
                    "Napaka pri registraciji",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            this.Hide();
        }

        private void inputChanged(object sender, EventArgs e)
        {
            bool valid =
                !string.IsNullOrWhiteSpace(txtFirstName.Text) &&
                !string.IsNullOrWhiteSpace(txtLastName.Text) &&
                !string.IsNullOrWhiteSpace(txtUsername.Text) &&
                !string.IsNullOrWhiteSpace(txtPassword.Text) &&
                txtPassword.Text == txtPasswordRepeat.Text &&

                System.Text.RegularExpressions.Regex.IsMatch(txtPassword.Text, @"^(?=.*[A-Za-z])(?=.*\d).{6,}$") &&

                (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) &&

                (string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    System.Text.RegularExpressions.Regex.IsMatch(txtPhone.Text, @"^\+?[0-9\s]{7,15}$"));

            btnRegistration.Enabled = valid;
        }
    }
}
