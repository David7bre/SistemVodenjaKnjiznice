namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    partial class BooksUserControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.knjigaIDLabel = new System.Windows.Forms.Label();
            this.zalozbaIDLabel = new System.Windows.Forms.Label();
            this.naslovLabel = new System.Windows.Forms.Label();
            this.iSBNLabel = new System.Windows.Forms.Label();
            this.letoIzdajeLabel = new System.Windows.Forms.Label();
            this.zalogaLabel = new System.Windows.Forms.Label();
            this.lokacijaPoliceLabel = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblSearchNaslov = new System.Windows.Forms.Label();
            this.txtSearchNaslov = new System.Windows.Forms.TextBox();
            this.lblSearchAvtor = new System.Windows.Forms.Label();
            this.txtSearchAvtor = new System.Windows.Forms.TextBox();
            this.lblSearchZalozba = new System.Windows.Forms.Label();
            this.txtSearchZalozba = new System.Windows.Forms.TextBox();
            this.lblSearchZanr = new System.Windows.Forms.Label();
            this.txtSearchZanr = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.separator = new System.Windows.Forms.Label();
            this.btnAddGenre = new System.Windows.Forms.Button();
            this.btnDeleteGenre = new System.Windows.Forms.Button();
            this.zanrComboBox = new System.Windows.Forms.ComboBox();
            this.polnoImeComboBox = new System.Windows.Forms.ComboBox();
            this.btnAddAuthor = new System.Windows.Forms.Button();
            this.btnDeleteAuthor = new System.Windows.Forms.Button();
            this.lstGenres = new System.Windows.Forms.ListBox();
            this.lstAuthors = new System.Windows.Forms.ListBox();
            this.knjigaBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.knjigaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sistemVodenjaKnjizniceDataSet = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSet();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.knjigaBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBookDetails = new System.Windows.Forms.Panel();
            this.knjigaIDTextBox = new System.Windows.Forms.TextBox();
            this.zalozbaIDComboBox = new System.Windows.Forms.ComboBox();
            this.zalozbaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.naslovTextBox = new System.Windows.Forms.TextBox();
            this.iSBNTextBox = new System.Windows.Forms.TextBox();
            this.letoIzdajeTextBox = new System.Windows.Forms.TextBox();
            this.zalogaTextBox = new System.Windows.Forms.TextBox();
            this.lokacijaPoliceTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblGenres = new System.Windows.Forms.Label();
            this.lblAuthors = new System.Windows.Forms.Label();
            this.zanrBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pogled_AvtorjiKnjigBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.avtorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.knjigaTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.KnjigaTableAdapter();
            this.tableAdapterManager = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.TableAdapterManager();
            this.avtorTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.AvtorTableAdapter();
            this.zalozbaTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ZalozbaTableAdapter();
            this.knjigaAvtorTableAdapter1 = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.KnjigaAvtorTableAdapter();
            this.pogled_AvtorjiKnjigTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.pogled_AvtorjiKnjigTableAdapter();
            this.zanrTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ZanrTableAdapter();
            this.knjigaZanrTableAdapter1 = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.KnjigaZanrTableAdapter();
            this.izposojaTableAdapter1 = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.IzposojaTableAdapter();
            this.rezervacijaTableAdapter1 = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.RezervacijaTableAdapter();
            this.btnRezervation = new System.Windows.Forms.Button();
            this.lblRezervation = new System.Windows.Forms.Label();
            this.lblBorrow = new System.Windows.Forms.Label();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.knjigaBindingNavigator)).BeginInit();
            this.knjigaBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.knjigaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.pnlBookDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.zalozbaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zanrBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pogled_AvtorjiKnjigBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.avtorBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // knjigaIDLabel
            // 
            this.knjigaIDLabel.AutoSize = true;
            this.knjigaIDLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.knjigaIDLabel.Location = new System.Drawing.Point(15, 17);
            this.knjigaIDLabel.Name = "knjigaIDLabel";
            this.knjigaIDLabel.Size = new System.Drawing.Size(56, 15);
            this.knjigaIDLabel.TabIndex = 0;
            this.knjigaIDLabel.Text = "knjiga ID:";
            // 
            // zalozbaIDLabel
            // 
            this.zalozbaIDLabel.AutoSize = true;
            this.zalozbaIDLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.zalozbaIDLabel.Location = new System.Drawing.Point(15, 45);
            this.zalozbaIDLabel.Name = "zalozbaIDLabel";
            this.zalozbaIDLabel.Size = new System.Drawing.Size(49, 15);
            this.zalozbaIDLabel.TabIndex = 2;
            this.zalozbaIDLabel.Text = "zalozba:";
            // 
            // naslovLabel
            // 
            this.naslovLabel.AutoSize = true;
            this.naslovLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.naslovLabel.Location = new System.Drawing.Point(15, 73);
            this.naslovLabel.Name = "naslovLabel";
            this.naslovLabel.Size = new System.Drawing.Size(44, 15);
            this.naslovLabel.TabIndex = 4;
            this.naslovLabel.Text = "naslov:";
            // 
            // iSBNLabel
            // 
            this.iSBNLabel.AutoSize = true;
            this.iSBNLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.iSBNLabel.Location = new System.Drawing.Point(15, 101);
            this.iSBNLabel.Name = "iSBNLabel";
            this.iSBNLabel.Size = new System.Drawing.Size(35, 15);
            this.iSBNLabel.TabIndex = 6;
            this.iSBNLabel.Text = "ISBN:";
            // 
            // letoIzdajeLabel
            // 
            this.letoIzdajeLabel.AutoSize = true;
            this.letoIzdajeLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.letoIzdajeLabel.Location = new System.Drawing.Point(15, 129);
            this.letoIzdajeLabel.Name = "letoIzdajeLabel";
            this.letoIzdajeLabel.Size = new System.Drawing.Size(63, 15);
            this.letoIzdajeLabel.TabIndex = 8;
            this.letoIzdajeLabel.Text = "leto Izdaje:";
            // 
            // zalogaLabel
            // 
            this.zalogaLabel.AutoSize = true;
            this.zalogaLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.zalogaLabel.Location = new System.Drawing.Point(15, 157);
            this.zalogaLabel.Name = "zalogaLabel";
            this.zalogaLabel.Size = new System.Drawing.Size(44, 15);
            this.zalogaLabel.TabIndex = 10;
            this.zalogaLabel.Text = "zaloga:";
            // 
            // lokacijaPoliceLabel
            // 
            this.lokacijaPoliceLabel.AutoSize = true;
            this.lokacijaPoliceLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lokacijaPoliceLabel.Location = new System.Drawing.Point(15, 185);
            this.lokacijaPoliceLabel.Name = "lokacijaPoliceLabel";
            this.lokacijaPoliceLabel.Size = new System.Drawing.Size(85, 15);
            this.lokacijaPoliceLabel.TabIndex = 12;
            this.lokacijaPoliceLabel.Text = "lokacija Police:";
            // 
            // pnlSearch
            // 
            this.pnlSearch.Controls.Add(this.lblSearchNaslov);
            this.pnlSearch.Controls.Add(this.txtSearchNaslov);
            this.pnlSearch.Controls.Add(this.lblSearchAvtor);
            this.pnlSearch.Controls.Add(this.txtSearchAvtor);
            this.pnlSearch.Controls.Add(this.lblSearchZalozba);
            this.pnlSearch.Controls.Add(this.txtSearchZalozba);
            this.pnlSearch.Controls.Add(this.lblSearchZanr);
            this.pnlSearch.Controls.Add(this.txtSearchZanr);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.btnClear);
            this.pnlSearch.Location = new System.Drawing.Point(8, 31);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(1044, 41);
            this.pnlSearch.TabIndex = 20;
            // 
            // lblSearchNaslov
            // 
            this.lblSearchNaslov.AutoSize = true;
            this.lblSearchNaslov.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchNaslov.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblSearchNaslov.Location = new System.Drawing.Point(0, 11);
            this.lblSearchNaslov.Name = "lblSearchNaslov";
            this.lblSearchNaslov.Size = new System.Drawing.Size(46, 15);
            this.lblSearchNaslov.TabIndex = 0;
            this.lblSearchNaslov.Text = "Naslov:";
            // 
            // txtSearchNaslov
            // 
            this.txtSearchNaslov.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchNaslov.Location = new System.Drawing.Point(54, 8);
            this.txtSearchNaslov.Name = "txtSearchNaslov";
            this.txtSearchNaslov.Size = new System.Drawing.Size(175, 23);
            this.txtSearchNaslov.TabIndex = 1;
            this.txtSearchNaslov.TextChanged += new System.EventHandler(this.Search_Changed);
            // 
            // lblSearchAvtor
            // 
            this.lblSearchAvtor.AutoSize = true;
            this.lblSearchAvtor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchAvtor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblSearchAvtor.Location = new System.Drawing.Point(238, 11);
            this.lblSearchAvtor.Name = "lblSearchAvtor";
            this.lblSearchAvtor.Size = new System.Drawing.Size(39, 15);
            this.lblSearchAvtor.TabIndex = 2;
            this.lblSearchAvtor.Text = "Avtor:";
            // 
            // txtSearchAvtor
            // 
            this.txtSearchAvtor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchAvtor.Location = new System.Drawing.Point(282, 8);
            this.txtSearchAvtor.Name = "txtSearchAvtor";
            this.txtSearchAvtor.Size = new System.Drawing.Size(155, 23);
            this.txtSearchAvtor.TabIndex = 3;
            this.txtSearchAvtor.TextChanged += new System.EventHandler(this.Search_Changed);
            // 
            // lblSearchZalozba
            // 
            this.lblSearchZalozba.AutoSize = true;
            this.lblSearchZalozba.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchZalozba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblSearchZalozba.Location = new System.Drawing.Point(446, 11);
            this.lblSearchZalozba.Name = "lblSearchZalozba";
            this.lblSearchZalozba.Size = new System.Drawing.Size(51, 15);
            this.lblSearchZalozba.TabIndex = 4;
            this.lblSearchZalozba.Text = "Založba:";
            // 
            // txtSearchZalozba
            // 
            this.txtSearchZalozba.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchZalozba.Location = new System.Drawing.Point(505, 8);
            this.txtSearchZalozba.Name = "txtSearchZalozba";
            this.txtSearchZalozba.Size = new System.Drawing.Size(155, 23);
            this.txtSearchZalozba.TabIndex = 5;
            this.txtSearchZalozba.TextChanged += new System.EventHandler(this.Search_Changed);
            // 
            // lblSearchZanr
            // 
            this.lblSearchZanr.AutoSize = true;
            this.lblSearchZanr.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchZanr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblSearchZanr.Location = new System.Drawing.Point(669, 11);
            this.lblSearchZanr.Name = "lblSearchZanr";
            this.lblSearchZanr.Size = new System.Drawing.Size(34, 15);
            this.lblSearchZanr.TabIndex = 6;
            this.lblSearchZanr.Text = "Žanr:";
            // 
            // txtSearchZanr
            // 
            this.txtSearchZanr.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchZanr.Location = new System.Drawing.Point(708, 8);
            this.txtSearchZanr.Name = "txtSearchZanr";
            this.txtSearchZanr.Size = new System.Drawing.Size(155, 23);
            this.txtSearchZanr.TabIndex = 7;
            this.txtSearchZanr.TextChanged += new System.EventHandler(this.Search_Changed);
            // 
            // btnSearch
            // 
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSearch.Location = new System.Drawing.Point(872, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(70, 23);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Išči";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.Search_Changed);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClear.Location = new System.Drawing.Point(950, 8);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(70, 23);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Počisti";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // separator
            // 
            this.separator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.separator.Location = new System.Drawing.Point(8, 318);
            this.separator.Name = "separator";
            this.separator.Size = new System.Drawing.Size(1044, 2);
            this.separator.TabIndex = 19;
            // 
            // btnAddGenre
            // 
            this.btnAddGenre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnAddGenre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddGenre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddGenre.Location = new System.Drawing.Point(670, 518);
            this.btnAddGenre.Name = "btnAddGenre";
            this.btnAddGenre.Size = new System.Drawing.Size(65, 23);
            this.btnAddGenre.TabIndex = 15;
            this.btnAddGenre.Text = "Dodaj";
            this.btnAddGenre.UseVisualStyleBackColor = true;
            this.btnAddGenre.Click += new System.EventHandler(this.btnAddGenre_Click);
            // 
            // btnDeleteGenre
            // 
            this.btnDeleteGenre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnDeleteGenre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteGenre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDeleteGenre.Location = new System.Drawing.Point(745, 518);
            this.btnDeleteGenre.Name = "btnDeleteGenre";
            this.btnDeleteGenre.Size = new System.Drawing.Size(55, 23);
            this.btnDeleteGenre.TabIndex = 14;
            this.btnDeleteGenre.Text = "Briši";
            this.btnDeleteGenre.UseVisualStyleBackColor = true;
            this.btnDeleteGenre.Click += new System.EventHandler(this.btnDeleteGenre_Click);
            // 
            // zanrComboBox
            // 
            this.zanrComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.zanrComboBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.zanrComboBox.FormattingEnabled = true;
            this.zanrComboBox.Location = new System.Drawing.Point(420, 518);
            this.zanrComboBox.Name = "zanrComboBox";
            this.zanrComboBox.Size = new System.Drawing.Size(240, 23);
            this.zanrComboBox.TabIndex = 13;
            // 
            // polnoImeComboBox
            // 
            this.polnoImeComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.polnoImeComboBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.polnoImeComboBox.FormattingEnabled = true;
            this.polnoImeComboBox.Location = new System.Drawing.Point(8, 518);
            this.polnoImeComboBox.Name = "polnoImeComboBox";
            this.polnoImeComboBox.Size = new System.Drawing.Size(240, 23);
            this.polnoImeComboBox.TabIndex = 12;
            // 
            // btnAddAuthor
            // 
            this.btnAddAuthor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnAddAuthor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAuthor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddAuthor.Location = new System.Drawing.Point(258, 518);
            this.btnAddAuthor.Name = "btnAddAuthor";
            this.btnAddAuthor.Size = new System.Drawing.Size(65, 23);
            this.btnAddAuthor.TabIndex = 11;
            this.btnAddAuthor.Text = "Dodaj";
            this.btnAddAuthor.UseVisualStyleBackColor = true;
            this.btnAddAuthor.Click += new System.EventHandler(this.btnAddAuthor_Click);
            // 
            // btnDeleteAuthor
            // 
            this.btnDeleteAuthor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnDeleteAuthor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAuthor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDeleteAuthor.Location = new System.Drawing.Point(333, 518);
            this.btnDeleteAuthor.Name = "btnDeleteAuthor";
            this.btnDeleteAuthor.Size = new System.Drawing.Size(55, 23);
            this.btnDeleteAuthor.TabIndex = 10;
            this.btnDeleteAuthor.Text = "Briši";
            this.btnDeleteAuthor.UseVisualStyleBackColor = true;
            this.btnDeleteAuthor.Click += new System.EventHandler(this.btnDeleteAuthor_Click);
            // 
            // lstGenres
            // 
            this.lstGenres.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstGenres.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstGenres.FormattingEnabled = true;
            this.lstGenres.ItemHeight = 15;
            this.lstGenres.Location = new System.Drawing.Point(420, 348);
            this.lstGenres.Name = "lstGenres";
            this.lstGenres.Size = new System.Drawing.Size(380, 152);
            this.lstGenres.TabIndex = 9;
            // 
            // lstAuthors
            // 
            this.lstAuthors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstAuthors.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstAuthors.FormattingEnabled = true;
            this.lstAuthors.ItemHeight = 15;
            this.lstAuthors.Location = new System.Drawing.Point(8, 348);
            this.lstAuthors.Name = "lstAuthors";
            this.lstAuthors.Size = new System.Drawing.Size(380, 152);
            this.lstAuthors.TabIndex = 8;
            // 
            // knjigaBindingNavigator
            // 
            this.knjigaBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.knjigaBindingNavigator.BindingSource = this.knjigaBindingSource;
            this.knjigaBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.knjigaBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.knjigaBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.knjigaBindingNavigatorSaveItem});
            this.knjigaBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.knjigaBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.knjigaBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.knjigaBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.knjigaBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.knjigaBindingNavigator.Name = "knjigaBindingNavigator";
            this.knjigaBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.knjigaBindingNavigator.Size = new System.Drawing.Size(1060, 25);
            this.knjigaBindingNavigator.TabIndex = 1;
            this.knjigaBindingNavigator.TabStop = true;
            this.knjigaBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(42, 22);
            this.bindingNavigatorAddNewItem.Text = "Dodaj";
            this.bindingNavigatorAddNewItem.Click += new System.EventHandler(this.bindingNavigatorAddNewItem_Click);
            // 
            // knjigaBindingSource
            // 
            this.knjigaBindingSource.DataMember = "Knjiga";
            this.knjigaBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // sistemVodenjaKnjizniceDataSet
            // 
            this.sistemVodenjaKnjizniceDataSet.DataSetName = "SistemVodenjaKnjizniceDataSet";
            this.sistemVodenjaKnjizniceDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(35, 22);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(41, 22);
            this.bindingNavigatorDeleteItem.Text = "Izbriši";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "|<";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "<";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = ">";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = ">|";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // knjigaBindingNavigatorSaveItem
            // 
            this.knjigaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.knjigaBindingNavigatorSaveItem.Name = "knjigaBindingNavigatorSaveItem";
            this.knjigaBindingNavigatorSaveItem.Size = new System.Drawing.Size(44, 22);
            this.knjigaBindingNavigatorSaveItem.Text = "Shrani";
            this.knjigaBindingNavigatorSaveItem.Click += new System.EventHandler(this.knjigaBindingNavigatorSaveItem_Click);
            // 
            // dgvBooks
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.dgvBooks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBooks.AutoGenerateColumns = false;
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.dgvBooks.DataSource = this.knjigaBindingSource;
            this.dgvBooks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvBooks.Location = new System.Drawing.Point(8, 91);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.RowHeadersVisible = false;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(620, 217);
            this.dgvBooks.TabIndex = 7;
            this.dgvBooks.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvBooks_DataError);
            this.dgvBooks.SelectionChanged += new System.EventHandler(this.knjigaDataGridView_SelectionChanged);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "knjigaID";
            this.dataGridViewTextBoxColumn1.HeaderText = "knjigaID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "zalozbaID";
            this.dataGridViewTextBoxColumn2.HeaderText = "zalozbaID";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Visible = false;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "ISBN";
            this.dataGridViewTextBoxColumn4.HeaderText = "ISBN";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "naslov";
            this.dataGridViewTextBoxColumn3.HeaderText = "naslov";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "lokacijaPolice";
            this.dataGridViewTextBoxColumn7.HeaderText = "lokacijaPolice";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "letoIzdaje";
            this.dataGridViewTextBoxColumn5.HeaderText = "letoIzdaje";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "zaloga";
            this.dataGridViewTextBoxColumn6.HeaderText = "zaloga";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // pnlBookDetails
            // 
            this.pnlBookDetails.Controls.Add(this.knjigaIDLabel);
            this.pnlBookDetails.Controls.Add(this.knjigaIDTextBox);
            this.pnlBookDetails.Controls.Add(this.zalozbaIDLabel);
            this.pnlBookDetails.Controls.Add(this.zalozbaIDComboBox);
            this.pnlBookDetails.Controls.Add(this.naslovLabel);
            this.pnlBookDetails.Controls.Add(this.naslovTextBox);
            this.pnlBookDetails.Controls.Add(this.iSBNLabel);
            this.pnlBookDetails.Controls.Add(this.iSBNTextBox);
            this.pnlBookDetails.Controls.Add(this.letoIzdajeLabel);
            this.pnlBookDetails.Controls.Add(this.letoIzdajeTextBox);
            this.pnlBookDetails.Controls.Add(this.zalogaLabel);
            this.pnlBookDetails.Controls.Add(this.zalogaTextBox);
            this.pnlBookDetails.Controls.Add(this.lokacijaPoliceLabel);
            this.pnlBookDetails.Controls.Add(this.lokacijaPoliceTextBox);
            this.pnlBookDetails.Location = new System.Drawing.Point(640, 91);
            this.pnlBookDetails.Name = "pnlBookDetails";
            this.pnlBookDetails.Size = new System.Drawing.Size(412, 217);
            this.pnlBookDetails.TabIndex = 7;
            // 
            // knjigaIDTextBox
            // 
            this.knjigaIDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.knjigaBindingSource, "knjigaID", true));
            this.knjigaIDTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.knjigaIDTextBox.Location = new System.Drawing.Point(107, 14);
            this.knjigaIDTextBox.Name = "knjigaIDTextBox";
            this.knjigaIDTextBox.ReadOnly = true;
            this.knjigaIDTextBox.Size = new System.Drawing.Size(281, 23);
            this.knjigaIDTextBox.TabIndex = 1;
            // 
            // zalozbaIDComboBox
            // 
            this.zalozbaIDComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.knjigaBindingSource, "zalozbaID", true));
            this.zalozbaIDComboBox.DataSource = this.zalozbaBindingSource;
            this.zalozbaIDComboBox.DisplayMember = "naziv";
            this.zalozbaIDComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.zalozbaIDComboBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.zalozbaIDComboBox.FormattingEnabled = true;
            this.zalozbaIDComboBox.Location = new System.Drawing.Point(107, 42);
            this.zalozbaIDComboBox.Name = "zalozbaIDComboBox";
            this.zalozbaIDComboBox.Size = new System.Drawing.Size(281, 23);
            this.zalozbaIDComboBox.TabIndex = 3;
            this.zalozbaIDComboBox.ValueMember = "zalozbaID";
            // 
            // zalozbaBindingSource
            // 
            this.zalozbaBindingSource.DataMember = "Zalozba";
            this.zalozbaBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // naslovTextBox
            // 
            this.naslovTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.knjigaBindingSource, "naslov", true));
            this.naslovTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.naslovTextBox.Location = new System.Drawing.Point(107, 70);
            this.naslovTextBox.Name = "naslovTextBox";
            this.naslovTextBox.Size = new System.Drawing.Size(281, 23);
            this.naslovTextBox.TabIndex = 5;
            // 
            // iSBNTextBox
            // 
            this.iSBNTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.knjigaBindingSource, "ISBN", true));
            this.iSBNTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.iSBNTextBox.Location = new System.Drawing.Point(107, 98);
            this.iSBNTextBox.Name = "iSBNTextBox";
            this.iSBNTextBox.Size = new System.Drawing.Size(281, 23);
            this.iSBNTextBox.TabIndex = 7;
            // 
            // letoIzdajeTextBox
            // 
            this.letoIzdajeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.knjigaBindingSource, "letoIzdaje", true));
            this.letoIzdajeTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.letoIzdajeTextBox.Location = new System.Drawing.Point(107, 126);
            this.letoIzdajeTextBox.Name = "letoIzdajeTextBox";
            this.letoIzdajeTextBox.Size = new System.Drawing.Size(281, 23);
            this.letoIzdajeTextBox.TabIndex = 9;
            this.letoIzdajeTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOnlyNumbers_KeyPress);
            // 
            // zalogaTextBox
            // 
            this.zalogaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.knjigaBindingSource, "zaloga", true));
            this.zalogaTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.zalogaTextBox.Location = new System.Drawing.Point(107, 154);
            this.zalogaTextBox.Name = "zalogaTextBox";
            this.zalogaTextBox.Size = new System.Drawing.Size(281, 23);
            this.zalogaTextBox.TabIndex = 11;
            this.zalogaTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOnlyNumbers_KeyPress);
            // 
            // lokacijaPoliceTextBox
            // 
            this.lokacijaPoliceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.knjigaBindingSource, "lokacijaPolice", true));
            this.lokacijaPoliceTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lokacijaPoliceTextBox.Location = new System.Drawing.Point(107, 182);
            this.lokacijaPoliceTextBox.Name = "lokacijaPoliceTextBox";
            this.lokacijaPoliceTextBox.Size = new System.Drawing.Size(281, 23);
            this.lokacijaPoliceTextBox.TabIndex = 13;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.label3.Location = new System.Drawing.Point(8, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "KNJIGE";
            // 
            // lblGenres
            // 
            this.lblGenres.AutoSize = true;
            this.lblGenres.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblGenres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblGenres.Location = new System.Drawing.Point(420, 328);
            this.lblGenres.Name = "lblGenres";
            this.lblGenres.Size = new System.Drawing.Size(41, 13);
            this.lblGenres.TabIndex = 5;
            this.lblGenres.Text = "ŽANRI";
            // 
            // lblAuthors
            // 
            this.lblAuthors.AutoSize = true;
            this.lblAuthors.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAuthors.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblAuthors.Location = new System.Drawing.Point(8, 328);
            this.lblAuthors.Name = "lblAuthors";
            this.lblAuthors.Size = new System.Drawing.Size(50, 13);
            this.lblAuthors.TabIndex = 4;
            this.lblAuthors.Text = "AVTORJI";
            // 
            // zanrBindingSource
            // 
            this.zanrBindingSource.DataMember = "Zanr";
            this.zanrBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // pogled_AvtorjiKnjigBindingSource
            // 
            this.pogled_AvtorjiKnjigBindingSource.DataMember = "pogled_AvtorjiKnjig";
            this.pogled_AvtorjiKnjigBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // avtorBindingSource
            // 
            this.avtorBindingSource.DataMember = "Avtor";
            this.avtorBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // knjigaTableAdapter
            // 
            this.knjigaTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AvtorTableAdapter = this.avtorTableAdapter;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ClanTableAdapter = null;
            this.tableAdapterManager.IzposojaTableAdapter = null;
            this.tableAdapterManager.KnjigaAvtorTableAdapter = null;
            this.tableAdapterManager.KnjigaTableAdapter = this.knjigaTableAdapter;
            this.tableAdapterManager.KnjigaZanrTableAdapter = null;
            this.tableAdapterManager.RezervacijaTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.ZalozbaTableAdapter = this.zalozbaTableAdapter;
            this.tableAdapterManager.ZanrTableAdapter = null;
            this.tableAdapterManager.ZaposleniTableAdapter = null;
            // 
            // avtorTableAdapter
            // 
            this.avtorTableAdapter.ClearBeforeFill = true;
            // 
            // zalozbaTableAdapter
            // 
            this.zalozbaTableAdapter.ClearBeforeFill = true;
            // 
            // knjigaAvtorTableAdapter1
            // 
            this.knjigaAvtorTableAdapter1.ClearBeforeFill = true;
            // 
            // pogled_AvtorjiKnjigTableAdapter
            // 
            this.pogled_AvtorjiKnjigTableAdapter.ClearBeforeFill = true;
            // 
            // zanrTableAdapter
            // 
            this.zanrTableAdapter.ClearBeforeFill = true;
            // 
            // knjigaZanrTableAdapter1
            // 
            this.knjigaZanrTableAdapter1.ClearBeforeFill = true;
            // 
            // izposojaTableAdapter1
            // 
            this.izposojaTableAdapter1.ClearBeforeFill = true;
            // 
            // rezervacijaTableAdapter1
            // 
            this.rezervacijaTableAdapter1.ClearBeforeFill = true;
            // 
            // btnRezervation
            // 
            this.btnRezervation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnRezervation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRezervation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRezervation.Location = new System.Drawing.Point(821, 366);
            this.btnRezervation.Name = "btnRezervation";
            this.btnRezervation.Size = new System.Drawing.Size(120, 25);
            this.btnRezervation.TabIndex = 22;
            this.btnRezervation.Text = "Rezerviraj knjigo";
            this.btnRezervation.UseVisualStyleBackColor = true;
            this.btnRezervation.Visible = false;
            this.btnRezervation.Click += new System.EventHandler(this.btnRezervacija_Click);
            // 
            // lblRezervation
            // 
            this.lblRezervation.AutoSize = true;
            this.lblRezervation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRezervation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRezervation.Location = new System.Drawing.Point(818, 348);
            this.lblRezervation.Name = "lblRezervation";
            this.lblRezervation.Size = new System.Drawing.Size(68, 15);
            this.lblRezervation.TabIndex = 21;
            this.lblRezervation.Text = "Rezervacija:";
            this.lblRezervation.Visible = false;
            // 
            // lblBorrow
            // 
            this.lblBorrow.AutoSize = true;
            this.lblBorrow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBorrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblBorrow.Location = new System.Drawing.Point(818, 348);
            this.lblBorrow.Name = "lblBorrow";
            this.lblBorrow.Size = new System.Drawing.Size(53, 15);
            this.lblBorrow.TabIndex = 23;
            this.lblBorrow.Text = "Izposoja:";
            this.lblBorrow.Visible = false;
            // 
            // btnBorrow
            // 
            this.btnBorrow.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBorrow.Location = new System.Drawing.Point(821, 366);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Size = new System.Drawing.Size(120, 25);
            this.btnBorrow.TabIndex = 24;
            this.btnBorrow.Text = "Ustvari izposojo";
            this.btnBorrow.UseVisualStyleBackColor = true;
            this.btnBorrow.Visible = false;
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            // 
            // BooksUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnBorrow);
            this.Controls.Add(this.lblBorrow);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.separator);
            this.Controls.Add(this.btnAddGenre);
            this.Controls.Add(this.btnDeleteGenre);
            this.Controls.Add(this.zanrComboBox);
            this.Controls.Add(this.polnoImeComboBox);
            this.Controls.Add(this.btnAddAuthor);
            this.Controls.Add(this.btnDeleteAuthor);
            this.Controls.Add(this.lstGenres);
            this.Controls.Add(this.lstAuthors);
            this.Controls.Add(this.knjigaBindingNavigator);
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.pnlBookDetails);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblGenres);
            this.Controls.Add(this.lblAuthors);
            this.Controls.Add(this.btnRezervation);
            this.Controls.Add(this.lblRezervation);
            this.Name = "BooksUserControl";
            this.Size = new System.Drawing.Size(1060, 554);
            this.Load += new System.EventHandler(this.BooksUserControl_Load);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.knjigaBindingNavigator)).EndInit();
            this.knjigaBindingNavigator.ResumeLayout(false);
            this.knjigaBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.knjigaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.pnlBookDetails.ResumeLayout(false);
            this.pnlBookDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.zalozbaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zanrBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pogled_AvtorjiKnjigBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.avtorBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchNaslov;
        private System.Windows.Forms.TextBox txtSearchNaslov;
        private System.Windows.Forms.Label lblSearchAvtor;
        private System.Windows.Forms.TextBox txtSearchAvtor;
        private System.Windows.Forms.Label lblSearchZalozba;
        private System.Windows.Forms.TextBox txtSearchZalozba;
        private System.Windows.Forms.Label lblSearchZanr;
        private System.Windows.Forms.TextBox txtSearchZanr;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label separator;
        private System.Windows.Forms.Button btnAddGenre;
        private System.Windows.Forms.Button btnDeleteGenre;
        private System.Windows.Forms.ComboBox zanrComboBox;
        private System.Windows.Forms.ComboBox polnoImeComboBox;
        private System.Windows.Forms.Button btnAddAuthor;
        private System.Windows.Forms.Button btnDeleteAuthor;
        private System.Windows.Forms.ListBox lstGenres;
        private System.Windows.Forms.ListBox lstAuthors;
        private System.Windows.Forms.BindingNavigator knjigaBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.BindingSource knjigaBindingSource;
        private SistemVodenjaKnjizniceDataSet sistemVodenjaKnjizniceDataSet;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton knjigaBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Panel pnlBookDetails;
        private System.Windows.Forms.TextBox knjigaIDTextBox;
        private System.Windows.Forms.ComboBox zalozbaIDComboBox;
        private System.Windows.Forms.BindingSource zalozbaBindingSource;
        private System.Windows.Forms.TextBox naslovTextBox;
        private System.Windows.Forms.TextBox iSBNTextBox;
        private System.Windows.Forms.TextBox letoIzdajeTextBox;
        private System.Windows.Forms.TextBox zalogaTextBox;
        private System.Windows.Forms.TextBox lokacijaPoliceTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblGenres;
        private System.Windows.Forms.Label lblAuthors;
        private System.Windows.Forms.BindingSource zanrBindingSource;
        private System.Windows.Forms.BindingSource pogled_AvtorjiKnjigBindingSource;
        private System.Windows.Forms.BindingSource avtorBindingSource;
        private SistemVodenjaKnjizniceDataSetTableAdapters.KnjigaTableAdapter knjigaTableAdapter;
        private SistemVodenjaKnjizniceDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private SistemVodenjaKnjizniceDataSetTableAdapters.AvtorTableAdapter avtorTableAdapter;
        private SistemVodenjaKnjizniceDataSetTableAdapters.ZalozbaTableAdapter zalozbaTableAdapter;
        private SistemVodenjaKnjizniceDataSetTableAdapters.KnjigaAvtorTableAdapter knjigaAvtorTableAdapter1;
        private SistemVodenjaKnjizniceDataSetTableAdapters.pogled_AvtorjiKnjigTableAdapter pogled_AvtorjiKnjigTableAdapter;
        private SistemVodenjaKnjizniceDataSetTableAdapters.ZanrTableAdapter zanrTableAdapter;
        private SistemVodenjaKnjizniceDataSetTableAdapters.KnjigaZanrTableAdapter knjigaZanrTableAdapter1;
        private SistemVodenjaKnjizniceDataSetTableAdapters.IzposojaTableAdapter izposojaTableAdapter1;
        private SistemVodenjaKnjizniceDataSetTableAdapters.RezervacijaTableAdapter rezervacijaTableAdapter1;
        private System.Windows.Forms.Button btnRezervation;
        private System.Windows.Forms.Label lblRezervation;
        private System.Windows.Forms.Label knjigaIDLabel;
        private System.Windows.Forms.Label zalozbaIDLabel;
        private System.Windows.Forms.Label naslovLabel;
        private System.Windows.Forms.Label iSBNLabel;
        private System.Windows.Forms.Label letoIzdajeLabel;
        private System.Windows.Forms.Label zalogaLabel;
        private System.Windows.Forms.Label lokacijaPoliceLabel;
        private System.Windows.Forms.Label lblBorrow;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    }
}