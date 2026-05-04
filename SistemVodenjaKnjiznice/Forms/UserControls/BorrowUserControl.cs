using SistemVodenjaKnjiznice.Classes;
using SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    public partial class BorrowUserControl : UserControl
    {
        private int selectedBorrowId;
        private string selectedBorrowStatus;
        private DateTime selectedBorrowDueDate;
        private int selectedMemberId;

        public BorrowUserControl()
        {
            InitializeComponent();
        }

        private void BorrowUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                CheckOverdue();
                ApplyRolePermissions();

                if (Session.CurrentRole == Role.Librarian)
                    clanTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Clan);
                else
                    LoadData(Session.CurrentUser.UserID);

                Logger.Log("BorrowUserControl load success");
            }
            catch (Exception ex)
            {
                Logger.Error("BorrowUserControl load error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ReloadData()
        {
            try
            {
                if (Session.CurrentRole == Role.Librarian)
                    clanTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Clan);
                else
                    LoadData(Session.CurrentUser.UserID);

                Logger.Log("BorrowUserControl reload success");
            }
            catch (Exception ex)
            {
                Logger.Error("BorrowUserControl reload error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckOverdue()
        {
            SqlConnection conn = new SqlConnection(Properties.Settings.Default.SistemVodenjaKnjizniceConnectionString);
            SqlCommand cmd = new SqlCommand("proc_PosodobiPretekle", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                Logger.Log("Overdue check completed");
            }
            catch (Exception ex)
            {
                Logger.Error("Overdue check error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LoadData(int clanID)
        {
            pogled_IzposojeTableAdapter.FillByClanaID(sistemVodenjaKnjizniceDataSet.pogled_Izposoje, clanID);
        }

        private void ApplyRolePermissions()
        {
            bool isLibrarian = Session.CurrentRole == Role.Librarian;
            btnDelete.Visible = isLibrarian;
            btnReturn.Visible = isLibrarian;
            dgvMembers.Visible = isLibrarian;
            lblMembers.Visible = isLibrarian;

            if (!isLibrarian)
            {
                lblBorrows.Location = new System.Drawing.Point(8, 8);
                dgvBorrows.Location = new System.Drawing.Point(8, 28);
                dgvBorrows.Size = new System.Drawing.Size(1044, 460);
                btnExtend.Location = new System.Drawing.Point(8, 498);
                btnRefresh.Location = new System.Drawing.Point(126, 498);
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

        private void dgvBorrows_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvBorrows.CurrentRow == null) return;
                if (dgvBorrows.CurrentRow.Cells["izpososjaID"].Value == null) return;
                selectedBorrowId = Convert.ToInt32(dgvBorrows.CurrentRow.Cells["izpososjaID"].Value);
                selectedBorrowStatus = dgvBorrows.CurrentRow.Cells["status"].Value?.ToString() ?? "";
                selectedBorrowDueDate = dgvBorrows.CurrentRow.Cells["rokVracila"].Value != null
                    ? Convert.ToDateTime(dgvBorrows.CurrentRow.Cells["rokVracila"].Value)
                    : DateTime.MinValue;
            }
            catch (Exception ex)
            {
                Logger.Error("Borrow select error: " + ex.Message);
            }
        }

        private void CallProcedure(string procedureName, string paramName, int paramValue)
        {
            SqlConnection conn = new SqlConnection(Properties.Settings.Default.SistemVodenjaKnjizniceConnectionString);
            SqlCommand cmd = new SqlCommand(procedureName, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue(paramName, paramValue);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Odstrani to izposojo?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                CallProcedure("proc_BrisiIzposojo", "@izpososjaID", selectedBorrowId);
                selectedBorrowId = 0;
                LoadData(selectedMemberId);
                Logger.Log("Borrow deleted: " + selectedBorrowId);
            }
            catch (Exception ex)
            {
                Logger.Error("Delete borrow error: " + ex.Message);
                MessageBox.Show("Napaka pri brisanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExtend_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedBorrowStatus == "Zamujeno")
                {
                    MessageBox.Show("Zamujene izposoje ni mogoče podaljšati.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (selectedBorrowStatus == "vrnjeno")
                {
                    MessageBox.Show("Izposoja je že vrnjena.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime newDueDate = DateTime.Now.AddDays(14);
                izposojaTableAdapter.UpdateRokVracila(newDueDate, selectedBorrowId);
                LoadData(Session.CurrentRole == Role.Librarian ? selectedMemberId : Session.CurrentUser.UserID);
                Logger.Log("Borrow extended: " + selectedBorrowId + " new due date: " + newDueDate);
                MessageBox.Show("Izposoja podaljšana do " + newDueDate.ToShortDateString() + ".", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.Error("Extend borrow error: " + ex.Message);
                MessageBox.Show("Napaka pri podaljšanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedBorrowStatus == "vrnjeno")
                {
                    MessageBox.Show("Izposoja je že vrnjena.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Označi izposojo kot vrnjeno?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                CallProcedure("proc_VrniIzposojo", "@izpososjaID", selectedBorrowId);
                LoadData(selectedMemberId);
                Logger.Log("Borrow returned: " + selectedBorrowId);
                MessageBox.Show("Izposoja uspešno vrnjena.", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.Error("Return borrow error: " + ex.Message);
                MessageBox.Show("Napaka pri vračilu: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Session.CurrentRole == Role.Librarian ? selectedMemberId : Session.CurrentUser.UserID;
                LoadData(id);
                Logger.Log("Borrows refreshed");
            }
            catch (Exception ex)
            {
                Logger.Error("Refresh error: " + ex.Message);
                MessageBox.Show("Napaka pri osveževanju.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}