using SistemVodenjaKnjiznice.Classes;
using System;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    public partial class HomeUserControl : UserControl
    {
        public HomeUserControl()
        {
            InitializeComponent();
        }

        private void HomeUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                LoadUserInfo();
                Logger.Log("HomeUserControl load success");
            }
            catch (Exception ex)
            {
                Logger.Error("HomeUserControl load error: " + ex.Message);
            }
        }

        private void LoadUserInfo()
        {
            if (Session.CurrentUser == null || Session.CurrentRole == null) return;

            lblWelcome.Text = "Dobrodošel, " + Session.CurrentUser.FirstName + " " + Session.CurrentUser.LastName + "!";
            lblUsername.Text = "Uporabniško ime: " + Session.CurrentUser.Username;
            lblRole.Text = "Vloga: " + (Session.CurrentRole == Role.Guest ? "Član" : "Knjižničar");

            if (Session.CurrentRole == Role.Guest)
            {
                Guest guest = (Guest)Session.CurrentUser;
                lblEmail.Text = "E-pošta: " + guest.Email;
                lblPhone.Text = "Telefon: " + guest.Phone;
                lblExtra.Text = "";
            }
            else
            {
                Librarian librarian = (Librarian)Session.CurrentUser;
                lblEmail.Text = "";
                lblPhone.Text = "";
                lblExtra.Text = "Delovna vloga: " + librarian.RoleName;
            }
        }
    }
}