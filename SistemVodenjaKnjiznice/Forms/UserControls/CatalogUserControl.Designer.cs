namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    partial class CatalogUserControl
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
            this.sistemVodenjaKnjizniceDataSet = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSet();
            this.avtorTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.AvtorTableAdapter();
            this.zalozbaTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ZalozbaTableAdapter();
            this.zanrTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ZanrTableAdapter();
            this.avtorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.zalozbaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.zanrBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dgvAuthors = new System.Windows.Forms.DataGridView();
            this.dgvPublishers = new System.Windows.Forms.DataGridView();
            this.dgvGenres = new System.Windows.Forms.DataGridView();
            this.lblAuthors = new System.Windows.Forms.Label();
            this.lblPublishers = new System.Windows.Forms.Label();
            this.lblGenres = new System.Windows.Forms.Label();
            this.txtAuthorFirstName = new System.Windows.Forms.TextBox();
            this.txtAuthorLastName = new System.Windows.Forms.TextBox();
            this.txtPublisherName = new System.Windows.Forms.TextBox();
            this.txtGenreName = new System.Windows.Forms.TextBox();
            this.lblAuthorFirstName = new System.Windows.Forms.Label();
            this.lblAuthorLastName = new System.Windows.Forms.Label();
            this.lblPublisherName = new System.Windows.Forms.Label();
            this.lblGenreName = new System.Windows.Forms.Label();
            this.btnAddAuthor = new System.Windows.Forms.Button();
            this.btnUpdateAuthor = new System.Windows.Forms.Button();
            this.btnDeleteAuthor = new System.Windows.Forms.Button();
            this.btnAddPublisher = new System.Windows.Forms.Button();
            this.btnUpdatePublisher = new System.Windows.Forms.Button();
            this.btnDeletePublisher = new System.Windows.Forms.Button();
            this.btnAddGenre = new System.Windows.Forms.Button();
            this.btnUpdateGenre = new System.Windows.Forms.Button();
            this.btnDeleteGenre = new System.Windows.Forms.Button();
            this.avtorID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priimek = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.zalozbaID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.naziv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.zanrID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nazivDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.avtorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zalozbaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zanrBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPublishers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGenres)).BeginInit();
            this.SuspendLayout();
            // 
            // sistemVodenjaKnjizniceDataSet
            // 
            this.sistemVodenjaKnjizniceDataSet.DataSetName = "SistemVodenjaKnjizniceDataSet";
            this.sistemVodenjaKnjizniceDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // avtorTableAdapter
            // 
            this.avtorTableAdapter.ClearBeforeFill = true;
            // 
            // zalozbaTableAdapter
            // 
            this.zalozbaTableAdapter.ClearBeforeFill = true;
            // 
            // zanrTableAdapter
            // 
            this.zanrTableAdapter.ClearBeforeFill = true;
            // 
            // avtorBindingSource
            // 
            this.avtorBindingSource.DataMember = "Avtor";
            this.avtorBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // zalozbaBindingSource
            // 
            this.zalozbaBindingSource.DataMember = "Zalozba";
            this.zalozbaBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // zanrBindingSource
            // 
            this.zanrBindingSource.DataMember = "Zanr";
            this.zanrBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // dgvAuthors
            // 
            this.dgvAuthors.AllowUserToAddRows = false;
            this.dgvAuthors.AllowUserToDeleteRows = false;
            this.dgvAuthors.AutoGenerateColumns = false;
            this.dgvAuthors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuthors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.avtorID,
            this.ime,
            this.priimek});
            this.dgvAuthors.DataSource = this.avtorBindingSource;
            this.dgvAuthors.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvAuthors.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvAuthors.Location = new System.Drawing.Point(8, 28);
            this.dgvAuthors.Name = "dgvAuthors";
            this.dgvAuthors.ReadOnly = true;
            this.dgvAuthors.RowHeadersVisible = false;
            this.dgvAuthors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuthors.Size = new System.Drawing.Size(340, 380);
            this.dgvAuthors.TabIndex = 1;
            this.dgvAuthors.SelectionChanged += new System.EventHandler(this.dgvAuthors_SelectionChanged);
            // 
            // dgvPublishers
            // 
            this.dgvPublishers.AllowUserToAddRows = false;
            this.dgvPublishers.AllowUserToDeleteRows = false;
            this.dgvPublishers.AutoGenerateColumns = false;
            this.dgvPublishers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPublishers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.zalozbaID,
            this.naziv});
            this.dgvPublishers.DataSource = this.zalozbaBindingSource;
            this.dgvPublishers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvPublishers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvPublishers.Location = new System.Drawing.Point(360, 28);
            this.dgvPublishers.Name = "dgvPublishers";
            this.dgvPublishers.ReadOnly = true;
            this.dgvPublishers.RowHeadersVisible = false;
            this.dgvPublishers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPublishers.Size = new System.Drawing.Size(330, 380);
            this.dgvPublishers.TabIndex = 10;
            this.dgvPublishers.SelectionChanged += new System.EventHandler(this.dgvPublishers_SelectionChanged);
            // 
            // dgvGenres
            // 
            this.dgvGenres.AllowUserToAddRows = false;
            this.dgvGenres.AllowUserToDeleteRows = false;
            this.dgvGenres.AutoGenerateColumns = false;
            this.dgvGenres.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGenres.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.zanrID,
            this.nazivDataGridViewTextBoxColumn1});
            this.dgvGenres.DataSource = this.zanrBindingSource;
            this.dgvGenres.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvGenres.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvGenres.Location = new System.Drawing.Point(702, 28);
            this.dgvGenres.Name = "dgvGenres";
            this.dgvGenres.ReadOnly = true;
            this.dgvGenres.RowHeadersVisible = false;
            this.dgvGenres.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGenres.Size = new System.Drawing.Size(330, 380);
            this.dgvGenres.TabIndex = 17;
            this.dgvGenres.SelectionChanged += new System.EventHandler(this.dgvGenres_SelectionChanged);
            // 
            // lblAuthors
            // 
            this.lblAuthors.AutoSize = true;
            this.lblAuthors.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAuthors.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblAuthors.Location = new System.Drawing.Point(8, 8);
            this.lblAuthors.Name = "lblAuthors";
            this.lblAuthors.Size = new System.Drawing.Size(50, 13);
            this.lblAuthors.TabIndex = 0;
            this.lblAuthors.Text = "AVTORJI";
            // 
            // lblPublishers
            // 
            this.lblPublishers.AutoSize = true;
            this.lblPublishers.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPublishers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblPublishers.Location = new System.Drawing.Point(360, 8);
            this.lblPublishers.Name = "lblPublishers";
            this.lblPublishers.Size = new System.Drawing.Size(56, 13);
            this.lblPublishers.TabIndex = 9;
            this.lblPublishers.Text = "ZALOŽBE";
            // 
            // lblGenres
            // 
            this.lblGenres.AutoSize = true;
            this.lblGenres.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblGenres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblGenres.Location = new System.Drawing.Point(702, 8);
            this.lblGenres.Name = "lblGenres";
            this.lblGenres.Size = new System.Drawing.Size(41, 13);
            this.lblGenres.TabIndex = 16;
            this.lblGenres.Text = "ŽANRI";
            // 
            // txtAuthorFirstName
            // 
            this.txtAuthorFirstName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAuthorFirstName.Location = new System.Drawing.Point(60, 415);
            this.txtAuthorFirstName.Name = "txtAuthorFirstName";
            this.txtAuthorFirstName.Size = new System.Drawing.Size(130, 23);
            this.txtAuthorFirstName.TabIndex = 3;
            // 
            // txtAuthorLastName
            // 
            this.txtAuthorLastName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAuthorLastName.Location = new System.Drawing.Point(60, 444);
            this.txtAuthorLastName.Name = "txtAuthorLastName";
            this.txtAuthorLastName.Size = new System.Drawing.Size(130, 23);
            this.txtAuthorLastName.TabIndex = 5;
            // 
            // txtPublisherName
            // 
            this.txtPublisherName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPublisherName.Location = new System.Drawing.Point(412, 415);
            this.txtPublisherName.Name = "txtPublisherName";
            this.txtPublisherName.Size = new System.Drawing.Size(200, 23);
            this.txtPublisherName.TabIndex = 12;
            // 
            // txtGenreName
            // 
            this.txtGenreName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGenreName.Location = new System.Drawing.Point(754, 415);
            this.txtGenreName.Name = "txtGenreName";
            this.txtGenreName.Size = new System.Drawing.Size(200, 23);
            this.txtGenreName.TabIndex = 19;
            // 
            // lblAuthorFirstName
            // 
            this.lblAuthorFirstName.AutoSize = true;
            this.lblAuthorFirstName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAuthorFirstName.Location = new System.Drawing.Point(8, 418);
            this.lblAuthorFirstName.Name = "lblAuthorFirstName";
            this.lblAuthorFirstName.Size = new System.Drawing.Size(30, 15);
            this.lblAuthorFirstName.TabIndex = 2;
            this.lblAuthorFirstName.Text = "Ime:";
            // 
            // lblAuthorLastName
            // 
            this.lblAuthorLastName.AutoSize = true;
            this.lblAuthorLastName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAuthorLastName.Location = new System.Drawing.Point(8, 447);
            this.lblAuthorLastName.Name = "lblAuthorLastName";
            this.lblAuthorLastName.Size = new System.Drawing.Size(50, 15);
            this.lblAuthorLastName.TabIndex = 4;
            this.lblAuthorLastName.Text = "Priimek:";
            // 
            // lblPublisherName
            // 
            this.lblPublisherName.AutoSize = true;
            this.lblPublisherName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPublisherName.Location = new System.Drawing.Point(360, 418);
            this.lblPublisherName.Name = "lblPublisherName";
            this.lblPublisherName.Size = new System.Drawing.Size(39, 15);
            this.lblPublisherName.TabIndex = 11;
            this.lblPublisherName.Text = "Naziv:";
            // 
            // lblGenreName
            // 
            this.lblGenreName.AutoSize = true;
            this.lblGenreName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGenreName.Location = new System.Drawing.Point(702, 418);
            this.lblGenreName.Name = "lblGenreName";
            this.lblGenreName.Size = new System.Drawing.Size(39, 15);
            this.lblGenreName.TabIndex = 18;
            this.lblGenreName.Text = "Naziv:";
            // 
            // btnAddAuthor
            // 
            this.btnAddAuthor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnAddAuthor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAuthor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddAuthor.Location = new System.Drawing.Point(8, 477);
            this.btnAddAuthor.Name = "btnAddAuthor";
            this.btnAddAuthor.Size = new System.Drawing.Size(75, 25);
            this.btnAddAuthor.TabIndex = 6;
            this.btnAddAuthor.Text = "Dodaj";
            this.btnAddAuthor.UseVisualStyleBackColor = true;
            this.btnAddAuthor.Click += new System.EventHandler(this.btnAddAuthor_Click);
            // 
            // btnUpdateAuthor
            // 
            this.btnUpdateAuthor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnUpdateAuthor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateAuthor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUpdateAuthor.Location = new System.Drawing.Point(91, 477);
            this.btnUpdateAuthor.Name = "btnUpdateAuthor";
            this.btnUpdateAuthor.Size = new System.Drawing.Size(75, 25);
            this.btnUpdateAuthor.TabIndex = 7;
            this.btnUpdateAuthor.Text = "Uredi";
            this.btnUpdateAuthor.UseVisualStyleBackColor = true;
            this.btnUpdateAuthor.Click += new System.EventHandler(this.btnUpdateAuthor_Click);
            // 
            // btnDeleteAuthor
            // 
            this.btnDeleteAuthor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnDeleteAuthor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAuthor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDeleteAuthor.Location = new System.Drawing.Point(174, 477);
            this.btnDeleteAuthor.Name = "btnDeleteAuthor";
            this.btnDeleteAuthor.Size = new System.Drawing.Size(75, 25);
            this.btnDeleteAuthor.TabIndex = 8;
            this.btnDeleteAuthor.Text = "Briši";
            this.btnDeleteAuthor.UseVisualStyleBackColor = true;
            this.btnDeleteAuthor.Click += new System.EventHandler(this.btnDeleteAuthor_Click);
            // 
            // btnAddPublisher
            // 
            this.btnAddPublisher.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnAddPublisher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPublisher.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddPublisher.Location = new System.Drawing.Point(360, 447);
            this.btnAddPublisher.Name = "btnAddPublisher";
            this.btnAddPublisher.Size = new System.Drawing.Size(75, 25);
            this.btnAddPublisher.TabIndex = 13;
            this.btnAddPublisher.Text = "Dodaj";
            this.btnAddPublisher.UseVisualStyleBackColor = true;
            this.btnAddPublisher.Click += new System.EventHandler(this.btnAddPublisher_Click);
            // 
            // btnUpdatePublisher
            // 
            this.btnUpdatePublisher.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnUpdatePublisher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePublisher.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUpdatePublisher.Location = new System.Drawing.Point(443, 447);
            this.btnUpdatePublisher.Name = "btnUpdatePublisher";
            this.btnUpdatePublisher.Size = new System.Drawing.Size(75, 25);
            this.btnUpdatePublisher.TabIndex = 14;
            this.btnUpdatePublisher.Text = "Uredi";
            this.btnUpdatePublisher.UseVisualStyleBackColor = true;
            this.btnUpdatePublisher.Click += new System.EventHandler(this.btnUpdatePublisher_Click);
            // 
            // btnDeletePublisher
            // 
            this.btnDeletePublisher.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnDeletePublisher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePublisher.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDeletePublisher.Location = new System.Drawing.Point(526, 447);
            this.btnDeletePublisher.Name = "btnDeletePublisher";
            this.btnDeletePublisher.Size = new System.Drawing.Size(75, 25);
            this.btnDeletePublisher.TabIndex = 15;
            this.btnDeletePublisher.Text = "Briši";
            this.btnDeletePublisher.UseVisualStyleBackColor = true;
            this.btnDeletePublisher.Click += new System.EventHandler(this.btnDeletePublisher_Click);
            // 
            // btnAddGenre
            // 
            this.btnAddGenre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnAddGenre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddGenre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddGenre.Location = new System.Drawing.Point(702, 447);
            this.btnAddGenre.Name = "btnAddGenre";
            this.btnAddGenre.Size = new System.Drawing.Size(75, 25);
            this.btnAddGenre.TabIndex = 20;
            this.btnAddGenre.Text = "Dodaj";
            this.btnAddGenre.UseVisualStyleBackColor = true;
            this.btnAddGenre.Click += new System.EventHandler(this.btnAddGenre_Click);
            // 
            // btnUpdateGenre
            // 
            this.btnUpdateGenre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnUpdateGenre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateGenre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUpdateGenre.Location = new System.Drawing.Point(785, 447);
            this.btnUpdateGenre.Name = "btnUpdateGenre";
            this.btnUpdateGenre.Size = new System.Drawing.Size(75, 25);
            this.btnUpdateGenre.TabIndex = 21;
            this.btnUpdateGenre.Text = "Uredi";
            this.btnUpdateGenre.UseVisualStyleBackColor = true;
            this.btnUpdateGenre.Click += new System.EventHandler(this.btnUpdateGenre_Click);
            // 
            // btnDeleteGenre
            // 
            this.btnDeleteGenre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnDeleteGenre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteGenre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDeleteGenre.Location = new System.Drawing.Point(868, 447);
            this.btnDeleteGenre.Name = "btnDeleteGenre";
            this.btnDeleteGenre.Size = new System.Drawing.Size(75, 25);
            this.btnDeleteGenre.TabIndex = 22;
            this.btnDeleteGenre.Text = "Briši";
            this.btnDeleteGenre.UseVisualStyleBackColor = true;
            this.btnDeleteGenre.Click += new System.EventHandler(this.btnDeleteGenre_Click);
            // 
            // avtorID
            // 
            this.avtorID.DataPropertyName = "avtorID";
            this.avtorID.HeaderText = "avtorID";
            this.avtorID.Name = "avtorID";
            this.avtorID.ReadOnly = true;
            this.avtorID.Visible = false;
            // 
            // ime
            // 
            this.ime.DataPropertyName = "ime";
            this.ime.HeaderText = "ime";
            this.ime.Name = "ime";
            this.ime.ReadOnly = true;
            // 
            // priimek
            // 
            this.priimek.DataPropertyName = "priimek";
            this.priimek.HeaderText = "priimek";
            this.priimek.Name = "priimek";
            this.priimek.ReadOnly = true;
            // 
            // zalozbaID
            // 
            this.zalozbaID.DataPropertyName = "zalozbaID";
            this.zalozbaID.HeaderText = "zalozbaID";
            this.zalozbaID.Name = "zalozbaID";
            this.zalozbaID.ReadOnly = true;
            this.zalozbaID.Visible = false;
            // 
            // naziv
            // 
            this.naziv.DataPropertyName = "naziv";
            this.naziv.HeaderText = "naziv";
            this.naziv.Name = "naziv";
            this.naziv.ReadOnly = true;
            // 
            // zanrID
            // 
            this.zanrID.DataPropertyName = "zanrID";
            this.zanrID.HeaderText = "zanrID";
            this.zanrID.Name = "zanrID";
            this.zanrID.ReadOnly = true;
            this.zanrID.Visible = false;
            // 
            // nazivDataGridViewTextBoxColumn1
            // 
            this.nazivDataGridViewTextBoxColumn1.DataPropertyName = "naziv";
            this.nazivDataGridViewTextBoxColumn1.HeaderText = "naziv";
            this.nazivDataGridViewTextBoxColumn1.Name = "nazivDataGridViewTextBoxColumn1";
            this.nazivDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // CatalogUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblAuthors);
            this.Controls.Add(this.dgvAuthors);
            this.Controls.Add(this.lblAuthorFirstName);
            this.Controls.Add(this.txtAuthorFirstName);
            this.Controls.Add(this.lblAuthorLastName);
            this.Controls.Add(this.txtAuthorLastName);
            this.Controls.Add(this.btnAddAuthor);
            this.Controls.Add(this.btnUpdateAuthor);
            this.Controls.Add(this.btnDeleteAuthor);
            this.Controls.Add(this.lblPublishers);
            this.Controls.Add(this.dgvPublishers);
            this.Controls.Add(this.lblPublisherName);
            this.Controls.Add(this.txtPublisherName);
            this.Controls.Add(this.btnAddPublisher);
            this.Controls.Add(this.btnUpdatePublisher);
            this.Controls.Add(this.btnDeletePublisher);
            this.Controls.Add(this.lblGenres);
            this.Controls.Add(this.dgvGenres);
            this.Controls.Add(this.lblGenreName);
            this.Controls.Add(this.txtGenreName);
            this.Controls.Add(this.btnAddGenre);
            this.Controls.Add(this.btnUpdateGenre);
            this.Controls.Add(this.btnDeleteGenre);
            this.Name = "CatalogUserControl";
            this.Size = new System.Drawing.Size(1060, 520);
            this.Load += new System.EventHandler(this.CatalogUserControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.avtorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zalozbaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zanrBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPublishers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGenres)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SistemVodenjaKnjizniceDataSet sistemVodenjaKnjizniceDataSet;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.AvtorTableAdapter avtorTableAdapter;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ZalozbaTableAdapter zalozbaTableAdapter;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ZanrTableAdapter zanrTableAdapter;
        private System.Windows.Forms.BindingSource avtorBindingSource;
        private System.Windows.Forms.BindingSource zalozbaBindingSource;
        private System.Windows.Forms.BindingSource zanrBindingSource;
        private System.Windows.Forms.DataGridView dgvAuthors;
        private System.Windows.Forms.DataGridView dgvPublishers;
        private System.Windows.Forms.DataGridView dgvGenres;
        private System.Windows.Forms.Label lblAuthors;
        private System.Windows.Forms.Label lblPublishers;
        private System.Windows.Forms.Label lblGenres;
        private System.Windows.Forms.TextBox txtAuthorFirstName;
        private System.Windows.Forms.TextBox txtAuthorLastName;
        private System.Windows.Forms.TextBox txtPublisherName;
        private System.Windows.Forms.TextBox txtGenreName;
        private System.Windows.Forms.Label lblAuthorFirstName;
        private System.Windows.Forms.Label lblAuthorLastName;
        private System.Windows.Forms.Label lblPublisherName;
        private System.Windows.Forms.Label lblGenreName;
        private System.Windows.Forms.Button btnAddAuthor;
        private System.Windows.Forms.Button btnUpdateAuthor;
        private System.Windows.Forms.Button btnDeleteAuthor;
        private System.Windows.Forms.Button btnAddPublisher;
        private System.Windows.Forms.Button btnUpdatePublisher;
        private System.Windows.Forms.Button btnDeletePublisher;
        private System.Windows.Forms.Button btnAddGenre;
        private System.Windows.Forms.Button btnUpdateGenre;
        private System.Windows.Forms.Button btnDeleteGenre;
        private System.Windows.Forms.DataGridViewTextBoxColumn avtorID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ime;
        private System.Windows.Forms.DataGridViewTextBoxColumn priimek;
        private System.Windows.Forms.DataGridViewTextBoxColumn zalozbaID;
        private System.Windows.Forms.DataGridViewTextBoxColumn naziv;
        private System.Windows.Forms.DataGridViewTextBoxColumn zanrID;
        private System.Windows.Forms.DataGridViewTextBoxColumn nazivDataGridViewTextBoxColumn1;
    }
}