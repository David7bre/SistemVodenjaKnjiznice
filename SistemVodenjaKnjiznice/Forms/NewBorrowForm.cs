using SistemVodenjaKnjiznice.Classes;
using SistemVodenjaKnjiznice.Forms.UserControls;
using SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms
{
    public partial class NewBorrowForm : Form
    {
        public int SelectedMemberId { get; private set; }

        private int bookId;
        private string bookTitle;
        private SistemVodenjaKnjizniceDataSet dataSet = new SistemVodenjaKnjizniceDataSet();

        public NewBorrowForm(int bookId, string bookTitle)
        {
            InitializeComponent();
            this.bookId = bookId;
            this.bookTitle = bookTitle;
        }

        private void NewBorrowForm_Load(object sender, EventArgs e)
        {
            try
            {
                lblBook.Text = "Knjiga: " + bookTitle;
                LoadMembers("");
                Logger.Log("NewBorrowForm load success");
            }
            catch (Exception ex)
            {
                Logger.Error("NewBorrowForm load error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMembers(string search)
        {
            dataSet.Clan.Clear();
            clanTableAdapter1.FillByName(dataSet.Clan, "%" + search + "%");

            if (!dataSet.Clan.Columns.Contains("prikaz"))
                dataSet.Clan.Columns.Add("prikaz", typeof(string), "ime + ' ' + priimek + ' | ' + uporabniskoIme");

            lstMembers.DataSource = dataSet.Clan;
            lstMembers.DisplayMember = "prikaz";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadMembers(txtSearch.Text);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstMembers.SelectedItem == null)
                {
                    MessageBox.Show("Izberi člana.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var row = (SistemVodenjaKnjizniceDataSet.ClanRow)((System.Data.DataRowView)lstMembers.SelectedItem).Row;
                SelectedMemberId = row.clanID;

                SqlConnection conn = new SqlConnection(Properties.Settings.Default.SistemVodenjaKnjizniceConnectionString);
                SqlCommand cmd = new SqlCommand("proc_NovaIzposoja", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@clanID", SelectedMemberId);
                cmd.Parameters.AddWithValue("@zaposleniID", Session.CurrentUser.UserID);
                cmd.Parameters.AddWithValue("@knjigaID", bookId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Logger.Log("Borrow created for member: " + SelectedMemberId + " book: " + bookId);
                    MessageBox.Show("Izposoja uspešna!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                finally
                {
                    conn.Close();
                }
            }
            catch (SqlException ex) when (ex.Message.Contains("ni na zalogi"))
            {
                Logger.Error("Borrow stock error: " + ex.Message);
                MessageBox.Show("Knjiga ni na zalogi.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Logger.Error("Create borrow error: " + ex.Message);
                MessageBox.Show("Napaka pri izposoji: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}