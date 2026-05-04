using SistemVodenjaKnjiznice.Classes;
using SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters;
using System;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    public partial class UsersUserControl : UserControl
    {
        public UsersUserControl()
        {
            InitializeComponent();
        }

        private void UsersUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                clanTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Clan);
                zaposleniTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Zaposleni);

                Logger.Log("UsersUserControl load success");
            }
            catch (Exception ex)
            {
                Logger.Error("UsersUserControl load error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clanBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                clanBindingSource.EndEdit();

                if (sistemVodenjaKnjizniceDataSet.HasChanges())
                {
                    tableAdapterManager.UpdateAll(sistemVodenjaKnjizniceDataSet);
                    Logger.Log("Clan save success");
                    MessageBox.Show("Spremembe uspešno shranjene.", "Shranjeno", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Clan save error: " + ex.Message);
                MessageBox.Show("Napaka pri shranjevanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                sistemVodenjaKnjizniceDataSet.Clan.RejectChanges();
            }
        }

        private void zaposleniBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                zaposleniBindingSource.EndEdit();

                if (sistemVodenjaKnjizniceDataSet.HasChanges())
                {
                    tableAdapterManager.UpdateAll(sistemVodenjaKnjizniceDataSet);
                    Logger.Log("Zaposleni save success");
                    MessageBox.Show("Spremembe uspešno shranjene.", "Shranjeno", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Zaposleni save error: " + ex.Message);
                MessageBox.Show("Napaka pri shranjevanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                sistemVodenjaKnjizniceDataSet.Zaposleni.RejectChanges();
            }
        }

        private void dgvClan_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            Logger.Error("Clan grid error: " + e.Exception.Message);
            MessageBox.Show("Napaka pri spreminjanju vsebine: " + e.Exception.Message, "Pozor", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvZaposleni_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            Logger.Error("Zaposleni grid error: " + e.Exception.Message);
            MessageBox.Show("Napaka pri spreminjanju vsebine: " + e.Exception.Message, "Pozor", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void clanDeleteItem_Click(object sender, EventArgs e)
        {
            if (dgvClan.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvClan.CurrentRow.Cells["clanIDDataGridViewTextBoxColumn"].Value);
            string ime = dgvClan.CurrentRow.Cells["imeDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
            string priimek = dgvClan.CurrentRow.Cells["priimekDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
            Logger.Log($"Deleting clan: {id} {ime} {priimek}");
        }

        private void zaposleniDeleteItem_Click(object sender, EventArgs e)
        {
            if (dgvZaposleni.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvZaposleni.CurrentRow.Cells["zaposleniIDDataGridViewTextBoxColumn"].Value);
            string ime = dgvZaposleni.CurrentRow.Cells["imeDataGridViewTextBoxColumn1"].Value?.ToString() ?? ""; 
            string priimek = dgvZaposleni.CurrentRow.Cells["priimekDataGridViewTextBoxColumn1"].Value?.ToString() ?? ""; 
            Logger.Log($"Deleting zaposleni: {id} {ime} {priimek}");
        }

        public bool CheckUnsavedChanges()
        {
            if (sistemVodenjaKnjizniceDataSet.HasChanges())
            {
                this.Validate();
                clanBindingSource.EndEdit();
                zaposleniBindingSource.EndEdit();
                DialogResult saveResult = MessageBox.Show(
                    "Vse spremembe niso bile shranjene. Shranim?",
                    "Pozor",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Exclamation);

                if (saveResult == DialogResult.Cancel) return false;
                else if (saveResult == DialogResult.Yes)
                    tableAdapterManager.UpdateAll(sistemVodenjaKnjizniceDataSet);
            }
            return true;
        }
    }
}