namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    partial class RezervationUserControl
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
            this.dgvMembers = new System.Windows.Forms.DataGridView();
            this.imeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priimekDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uporabniskoImeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telefonDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.datumVpisaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gesloDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clanBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sistemVodenjaKnjizniceDataSet = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSet();
            this.dgvReservations = new System.Windows.Forms.DataGridView();
            this.rezervacijaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clanTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ClanTableAdapter();
            this.pogled_RezervacijeTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.pogled_RezervacijeTableAdapter();
            this.lblMembers = new System.Windows.Forms.Label();
            this.lblReservations = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnConvertToBorrow = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.rezervacijaID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.knjiga = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.datumRezervacije = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clanBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rezervacijaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMembers
            // 
            this.dgvMembers.AllowUserToAddRows = false;
            this.dgvMembers.AllowUserToDeleteRows = false;
            this.dgvMembers.AutoGenerateColumns = false;
            this.dgvMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMembers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.imeDataGridViewTextBoxColumn,
            this.priimekDataGridViewTextBoxColumn,
            this.uporabniskoImeDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.telefonDataGridViewTextBoxColumn,
            this.datumVpisaDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn1,
            this.clanID,
            this.gesloDataGridViewTextBoxColumn});
            this.dgvMembers.DataSource = this.clanBindingSource;
            this.dgvMembers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvMembers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvMembers.Location = new System.Drawing.Point(8, 28);
            this.dgvMembers.Name = "dgvMembers";
            this.dgvMembers.ReadOnly = true;
            this.dgvMembers.RowHeadersVisible = false;
            this.dgvMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.Size = new System.Drawing.Size(1044, 200);
            this.dgvMembers.TabIndex = 1;
            this.dgvMembers.Visible = false;
            this.dgvMembers.SelectionChanged += new System.EventHandler(this.dgvMembers_SelectionChanged);
            // 
            // imeDataGridViewTextBoxColumn
            // 
            this.imeDataGridViewTextBoxColumn.DataPropertyName = "ime";
            this.imeDataGridViewTextBoxColumn.HeaderText = "ime";
            this.imeDataGridViewTextBoxColumn.Name = "imeDataGridViewTextBoxColumn";
            this.imeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // priimekDataGridViewTextBoxColumn
            // 
            this.priimekDataGridViewTextBoxColumn.DataPropertyName = "priimek";
            this.priimekDataGridViewTextBoxColumn.HeaderText = "priimek";
            this.priimekDataGridViewTextBoxColumn.Name = "priimekDataGridViewTextBoxColumn";
            this.priimekDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // uporabniskoImeDataGridViewTextBoxColumn
            // 
            this.uporabniskoImeDataGridViewTextBoxColumn.DataPropertyName = "uporabniskoIme";
            this.uporabniskoImeDataGridViewTextBoxColumn.HeaderText = "uporabniskoIme";
            this.uporabniskoImeDataGridViewTextBoxColumn.Name = "uporabniskoImeDataGridViewTextBoxColumn";
            this.uporabniskoImeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "email";
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            this.emailDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // telefonDataGridViewTextBoxColumn
            // 
            this.telefonDataGridViewTextBoxColumn.DataPropertyName = "telefon";
            this.telefonDataGridViewTextBoxColumn.HeaderText = "telefon";
            this.telefonDataGridViewTextBoxColumn.Name = "telefonDataGridViewTextBoxColumn";
            this.telefonDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // datumVpisaDataGridViewTextBoxColumn
            // 
            this.datumVpisaDataGridViewTextBoxColumn.DataPropertyName = "datumVpisa";
            this.datumVpisaDataGridViewTextBoxColumn.HeaderText = "datumVpisa";
            this.datumVpisaDataGridViewTextBoxColumn.Name = "datumVpisaDataGridViewTextBoxColumn";
            this.datumVpisaDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // statusDataGridViewTextBoxColumn1
            // 
            this.statusDataGridViewTextBoxColumn1.DataPropertyName = "status";
            this.statusDataGridViewTextBoxColumn1.HeaderText = "status";
            this.statusDataGridViewTextBoxColumn1.Name = "statusDataGridViewTextBoxColumn1";
            this.statusDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // clanID
            // 
            this.clanID.DataPropertyName = "clanID";
            this.clanID.HeaderText = "clanID";
            this.clanID.Name = "clanID";
            this.clanID.ReadOnly = true;
            this.clanID.Visible = false;
            // 
            // gesloDataGridViewTextBoxColumn
            // 
            this.gesloDataGridViewTextBoxColumn.DataPropertyName = "geslo";
            this.gesloDataGridViewTextBoxColumn.HeaderText = "geslo";
            this.gesloDataGridViewTextBoxColumn.Name = "gesloDataGridViewTextBoxColumn";
            this.gesloDataGridViewTextBoxColumn.ReadOnly = true;
            this.gesloDataGridViewTextBoxColumn.Visible = false;
            // 
            // clanBindingSource
            // 
            this.clanBindingSource.DataMember = "Clan";
            this.clanBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // sistemVodenjaKnjizniceDataSet
            // 
            this.sistemVodenjaKnjizniceDataSet.DataSetName = "SistemVodenjaKnjizniceDataSet";
            this.sistemVodenjaKnjizniceDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dgvReservations
            // 
            this.dgvReservations.AllowUserToAddRows = false;
            this.dgvReservations.AllowUserToDeleteRows = false;
            this.dgvReservations.AutoGenerateColumns = false;
            this.dgvReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.rezervacijaID,
            this.clan,
            this.knjiga,
            this.status,
            this.datumRezervacije});
            this.dgvReservations.DataSource = this.rezervacijaBindingSource;
            this.dgvReservations.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvReservations.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvReservations.Location = new System.Drawing.Point(8, 258);
            this.dgvReservations.Name = "dgvReservations";
            this.dgvReservations.ReadOnly = true;
            this.dgvReservations.RowHeadersVisible = false;
            this.dgvReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReservations.Size = new System.Drawing.Size(1044, 240);
            this.dgvReservations.TabIndex = 3;
            this.dgvReservations.SelectionChanged += new System.EventHandler(this.dgvReservations_SelectionChanged);
            // 
            // rezervacijaBindingSource
            // 
            this.rezervacijaBindingSource.DataMember = "pogled_Rezervacije";
            this.rezervacijaBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // clanTableAdapter
            // 
            this.clanTableAdapter.ClearBeforeFill = true;
            // 
            // pogled_RezervacijeTableAdapter
            // 
            this.pogled_RezervacijeTableAdapter.ClearBeforeFill = true;
            // 
            // lblMembers
            // 
            this.lblMembers.AutoSize = true;
            this.lblMembers.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMembers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblMembers.Location = new System.Drawing.Point(8, 8);
            this.lblMembers.Name = "lblMembers";
            this.lblMembers.Size = new System.Drawing.Size(40, 13);
            this.lblMembers.TabIndex = 0;
            this.lblMembers.Text = "ČLANI";
            this.lblMembers.Visible = false;
            // 
            // lblReservations
            // 
            this.lblReservations.AutoSize = true;
            this.lblReservations.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblReservations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblReservations.Location = new System.Drawing.Point(8, 238);
            this.lblReservations.Name = "lblReservations";
            this.lblReservations.Size = new System.Drawing.Size(75, 13);
            this.lblReservations.TabIndex = 2;
            this.lblReservations.Text = "REZERVACIJE";
            // 
            // btnDelete
            // 
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDelete.Location = new System.Drawing.Point(8, 508);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 25);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Briši rezervacijo";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnConvertToBorrow
            // 
            this.btnConvertToBorrow.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnConvertToBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvertToBorrow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConvertToBorrow.Location = new System.Drawing.Point(136, 508);
            this.btnConvertToBorrow.Name = "btnConvertToBorrow";
            this.btnConvertToBorrow.Size = new System.Drawing.Size(160, 25);
            this.btnConvertToBorrow.TabIndex = 5;
            this.btnConvertToBorrow.Text = "Pretvori v izposojo";
            this.btnConvertToBorrow.UseVisualStyleBackColor = true;
            this.btnConvertToBorrow.Visible = false;
            this.btnConvertToBorrow.Click += new System.EventHandler(this.btnConvertToBorrow_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.Location = new System.Drawing.Point(304, 508);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 25);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Osveži";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // rezervacijaID
            // 
            this.rezervacijaID.DataPropertyName = "rezervacijaID";
            this.rezervacijaID.HeaderText = "rezervacijaID";
            this.rezervacijaID.Name = "rezervacijaID";
            this.rezervacijaID.ReadOnly = true;
            this.rezervacijaID.Visible = false;
            // 
            // clan
            // 
            this.clan.DataPropertyName = "clan";
            this.clan.HeaderText = "clan";
            this.clan.Name = "clan";
            this.clan.ReadOnly = true;
            // 
            // knjiga
            // 
            this.knjiga.DataPropertyName = "knjiga";
            this.knjiga.HeaderText = "knjiga";
            this.knjiga.Name = "knjiga";
            this.knjiga.ReadOnly = true;
            // 
            // status
            // 
            this.status.DataPropertyName = "status";
            this.status.HeaderText = "status";
            this.status.Name = "status";
            this.status.ReadOnly = true;
            this.status.Visible = false;
            // 
            // datumRezervacije
            // 
            this.datumRezervacije.DataPropertyName = "datumRezervacije";
            this.datumRezervacije.HeaderText = "datumRezervacije";
            this.datumRezervacije.Name = "datumRezervacije";
            this.datumRezervacije.ReadOnly = true;
            // 
            // RezervationUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblMembers);
            this.Controls.Add(this.dgvMembers);
            this.Controls.Add(this.lblReservations);
            this.Controls.Add(this.dgvReservations);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnConvertToBorrow);
            this.Controls.Add(this.btnRefresh);
            this.Name = "RezervationUserControl";
            this.Size = new System.Drawing.Size(1060, 554);
            this.Load += new System.EventHandler(this.RezervationUserControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clanBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rezervacijaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMembers;
        private System.Windows.Forms.DataGridView dgvReservations;
        private System.Windows.Forms.BindingSource clanBindingSource;
        private System.Windows.Forms.BindingSource rezervacijaBindingSource;
        private SistemVodenjaKnjizniceDataSet sistemVodenjaKnjizniceDataSet;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ClanTableAdapter clanTableAdapter;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.pogled_RezervacijeTableAdapter pogled_RezervacijeTableAdapter;
        private System.Windows.Forms.Label lblMembers;
        private System.Windows.Forms.Label lblReservations;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnConvertToBorrow;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridViewTextBoxColumn imeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priimekDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn uporabniskoImeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telefonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn datumVpisaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn clanID;
        private System.Windows.Forms.DataGridViewTextBoxColumn gesloDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rezervacijaID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clan;
        private System.Windows.Forms.DataGridViewTextBoxColumn knjiga;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.DataGridViewTextBoxColumn datumRezervacije;
    }
}