using SistemVodenjaKnjiznice.Classes;
using SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters;
using System;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    public partial class CatalogUserControl : UserControl
    {
        private int selectedAuthorId;
        private int selectedPublisherId;
        private int selectedGenreId;

        public CatalogUserControl()
        {
            InitializeComponent();
        }

        private void CatalogUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                LoadAuthors();
                LoadPublishers();
                LoadGenres();
                Logger.Log("CatalogUserControl load success");
            }
            catch (Exception ex)
            {
                Logger.Error("CatalogUserControl load error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ReloadData()
        {
            try
            {
                LoadAuthors();
                LoadPublishers();
                LoadGenres();
                Logger.Log("CatalogUserControl reload success");
            }
            catch (Exception ex)
            {
                Logger.Error("CatalogUserControl reload error: " + ex.Message);
                MessageBox.Show("Napaka pri nalaganju podatkov.\nPoskusi znova.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAuthors()
        {
            avtorTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Avtor);
        }

        private void LoadPublishers()
        {
            zalozbaTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Zalozba);
        }

        private void LoadGenres()
        {
            zanrTableAdapter.Fill(sistemVodenjaKnjizniceDataSet.Zanr);
        }

        private void dgvAuthors_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvAuthors.CurrentRow == null) return;
                selectedAuthorId = Convert.ToInt32(dgvAuthors.CurrentRow.Cells["avtorID"].Value);
                txtAuthorFirstName.Text = dgvAuthors.CurrentRow.Cells["ime"].Value?.ToString() ?? "";
                txtAuthorLastName.Text = dgvAuthors.CurrentRow.Cells["priimek"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                Logger.Error("Author select error: " + ex.Message);
            }
        }

        private void dgvPublishers_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvPublishers.CurrentRow == null) return;
                selectedPublisherId = Convert.ToInt32(dgvPublishers.CurrentRow.Cells["zalozbaID"].Value);
                txtPublisherName.Text = dgvPublishers.CurrentRow.Cells["naziv"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                Logger.Error("Publisher select error: " + ex.Message);
            }
        }

        private void dgvGenres_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvGenres.CurrentRow == null) return;
                selectedGenreId = Convert.ToInt32(dgvGenres.CurrentRow.Cells["zanrID"].Value);
                txtGenreName.Text = dgvGenres.CurrentRow.Cells["nazivDataGridViewTextBoxColumn1"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                Logger.Error("Genre select error: " + ex.Message);
            }
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAuthorFirstName.Text) || string.IsNullOrWhiteSpace(txtAuthorLastName.Text))
                {
                    MessageBox.Show("Vnesi ime in priimek avtorja.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                avtorTableAdapter.Insert(txtAuthorFirstName.Text, txtAuthorLastName.Text);
                LoadAuthors();
                txtAuthorFirstName.Text = "";
                txtAuthorLastName.Text = "";
                Logger.Log("Author added");
            }
            catch (Exception ex)
            {
                Logger.Error("Add author error: " + ex.Message);
                MessageBox.Show("Napaka pri dodajanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAuthorFirstName.Text) || string.IsNullOrWhiteSpace(txtAuthorLastName.Text))
                {
                    MessageBox.Show("Vnesi ime in priimek avtorja.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                avtorTableAdapter.UpdateById(txtAuthorFirstName.Text, txtAuthorLastName.Text, selectedAuthorId);
                LoadAuthors();
                Logger.Log("Author updated: " + selectedAuthorId);
            }
            catch (Exception ex)
            {
                Logger.Error("Update author error: " + ex.Message);
                MessageBox.Show("Napaka pri urejanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Odstrani tega avtorja?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                avtorTableAdapter.DeleteById(selectedAuthorId);
                selectedAuthorId = 0;
                txtAuthorFirstName.Text = "";
                txtAuthorLastName.Text = "";
                LoadAuthors();
                Logger.Log("Author deleted: " + selectedAuthorId);
            }
            catch (Exception ex)
            {
                Logger.Error("Delete author error: " + ex.Message);
                MessageBox.Show("Napaka pri brisanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddPublisher_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPublisherName.Text))
                {
                    MessageBox.Show("Vnesi naziv založbe.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                zalozbaTableAdapter.Insert(txtPublisherName.Text);
                LoadPublishers();
                txtPublisherName.Text = "";
                Logger.Log("Publisher added");
            }
            catch (Exception ex)
            {
                Logger.Error("Add publisher error: " + ex.Message);
                MessageBox.Show("Napaka pri dodajanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdatePublisher_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPublisherName.Text))
                {
                    MessageBox.Show("Vnesi naziv založbe.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                zalozbaTableAdapter.UpdateById(txtPublisherName.Text, selectedPublisherId);
                LoadPublishers();
                Logger.Log("Publisher updated: " + selectedPublisherId);
            }
            catch (Exception ex)
            {
                Logger.Error("Update publisher error: " + ex.Message);
                MessageBox.Show("Napaka pri urejanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeletePublisher_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Odstrani to založbo?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                zalozbaTableAdapter.DeleteById(selectedPublisherId);
                selectedPublisherId = 0;
                txtPublisherName.Text = "";
                LoadPublishers();
                Logger.Log("Publisher deleted: " + selectedPublisherId);
            }
            catch (Exception ex)
            {
                Logger.Error("Delete publisher error: " + ex.Message);
                MessageBox.Show("Napaka pri brisanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddGenre_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtGenreName.Text))
                {
                    MessageBox.Show("Vnesi naziv žanra.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                zanrTableAdapter.Insert(txtGenreName.Text);
                LoadGenres();
                txtGenreName.Text = "";
                Logger.Log("Genre added");
            }
            catch (Exception ex)
            {
                Logger.Error("Add genre error: " + ex.Message);
                MessageBox.Show("Napaka pri dodajanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateGenre_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtGenreName.Text))
                {
                    MessageBox.Show("Vnesi naziv žanra.", "Opozorilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                zanrTableAdapter.UpdateById(txtGenreName.Text, selectedGenreId);
                LoadGenres();
                Logger.Log("Genre updated: " + selectedGenreId);
            }
            catch (Exception ex)
            {
                Logger.Error("Update genre error: " + ex.Message);
                MessageBox.Show("Napaka pri urejanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteGenre_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Odstrani ta žanr?", "Potrdi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                zanrTableAdapter.DeleteById(selectedGenreId);
                selectedGenreId = 0;
                txtGenreName.Text = "";
                LoadGenres();
                Logger.Log("Genre deleted: " + selectedGenreId);
            }
            catch (Exception ex)
            {
                Logger.Error("Delete genre error: " + ex.Message);
                MessageBox.Show("Napaka pri brisanju: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}