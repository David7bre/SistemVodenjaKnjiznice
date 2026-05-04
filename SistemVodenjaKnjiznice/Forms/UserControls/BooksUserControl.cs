using SistemVodenjaKnjiznice.Classes;
using SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    public partial class BooksUserControl : UserControl
    {
        private int selectedBookId;
        private string SQL;

        public BooksUserControl()
        {
            InitializeComponent();
        }

        private void BooksUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                zanrTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Zanr);
                avtorTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Avtor);
                zalozbaTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Zalozba);
                knjigaTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Knjiga);

                SQL = knjigaTableAdapter.Adapter.SelectCommand.CommandText;

                ApplyRolePermissions();

                Logger.Log("BooksUserControl load success");
            }
            catch (Exception ex)
            {
                Logger.Error("BooksUserControl load error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ReloadData()
        {
            try
            {
                zanrTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Zanr);
                avtorTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Avtor);
                zalozbaTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Zalozba);
                knjigaTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Knjiga);

                Logger.Log("BooksUserControl reload success");
            }
            catch (Exception ex)
            {
                Logger.Error("BooksUserControl reload error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRolePermissions()
        {
            bool isGuest = Session.CurrentRole == Role.Guest;

            bindingNavigatorAddNewItem.Visible = !isGuest;
            bindingNavigatorDeleteItem.Visible = !isGuest;
            knjigaBindingNavigatorSaveItem.Visible = !isGuest;

            knjigaIDTextBox.ReadOnly = true;
            naslovTextBox.ReadOnly = isGuest;
            iSBNTextBox.ReadOnly = isGuest;
            letoIzdajeTextBox.ReadOnly = isGuest;
            zalogaTextBox.ReadOnly = isGuest;
            lokacijaPoliceTextBox.ReadOnly = isGuest;
            zalozbaIDComboBox.Enabled = !isGuest;

            btnAddAuthor.Visible = !isGuest;
            btnDeleteAuthor.Visible = !isGuest;
            polnoImeComboBox.Visible = !isGuest;

            btnAddGenre.Visible = !isGuest;
            btnDeleteGenre.Visible = !isGuest;
            zanrComboBox.Visible = !isGuest;

            btnRezervation.Visible = isGuest;
            lblRezervation.Visible = isGuest;

            btnBorrow.Visible = !isGuest;
            lblBorrow.Visible = !isGuest;
        }

        private void knjigaDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvBooks.CurrentRow == null) return;
                selectedBookId = Convert.ToInt32(dgvBooks.CurrentRow.Cells[0].Value);
                RefreshAuthors();
                RefreshGenres();
                Logger.Log("Book selected: " + selectedBookId);
            }
            catch (Exception ex)
            {
                Logger.Error("Book select error: " + ex.Message);
                MessageBox.Show("Napaka pri prikazu knjige.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvBooks_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            Logger.Error("Grid error: " + e.Exception.Message);
            MessageBox.Show("Napaka pri spreminjanju vsebine: " + e.Exception.Message, "Pozor", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            try {
                knjigaBindingSource.AddNew(); 
            }
            catch (Exception ex) { 
                Logger.Error("Add error: " + ex.Message); 
            }
        }

        private void knjigaBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                knjigaBindingSource.EndEdit();

                if (sistemVodenjaKnjizniceDataSet.HasChanges())
                {
                    tableAdapterManager.UpdateAll(sistemVodenjaKnjizniceDataSet);
                    Logger.Log("Save success");
                    MessageBox.Show("Spremembe uspešno shranjene.", "Shranjeno", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Logger.Log("Save success (no changes)");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Save error: " + ex.Message);
                MessageBox.Show("Napaka pri shranjevanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (sistemVodenjaKnjizniceDataSet.Knjiga.HasErrors)
                    sistemVodenjaKnjizniceDataSet.Knjiga.RejectChanges();
            }
        }

        private void RefreshAuthors()
        {
            lstAuthors.DataSource = pogled_AvtorjiKnjigTableAdapter.GetDataByBookId(selectedBookId);
            lstAuthors.DisplayMember = "PolnoIme";

            polnoImeComboBox.DataSource = pogled_AvtorjiKnjigTableAdapter.GetAvtorjiNotInKnjiga(selectedBookId);
            polnoImeComboBox.DisplayMember = "PolnoIme";
            polnoImeComboBox.ValueMember = "avtorID";
        }

        private void RefreshGenres()
        {
            lstGenres.DataSource = zanrTableAdapter.GetGenresByBookID(selectedBookId);
            lstGenres.DisplayMember = "naziv";

            zanrComboBox.DataSource = zanrTableAdapter.GetZanriNotInKnjiga(selectedBookId);
            zanrComboBox.DisplayMember = "naziv";
            zanrComboBox.ValueMember = "zanrID";
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                var knjiga = sistemVodenjaKnjizniceDataSet.Knjiga.FindByknjigaID(selectedBookId);
                if (knjiga == null || knjiga.RowState == System.Data.DataRowState.Added)
                {
                    MessageBox.Show("Najprej shrani knjigo preden dodaš avtorja/žanr.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var row = (System.Data.DataRowView)polnoImeComboBox.SelectedItem;
                int avtorId = Convert.ToInt32(row["avtorID"]);
                knjigaAvtorTableAdapter1.Insert(selectedBookId, avtorId);
                RefreshAuthors();
                Logger.Log($"Avtor {avtorId} dodan knjigi {selectedBookId}");
            }
            catch (Exception ex)
            {
                Logger.Error("Add author error: " + ex.Message);
                MessageBox.Show("Napaka pri dodajanju avtorja.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                var knjiga = sistemVodenjaKnjizniceDataSet.Knjiga.FindByknjigaID(selectedBookId);
                if (knjiga == null || knjiga.RowState == System.Data.DataRowState.Added)
                {
                    MessageBox.Show("Najprej shrani knjigo preden dodaš avtorja/žanr.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var row = (System.Data.DataRowView)lstAuthors.SelectedItem;
                int avtorId = Convert.ToInt32(row["avtorID"]);

                DialogResult result = MessageBox.Show("Odstrani tega avtorja iz knjige?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                knjigaAvtorTableAdapter1.DeleteByKnjigaIDAndAvtorID(selectedBookId, avtorId);
                RefreshAuthors();
                Logger.Log($"Avtor {avtorId} odstranjen iz knjige {selectedBookId}");
            }
            catch (Exception ex)
            {
                Logger.Error("Remove author error: " + ex.Message);
                MessageBox.Show("Napaka pri odstranjevanju avtorja.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddGenre_Click(object sender, EventArgs e)
        {
            try
            {
                var knjiga = sistemVodenjaKnjizniceDataSet.Knjiga.FindByknjigaID(selectedBookId);
                if (knjiga == null || knjiga.RowState == System.Data.DataRowState.Added)
                {
                    MessageBox.Show("Najprej shrani knjigo preden dodaš avtorja/žanr.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var row = (System.Data.DataRowView)zanrComboBox.SelectedItem;
                int zanrId = Convert.ToInt32(row["zanrID"]);
                knjigaZanrTableAdapter1.Insert(selectedBookId, zanrId);
                RefreshGenres();
                Logger.Log($"Žanr {zanrId} dodan knjigi {selectedBookId}");
            }
            catch (Exception ex)
            {
                Logger.Error("Add genre error: " + ex.Message);
                MessageBox.Show("Napaka pri dodajanju žanra.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteGenre_Click(object sender, EventArgs e)
        {
            try
            {
                var knjiga = sistemVodenjaKnjizniceDataSet.Knjiga.FindByknjigaID(selectedBookId);
                if (knjiga == null || knjiga.RowState == System.Data.DataRowState.Added)
                {
                    MessageBox.Show("Najprej shrani knjigo preden dodaš avtorja/žanr.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var row = (System.Data.DataRowView)lstGenres.SelectedItem;
                int zanrId = Convert.ToInt32(row["zanrID"]);

                DialogResult result = MessageBox.Show("Odstrani ta žanr iz knjige?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                knjigaZanrTableAdapter1.DeleteByKnjigaIDAndZanrID(selectedBookId, zanrId);
                RefreshGenres();
                Logger.Log($"Žanr {zanrId} odstranjen iz knjige {selectedBookId}");
            }
            catch (Exception ex)
            {
                Logger.Error("Remove genre error: " + ex.Message);
                MessageBox.Show("Napaka pri odstranjevanju žanra.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRezervacija_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Rezerviraj to knjigo?", "Potrdi rezervacijo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                SqlConnection conn = new SqlConnection(Properties.Settings.Default.SistemVodenjaKnjizniceConnectionString);
                SqlCommand cmd = new SqlCommand("proc_NovaRezervacija", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@clanID", Session.CurrentUser.UserID);
                cmd.Parameters.AddWithValue("@knjigaID", selectedBookId);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Logger.Log("Rezervacija za knjigo " + selectedBookId);
                    MessageBox.Show("Rezervacija uspešna!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                finally
                {
                    conn.Close();
                    ReloadData();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Rezervacija error: " + ex.Message);
                MessageBox.Show("Napaka pri rezervaciji: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Search_Changed(object sender, EventArgs e)
        {
            knjigaTableAdapter.Adapter.SelectCommand.Parameters.Clear();
            string activeSQL = SQL;
            bool hasWhere = false;

            if (!string.IsNullOrWhiteSpace(txtSearchNaslov.Text))
            {
                activeSQL += hasWhere ? " AND " : " WHERE ";
                activeSQL += " naslov LIKE @naslov ";
                knjigaTableAdapter.Adapter.SelectCommand.Parameters.AddWithValue("@naslov", "%" + txtSearchNaslov.Text + "%");
                hasWhere = true;
            }

            if (!string.IsNullOrWhiteSpace(txtSearchAvtor.Text))
            {
                activeSQL += hasWhere ? " AND " : " WHERE ";
                activeSQL += " knjigaID IN (SELECT ka.knjigaID FROM KnjigaAvtor ka JOIN Avtor a ON ka.avtorID = a.avtorID WHERE (a.ime + ' ' + a.priimek) LIKE @avtor) ";
                knjigaTableAdapter.Adapter.SelectCommand.Parameters.AddWithValue("@avtor", "%" + txtSearchAvtor.Text + "%");
                hasWhere = true;
            }

            if (!string.IsNullOrWhiteSpace(txtSearchZalozba.Text))
            {
                activeSQL += hasWhere ? " AND " : " WHERE ";
                activeSQL += " zalozbaID IN (SELECT zalozbaID FROM Zalozba WHERE naziv LIKE @zalozba) ";
                knjigaTableAdapter.Adapter.SelectCommand.Parameters.AddWithValue("@zalozba", "%" + txtSearchZalozba.Text + "%");
                hasWhere = true;
            }

            if (!string.IsNullOrWhiteSpace(txtSearchZanr.Text))
            {
                activeSQL += hasWhere ? " AND " : " WHERE ";
                activeSQL += " knjigaID IN (SELECT kz.knjigaID FROM KnjigaZanr kz JOIN Zanr z ON kz.zanrID = z.zanrID WHERE z.naziv LIKE @zanr) ";
                knjigaTableAdapter.Adapter.SelectCommand.Parameters.AddWithValue("@zanr", "%" + txtSearchZanr.Text + "%");
                hasWhere = true;
            }

            knjigaTableAdapter.Adapter.SelectCommand.CommandText = activeSQL;
            try
            {
                knjigaTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Knjiga);
                Logger.Log("Search executed");
            }
            catch (Exception ex)
            {
                Logger.Error("Search error: " + ex.Message);
                MessageBox.Show("Napaka pri iskanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearchNaslov.Text = "";
            txtSearchAvtor.Text = "";
            txtSearchZalozba.Text = "";
            txtSearchZanr.Text = "";
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            try
            {
                NewBorrowForm form = new NewBorrowForm(selectedBookId, naslovTextBox.Text);
                if (form.ShowDialog() == DialogResult.OK)
                    ReloadData();
            }
            catch (Exception ex)
            {
                Logger.Error("Open borrow form error: " + ex.Message);
                MessageBox.Show("Napaka: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool CheckUnsavedChanges()
        {
            if (sistemVodenjaKnjizniceDataSet.HasChanges())
            {
                this.Validate();
                knjigaBindingSource.EndEdit();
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

        private void txtOnlyNumbers_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}