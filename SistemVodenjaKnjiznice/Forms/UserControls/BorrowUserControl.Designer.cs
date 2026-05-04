namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    partial class BorrowUserControl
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
            this.clanBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sistemVodenjaKnjizniceDataSet = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSet();
            this.dgvBorrows = new System.Windows.Forms.DataGridView();
            this.datumIzposojeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clanDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.zaposleniDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.knjigaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rokVracila = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.datumVracilaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.izpososjaID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.izposojaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clanTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ClanTableAdapter();
            this.pogled_IzposojeTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.pogled_IzposojeTableAdapter();
            this.izposojaTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.IzposojaTableAdapter();
            this.lblMembers = new System.Windows.Forms.Label();
            this.lblBorrows = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnExtend = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.clanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priimekDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uporabniskoImeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telefonDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.datumVpisaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gesloDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clanBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.izposojaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMembers
            // 
            this.dgvMembers.AllowUserToAddRows = false;
            this.dgvMembers.AllowUserToDeleteRows = false;
            this.dgvMembers.AutoGenerateColumns = false;
            this.dgvMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMembers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clanID,
            this.imeDataGridViewTextBoxColumn,
            this.priimekDataGridViewTextBoxColumn,
            this.uporabniskoImeDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.telefonDataGridViewTextBoxColumn,
            this.datumVpisaDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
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
            // dgvBorrows
            // 
            this.dgvBorrows.AllowUserToAddRows = false;
            this.dgvBorrows.AllowUserToDeleteRows = false;
            this.dgvBorrows.AutoGenerateColumns = false;
            this.dgvBorrows.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBorrows.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.datumIzposojeDataGridViewTextBoxColumn,
            this.clanDataGridViewTextBoxColumn,
            this.zaposleniDataGridViewTextBoxColumn,
            this.knjigaDataGridViewTextBoxColumn,
            this.rokVracila,
            this.datumVracilaDataGridViewTextBoxColumn,
            this.status,
            this.izpososjaID});
            this.dgvBorrows.DataSource = this.izposojaBindingSource;
            this.dgvBorrows.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvBorrows.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvBorrows.Location = new System.Drawing.Point(8, 258);
            this.dgvBorrows.Name = "dgvBorrows";
            this.dgvBorrows.ReadOnly = true;
            this.dgvBorrows.RowHeadersVisible = false;
            this.dgvBorrows.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBorrows.Size = new System.Drawing.Size(1044, 240);
            this.dgvBorrows.TabIndex = 3;
            this.dgvBorrows.SelectionChanged += new System.EventHandler(this.dgvBorrows_SelectionChanged);
            // 
            // datumIzposojeDataGridViewTextBoxColumn
            // 
            this.datumIzposojeDataGridViewTextBoxColumn.DataPropertyName = "datumIzposoje";
            this.datumIzposojeDataGridViewTextBoxColumn.HeaderText = "datumIzposoje";
            this.datumIzposojeDataGridViewTextBoxColumn.Name = "datumIzposojeDataGridViewTextBoxColumn";
            this.datumIzposojeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // clanDataGridViewTextBoxColumn
            // 
            this.clanDataGridViewTextBoxColumn.DataPropertyName = "clan";
            this.clanDataGridViewTextBoxColumn.HeaderText = "clan";
            this.clanDataGridViewTextBoxColumn.Name = "clanDataGridViewTextBoxColumn";
            this.clanDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // zaposleniDataGridViewTextBoxColumn
            // 
            this.zaposleniDataGridViewTextBoxColumn.DataPropertyName = "zaposleni";
            this.zaposleniDataGridViewTextBoxColumn.HeaderText = "zaposleni";
            this.zaposleniDataGridViewTextBoxColumn.Name = "zaposleniDataGridViewTextBoxColumn";
            this.zaposleniDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // knjigaDataGridViewTextBoxColumn
            // 
            this.knjigaDataGridViewTextBoxColumn.DataPropertyName = "knjiga";
            this.knjigaDataGridViewTextBoxColumn.HeaderText = "knjiga";
            this.knjigaDataGridViewTextBoxColumn.Name = "knjigaDataGridViewTextBoxColumn";
            this.knjigaDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // rokVracila
            // 
            this.rokVracila.DataPropertyName = "rokVracila";
            this.rokVracila.HeaderText = "rokVracila";
            this.rokVracila.Name = "rokVracila";
            this.rokVracila.ReadOnly = true;
            // 
            // datumVracilaDataGridViewTextBoxColumn
            // 
            this.datumVracilaDataGridViewTextBoxColumn.DataPropertyName = "datumVracila";
            this.datumVracilaDataGridViewTextBoxColumn.HeaderText = "datumVracila";
            this.datumVracilaDataGridViewTextBoxColumn.Name = "datumVracilaDataGridViewTextBoxColumn";
            this.datumVracilaDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // status
            // 
            this.status.DataPropertyName = "status";
            this.status.HeaderText = "status";
            this.status.Name = "status";
            this.status.ReadOnly = true;
            // 
            // izpososjaID
            // 
            this.izpososjaID.DataPropertyName = "izpososjaID";
            this.izpososjaID.HeaderText = "izpososjaID";
            this.izpososjaID.Name = "izpososjaID";
            this.izpososjaID.ReadOnly = true;
            this.izpososjaID.Visible = false;
            // 
            // izposojaBindingSource
            // 
            this.izposojaBindingSource.DataMember = "pogled_Izposoje";
            this.izposojaBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // clanTableAdapter
            // 
            this.clanTableAdapter.ClearBeforeFill = true;
            // 
            // pogled_IzposojeTableAdapter
            // 
            this.pogled_IzposojeTableAdapter.ClearBeforeFill = true;
            // 
            // izposojaTableAdapter
            // 
            this.izposojaTableAdapter.ClearBeforeFill = true;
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
            // lblBorrows
            // 
            this.lblBorrows.AutoSize = true;
            this.lblBorrows.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblBorrows.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblBorrows.Location = new System.Drawing.Point(8, 238);
            this.lblBorrows.Name = "lblBorrows";
            this.lblBorrows.Size = new System.Drawing.Size(57, 13);
            this.lblBorrows.TabIndex = 2;
            this.lblBorrows.Text = "IZPOSOJE";
            // 
            // btnDelete
            // 
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDelete.Location = new System.Drawing.Point(8, 508);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 25);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Briši izposojo";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnExtend
            // 
            this.btnExtend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnExtend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExtend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExtend.Location = new System.Drawing.Point(126, 508);
            this.btnExtend.Name = "btnExtend";
            this.btnExtend.Size = new System.Drawing.Size(110, 25);
            this.btnExtend.TabIndex = 5;
            this.btnExtend.Text = "Podaljšaj";
            this.btnExtend.UseVisualStyleBackColor = true;
            this.btnExtend.Click += new System.EventHandler(this.btnExtend_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReturn.Location = new System.Drawing.Point(244, 508);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(110, 25);
            this.btnReturn.TabIndex = 6;
            this.btnReturn.Text = "Vrni";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Visible = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.Location = new System.Drawing.Point(362, 508);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 25);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "Osveži";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // clanID
            // 
            this.clanID.DataPropertyName = "clanID";
            this.clanID.HeaderText = "clanID";
            this.clanID.Name = "clanID";
            this.clanID.ReadOnly = true;
            this.clanID.Visible = false;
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
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "status";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            this.statusDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // gesloDataGridViewTextBoxColumn
            // 
            this.gesloDataGridViewTextBoxColumn.DataPropertyName = "geslo";
            this.gesloDataGridViewTextBoxColumn.HeaderText = "geslo";
            this.gesloDataGridViewTextBoxColumn.Name = "gesloDataGridViewTextBoxColumn";
            this.gesloDataGridViewTextBoxColumn.ReadOnly = true;
            this.gesloDataGridViewTextBoxColumn.Visible = false;
            // 
            // BorrowUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblMembers);
            this.Controls.Add(this.dgvMembers);
            this.Controls.Add(this.lblBorrows);
            this.Controls.Add(this.dgvBorrows);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnExtend);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnRefresh);
            this.Name = "BorrowUserControl";
            this.Size = new System.Drawing.Size(1060, 554);
            this.Load += new System.EventHandler(this.BorrowUserControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clanBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.izposojaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMembers;
        private System.Windows.Forms.DataGridView dgvBorrows;
        private System.Windows.Forms.BindingSource clanBindingSource;
        private System.Windows.Forms.BindingSource izposojaBindingSource;
        private SistemVodenjaKnjizniceDataSet sistemVodenjaKnjizniceDataSet;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ClanTableAdapter clanTableAdapter;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.pogled_IzposojeTableAdapter pogled_IzposojeTableAdapter;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.IzposojaTableAdapter izposojaTableAdapter;
        private System.Windows.Forms.Label lblMembers;
        private System.Windows.Forms.Label lblBorrows;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnExtend;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridViewTextBoxColumn datumIzposojeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clanDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn zaposleniDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn knjigaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rokVracila;
        private System.Windows.Forms.DataGridViewTextBoxColumn datumVracilaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.DataGridViewTextBoxColumn izpososjaID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clanID;
        private System.Windows.Forms.DataGridViewTextBoxColumn imeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priimekDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn uporabniskoImeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telefonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn datumVpisaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gesloDataGridViewTextBoxColumn;
    }
}