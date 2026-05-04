using SistemVodenjaKnjiznice.Classes;
using SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    public partial class RezervationUserControl : UserControl
    {
        private int selectedReservationId;
        private int selectedMemberId;

        public RezervationUserControl()
        {
            InitializeComponent();
        }

        private void RezervationUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyRolePermissions();

                if (Session.CurrentRole == Role.Librarian) clanTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Clan);
                else LoadData(Session.CurrentUser.UserID);

                Logger.Log("RezervationUserControl load success");
            }
            catch (Exception ex)
            {
                Logger.Error("RezervationUserControl load error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ReloadData()
        {
            try
            {
                if (Session.CurrentRole == Role.Librarian) clanTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Clan);
                else LoadData(Session.CurrentUser.UserID);

                Logger.Log("RezervationUserControl reload success");
            }
            catch (Exception ex)
            {
                Logger.Error("RezervationUserControl reload error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData(int clanID)
        {
            try
            {
                pogled_RezervacijeTableAdapter.FillByClanaID(sistemVodenjaKnjizniceDataSet.pogled_Rezervacije, clanID);
                Logger.Log("RezervationUserControl data load success");
            } 
            catch (Exception ex)
            {
                Logger.Error("RezervationUserControl data load error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRolePermissions()
        {
            bool isLibrarian = Session.CurrentRole == Role.Librarian;
            btnDelete.Visible = isLibrarian;
            btnConvertToBorrow.Visible = isLibrarian;
            dgvMembers.Visible = isLibrarian;
            lblMembers.Visible = isLibrarian;

            if (!isLibrarian)
            {
                lblReservations.Location = new System.Drawing.Point(8, 8);
                dgvReservations.Location = new System.Drawing.Point(8, 28);
                dgvReservations.Size = new System.Drawing.Size(1044, 460);
                btnRefresh.Location = new System.Drawing.Point(8, 498);
            }
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvMembers.CurrentRow == null) return;
                selectedMemberId = Convert.ToInt32(dgvMembers.CurrentRow.Cells["clanID"].Value);
                LoadData(selectedMemberId);
                Logger.Log("Member selected: " + selectedMemberId);
            }
            catch (Exception ex)
            {
                Logger.Error("Member select error: " + ex.Message);
            }
        }

        private void dgvReservations_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvReservations.CurrentRow == null) return;
                if (dgvReservations.CurrentRow.Cells["rezervacijaID"].Value == null) return;
                selectedReservationId = Convert.ToInt32(dgvReservations.CurrentRow.Cells["rezervacijaID"].Value);
            }
            catch (Exception ex)
            {
                Logger.Error("Reservation select error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Odstrani to rezervacijo?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                SqlConnection conn = new SqlConnection(Properties.Settings.Default.SistemVodenjaKnjizniceConnectionString);
                SqlCommand cmd = new SqlCommand("proc_BrisiRezervacijo", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@rezervacijaID", selectedReservationId);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    conn.Close();
                }

                selectedReservationId = 0;
                LoadData(selectedMemberId);
                Logger.Log("Reservation deleted: " + selectedReservationId);
            }
            catch (Exception ex)
            {
                Logger.Error("Delete reservation error: " + ex.Message);
                MessageBox.Show("Napaka pri brisanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConvertToBorrow_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Pretvori rezervacijo v izposojo?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                SqlConnection conn = new SqlConnection(Properties.Settings.Default.SistemVodenjaKnjizniceConnectionString);
                SqlCommand cmd = new SqlCommand("proc_RezervacijaVIzposojo", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@rezervacijaID", selectedReservationId);
                cmd.Parameters.AddWithValue("@zaposleniID", Session.CurrentUser.UserID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    conn.Close();
                }

                selectedReservationId = 0;
                LoadData(selectedMemberId);
                Logger.Log("Reservation converted to borrow: " + selectedReservationId);
                MessageBox.Show("Rezervacija uspešno pretvorjena v izposojo.", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.Error("Convert reservation error: " + ex.Message);
                MessageBox.Show("Napaka pri pretvorbi: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Session.CurrentRole == Role.Librarian ? selectedMemberId : Session.CurrentUser.UserID;
                LoadData(id);
                Logger.Log("Reservations refreshed");
            }
            catch (Exception ex)
            {
                Logger.Error("Refresh error: " + ex.Message);
                MessageBox.Show("Napaka pri osveževanju.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}