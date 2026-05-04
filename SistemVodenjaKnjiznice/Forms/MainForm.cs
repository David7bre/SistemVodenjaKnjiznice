using SistemVodenjaKnjiznice.Classes;
using SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms
{
    public partial class MainForm : Form
    {
        private bool isRestarting = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            try
            {
                tabControl.TabPages.Clear();
                tabControl.TabPages.Add(tabHome);
                tabControl.TabPages.Add(tabBooks);
                tabControl.TabPages.Add(tabBorrow);
                tabControl.TabPages.Add(tabRezervation);

                if (Session.CurrentRole == Role.Librarian)
                {
                    tabControl.TabPages.Add(tabCatalog);
                    tabControl.TabPages.Add(tabUsers);
                }


                Logger.Log("Main form load success");
            }
            catch (Exception ex)
            {
                Logger.Error("Main form load error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isRestarting) return;

            try
            {
                if (!booksUserControl1.CheckUnsavedChanges())
                {
                    e.Cancel = true;
                    return;
                }

                if (Session.CurrentRole == Role.Librarian &&
                    !usersUserControl1.CheckUnsavedChanges())
                {
                    e.Cancel = true;
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Izhod\n\nDa = Odjava\nNe = Samo zapri\nPrekliči = Ostani",
                    "Izhod",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }

                if (result == DialogResult.Yes)
                {
                    isRestarting = true;
                    Session.Logout();
                    Logger.Log("User logged out, restarting to login");
                    Application.Restart();
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Form closing error: " + ex.Message);
                MessageBox.Show("Napaka pri zapiranju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabBooks)
                booksUserControl1.ReloadData();
            else if (tabControl.SelectedTab == tabBorrow)
                borrowUserControl1.ReloadData();
            else if (tabControl.SelectedTab == tabRezervation)
                rezervationUserControl1.ReloadData();
            else if (tabControl.SelectedTab == tabCatalog)
                catalogUserControl1.ReloadData();
        }
    }
}