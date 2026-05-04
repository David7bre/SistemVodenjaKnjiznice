namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    partial class UsersUserControl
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
            this.clanTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ClanTableAdapter();
            this.zaposleniTableAdapter = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ZaposleniTableAdapter();
            this.tableAdapterManager = new SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.TableAdapterManager();
            this.clanBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.zaposleniBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clanBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.clanBindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.clanBindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.clanBindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.clanBindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.clanBindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.clanBindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.clanBindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.clanBindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.clanBindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.clanBindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.clanBindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.clanBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.zaposleniBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.zaposleniBindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.zaposleniBindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.zaposleniBindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.zaposleniBindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.zaposleniBindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.zaposleniBindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.zaposleniBindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.zaposleniBindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.zaposleniBindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.zaposleniBindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.zaposleniBindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.zaposleniBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.dgvClan = new System.Windows.Forms.DataGridView();
            this.clanIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priimekDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telefonDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.datumVpisaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uporabniskoImeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gesloDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvZaposleni = new System.Windows.Forms.DataGridView();
            this.zaposleniIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imeDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priimekDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vlogaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uporabniskoImeDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gesloDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblClan = new System.Windows.Forms.Label();
            this.lblZaposleni = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clanBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zaposleniBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clanBindingNavigator)).BeginInit();
            this.clanBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.zaposleniBindingNavigator)).BeginInit();
            this.zaposleniBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZaposleni)).BeginInit();
            this.SuspendLayout();
            // 
            // sistemVodenjaKnjizniceDataSet
            // 
            this.sistemVodenjaKnjizniceDataSet.DataSetName = "SistemVodenjaKnjizniceDataSet";
            this.sistemVodenjaKnjizniceDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // clanTableAdapter
            // 
            this.clanTableAdapter.ClearBeforeFill = true;
            // 
            // zaposleniTableAdapter
            // 
            this.zaposleniTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AvtorTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ClanTableAdapter = this.clanTableAdapter;
            this.tableAdapterManager.IzposojaTableAdapter = null;
            this.tableAdapterManager.KnjigaAvtorTableAdapter = null;
            this.tableAdapterManager.KnjigaTableAdapter = null;
            this.tableAdapterManager.KnjigaZanrTableAdapter = null;
            this.tableAdapterManager.RezervacijaTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.ZalozbaTableAdapter = null;
            this.tableAdapterManager.ZanrTableAdapter = null;
            this.tableAdapterManager.ZaposleniTableAdapter = this.zaposleniTableAdapter;
            // 
            // clanBindingSource
            // 
            this.clanBindingSource.DataMember = "Clan";
            this.clanBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // zaposleniBindingSource
            // 
            this.zaposleniBindingSource.DataMember = "Zaposleni";
            this.zaposleniBindingSource.DataSource = this.sistemVodenjaKnjizniceDataSet;
            // 
            // clanBindingNavigator
            // 
            this.clanBindingNavigator.AddNewItem = this.clanBindingNavigatorAddNewItem;
            this.clanBindingNavigator.BindingSource = this.clanBindingSource;
            this.clanBindingNavigator.CountItem = this.clanBindingNavigatorCountItem;
            this.clanBindingNavigator.DeleteItem = this.clanBindingNavigatorDeleteItem;
            this.clanBindingNavigator.Dock = System.Windows.Forms.DockStyle.None;
            this.clanBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clanBindingNavigatorMoveFirstItem,
            this.clanBindingNavigatorMovePreviousItem,
            this.clanBindingNavigatorSeparator,
            this.clanBindingNavigatorPositionItem,
            this.clanBindingNavigatorCountItem,
            this.clanBindingNavigatorSeparator1,
            this.clanBindingNavigatorMoveNextItem,
            this.clanBindingNavigatorMoveLastItem,
            this.clanBindingNavigatorSeparator2,
            this.clanBindingNavigatorAddNewItem,
            this.clanBindingNavigatorDeleteItem,
            this.clanBindingNavigatorSaveItem});
            this.clanBindingNavigator.Location = new System.Drawing.Point(12, 24);
            this.clanBindingNavigator.MoveFirstItem = this.clanBindingNavigatorMoveFirstItem;
            this.clanBindingNavigator.MoveLastItem = this.clanBindingNavigatorMoveLastItem;
            this.clanBindingNavigator.MoveNextItem = this.clanBindingNavigatorMoveNextItem;
            this.clanBindingNavigator.MovePreviousItem = this.clanBindingNavigatorMovePreviousItem;
            this.clanBindingNavigator.Name = "clanBindingNavigator";
            this.clanBindingNavigator.PositionItem = this.clanBindingNavigatorPositionItem;
            this.clanBindingNavigator.Size = new System.Drawing.Size(336, 25);
            this.clanBindingNavigator.TabIndex = 0;
            // 
            // clanBindingNavigatorAddNewItem
            // 
            this.clanBindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.clanBindingNavigatorAddNewItem.Name = "clanBindingNavigatorAddNewItem";
            this.clanBindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.clanBindingNavigatorAddNewItem.Size = new System.Drawing.Size(42, 22);
            this.clanBindingNavigatorAddNewItem.Text = "Dodaj";
            // 
            // clanBindingNavigatorCountItem
            // 
            this.clanBindingNavigatorCountItem.Name = "clanBindingNavigatorCountItem";
            this.clanBindingNavigatorCountItem.Size = new System.Drawing.Size(35, 22);
            this.clanBindingNavigatorCountItem.Text = "of {0}";
            this.clanBindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // clanBindingNavigatorDeleteItem
            // 
            this.clanBindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.clanBindingNavigatorDeleteItem.Name = "clanBindingNavigatorDeleteItem";
            this.clanBindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.clanBindingNavigatorDeleteItem.Size = new System.Drawing.Size(41, 22);
            this.clanBindingNavigatorDeleteItem.Text = "Izbriši";
            this.clanBindingNavigatorDeleteItem.Click += new System.EventHandler(this.clanDeleteItem_Click);
            // 
            // clanBindingNavigatorMoveFirstItem
            // 
            this.clanBindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.clanBindingNavigatorMoveFirstItem.Name = "clanBindingNavigatorMoveFirstItem";
            this.clanBindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.clanBindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.clanBindingNavigatorMoveFirstItem.Text = "|<";
            // 
            // clanBindingNavigatorMovePreviousItem
            // 
            this.clanBindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.clanBindingNavigatorMovePreviousItem.Name = "clanBindingNavigatorMovePreviousItem";
            this.clanBindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.clanBindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.clanBindingNavigatorMovePreviousItem.Text = "<";
            // 
            // clanBindingNavigatorSeparator
            // 
            this.clanBindingNavigatorSeparator.Name = "clanBindingNavigatorSeparator";
            this.clanBindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // clanBindingNavigatorPositionItem
            // 
            this.clanBindingNavigatorPositionItem.AccessibleName = "Position";
            this.clanBindingNavigatorPositionItem.AutoSize = false;
            this.clanBindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.clanBindingNavigatorPositionItem.Name = "clanBindingNavigatorPositionItem";
            this.clanBindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.clanBindingNavigatorPositionItem.Text = "0";
            this.clanBindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // clanBindingNavigatorSeparator1
            // 
            this.clanBindingNavigatorSeparator1.Name = "clanBindingNavigatorSeparator1";
            this.clanBindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // clanBindingNavigatorMoveNextItem
            // 
            this.clanBindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.clanBindingNavigatorMoveNextItem.Name = "clanBindingNavigatorMoveNextItem";
            this.clanBindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.clanBindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.clanBindingNavigatorMoveNextItem.Text = ">";
            // 
            // clanBindingNavigatorMoveLastItem
            // 
            this.clanBindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.clanBindingNavigatorMoveLastItem.Name = "clanBindingNavigatorMoveLastItem";
            this.clanBindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.clanBindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.clanBindingNavigatorMoveLastItem.Text = ">|";
            // 
            // clanBindingNavigatorSeparator2
            // 
            this.clanBindingNavigatorSeparator2.Name = "clanBindingNavigatorSeparator2";
            this.clanBindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // clanBindingNavigatorSaveItem
            // 
            this.clanBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.clanBindingNavigatorSaveItem.Name = "clanBindingNavigatorSaveItem";
            this.clanBindingNavigatorSaveItem.Size = new System.Drawing.Size(44, 22);
            this.clanBindingNavigatorSaveItem.Text = "Shrani";
            this.clanBindingNavigatorSaveItem.Click += new System.EventHandler(this.clanBindingNavigatorSaveItem_Click);
            // 
            // zaposleniBindingNavigator
            // 
            this.zaposleniBindingNavigator.AddNewItem = this.zaposleniBindingNavigatorAddNewItem;
            this.zaposleniBindingNavigator.BindingSource = this.zaposleniBindingSource;
            this.zaposleniBindingNavigator.CountItem = this.zaposleniBindingNavigatorCountItem;
            this.zaposleniBindingNavigator.DeleteItem = this.zaposleniBindingNavigatorDeleteItem;
            this.zaposleniBindingNavigator.Dock = System.Windows.Forms.DockStyle.None;
            this.zaposleniBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.zaposleniBindingNavigatorMoveFirstItem,
            this.zaposleniBindingNavigatorMovePreviousItem,
            this.zaposleniBindingNavigatorSeparator,
            this.zaposleniBindingNavigatorPositionItem,
            this.zaposleniBindingNavigatorCountItem,
            this.zaposleniBindingNavigatorSeparator1,
            this.zaposleniBindingNavigatorMoveNextItem,
            this.zaposleniBindingNavigatorMoveLastItem,
            this.zaposleniBindingNavigatorSeparator2,
            this.zaposleniBindingNavigatorAddNewItem,
            this.zaposleniBindingNavigatorDeleteItem,
            this.zaposleniBindingNavigatorSaveItem});
            this.zaposleniBindingNavigator.Location = new System.Drawing.Point(542, 24);
            this.zaposleniBindingNavigator.MoveFirstItem = this.zaposleniBindingNavigatorMoveFirstItem;
            this.zaposleniBindingNavigator.MoveLastItem = this.zaposleniBindingNavigatorMoveLastItem;
            this.zaposleniBindingNavigator.MoveNextItem = this.zaposleniBindingNavigatorMoveNextItem;
            this.zaposleniBindingNavigator.MovePreviousItem = this.zaposleniBindingNavigatorMovePreviousItem;
            this.zaposleniBindingNavigator.Name = "zaposleniBindingNavigator";
            this.zaposleniBindingNavigator.PositionItem = this.zaposleniBindingNavigatorPositionItem;
            this.zaposleniBindingNavigator.Size = new System.Drawing.Size(367, 25);
            this.zaposleniBindingNavigator.TabIndex = 1;
            // 
            // zaposleniBindingNavigatorAddNewItem
            // 
            this.zaposleniBindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.zaposleniBindingNavigatorAddNewItem.Name = "zaposleniBindingNavigatorAddNewItem";
            this.zaposleniBindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.zaposleniBindingNavigatorAddNewItem.Size = new System.Drawing.Size(42, 22);
            this.zaposleniBindingNavigatorAddNewItem.Text = "Dodaj";
            // 
            // zaposleniBindingNavigatorCountItem
            // 
            this.zaposleniBindingNavigatorCountItem.Name = "zaposleniBindingNavigatorCountItem";
            this.zaposleniBindingNavigatorCountItem.Size = new System.Drawing.Size(35, 22);
            this.zaposleniBindingNavigatorCountItem.Text = "of {0}";
            this.zaposleniBindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // zaposleniBindingNavigatorDeleteItem
            // 
            this.zaposleniBindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.zaposleniBindingNavigatorDeleteItem.Name = "zaposleniBindingNavigatorDeleteItem";
            this.zaposleniBindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.zaposleniBindingNavigatorDeleteItem.Size = new System.Drawing.Size(41, 22);
            this.zaposleniBindingNavigatorDeleteItem.Text = "Izbriši";
            this.zaposleniBindingNavigatorDeleteItem.Click += new System.EventHandler(this.zaposleniDeleteItem_Click);
            // 
            // zaposleniBindingNavigatorMoveFirstItem
            // 
            this.zaposleniBindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.zaposleniBindingNavigatorMoveFirstItem.Name = "zaposleniBindingNavigatorMoveFirstItem";
            this.zaposleniBindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.zaposleniBindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.zaposleniBindingNavigatorMoveFirstItem.Text = "|<";
            // 
            // zaposleniBindingNavigatorMovePreviousItem
            // 
            this.zaposleniBindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.zaposleniBindingNavigatorMovePreviousItem.Name = "zaposleniBindingNavigatorMovePreviousItem";
            this.zaposleniBindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.zaposleniBindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.zaposleniBindingNavigatorMovePreviousItem.Text = "<";
            // 
            // zaposleniBindingNavigatorSeparator
            // 
            this.zaposleniBindingNavigatorSeparator.Name = "zaposleniBindingNavigatorSeparator";
            this.zaposleniBindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // zaposleniBindingNavigatorPositionItem
            // 
            this.zaposleniBindingNavigatorPositionItem.AccessibleName = "Position";
            this.zaposleniBindingNavigatorPositionItem.AutoSize = false;
            this.zaposleniBindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.zaposleniBindingNavigatorPositionItem.Name = "zaposleniBindingNavigatorPositionItem";
            this.zaposleniBindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.zaposleniBindingNavigatorPositionItem.Text = "0";
            this.zaposleniBindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // zaposleniBindingNavigatorSeparator1
            // 
            this.zaposleniBindingNavigatorSeparator1.Name = "zaposleniBindingNavigatorSeparator1";
            this.zaposleniBindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // zaposleniBindingNavigatorMoveNextItem
            // 
            this.zaposleniBindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.zaposleniBindingNavigatorMoveNextItem.Name = "zaposleniBindingNavigatorMoveNextItem";
            this.zaposleniBindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.zaposleniBindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.zaposleniBindingNavigatorMoveNextItem.Text = ">";
            // 
            // zaposleniBindingNavigatorMoveLastItem
            // 
            this.zaposleniBindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.zaposleniBindingNavigatorMoveLastItem.Name = "zaposleniBindingNavigatorMoveLastItem";
            this.zaposleniBindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.zaposleniBindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.zaposleniBindingNavigatorMoveLastItem.Text = ">|";
            // 
            // zaposleniBindingNavigatorSeparator2
            // 
            this.zaposleniBindingNavigatorSeparator2.Name = "zaposleniBindingNavigatorSeparator2";
            this.zaposleniBindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // zaposleniBindingNavigatorSaveItem
            // 
            this.zaposleniBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.zaposleniBindingNavigatorSaveItem.Name = "zaposleniBindingNavigatorSaveItem";
            this.zaposleniBindingNavigatorSaveItem.Size = new System.Drawing.Size(44, 22);
            this.zaposleniBindingNavigatorSaveItem.Text = "Shrani";
            this.zaposleniBindingNavigatorSaveItem.Click += new System.EventHandler(this.zaposleniBindingNavigatorSaveItem_Click);
            // 
            // dgvClan
            // 
            this.dgvClan.AutoGenerateColumns = false;
            this.dgvClan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clanIDDataGridViewTextBoxColumn,
            this.imeDataGridViewTextBoxColumn,
            this.priimekDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.telefonDataGridViewTextBoxColumn,
            this.datumVpisaDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.uporabniskoImeDataGridViewTextBoxColumn,
            this.gesloDataGridViewTextBoxColumn});
            this.dgvClan.DataSource = this.clanBindingSource;
            this.dgvClan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvClan.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvClan.Location = new System.Drawing.Point(12, 52);
            this.dgvClan.Name = "dgvClan";
            this.dgvClan.RowHeadersVisible = false;
            this.dgvClan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClan.Size = new System.Drawing.Size(506, 490);
            this.dgvClan.TabIndex = 2;
            this.dgvClan.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvClan_DataError);
            // 
            // clanIDDataGridViewTextBoxColumn
            // 
            this.clanIDDataGridViewTextBoxColumn.DataPropertyName = "clanID";
            this.clanIDDataGridViewTextBoxColumn.HeaderText = "clanID";
            this.clanIDDataGridViewTextBoxColumn.Name = "clanIDDataGridViewTextBoxColumn";
            this.clanIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // imeDataGridViewTextBoxColumn
            // 
            this.imeDataGridViewTextBoxColumn.DataPropertyName = "ime";
            this.imeDataGridViewTextBoxColumn.HeaderText = "ime";
            this.imeDataGridViewTextBoxColumn.Name = "imeDataGridViewTextBoxColumn";
            // 
            // priimekDataGridViewTextBoxColumn
            // 
            this.priimekDataGridViewTextBoxColumn.DataPropertyName = "priimek";
            this.priimekDataGridViewTextBoxColumn.HeaderText = "priimek";
            this.priimekDataGridViewTextBoxColumn.Name = "priimekDataGridViewTextBoxColumn";
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "email";
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            // 
            // telefonDataGridViewTextBoxColumn
            // 
            this.telefonDataGridViewTextBoxColumn.DataPropertyName = "telefon";
            this.telefonDataGridViewTextBoxColumn.HeaderText = "telefon";
            this.telefonDataGridViewTextBoxColumn.Name = "telefonDataGridViewTextBoxColumn";
            // 
            // datumVpisaDataGridViewTextBoxColumn
            // 
            this.datumVpisaDataGridViewTextBoxColumn.DataPropertyName = "datumVpisa";
            this.datumVpisaDataGridViewTextBoxColumn.HeaderText = "datumVpisa";
            this.datumVpisaDataGridViewTextBoxColumn.Name = "datumVpisaDataGridViewTextBoxColumn";
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "status";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            // 
            // uporabniskoImeDataGridViewTextBoxColumn
            // 
            this.uporabniskoImeDataGridViewTextBoxColumn.DataPropertyName = "uporabniskoIme";
            this.uporabniskoImeDataGridViewTextBoxColumn.HeaderText = "uporabniskoIme";
            this.uporabniskoImeDataGridViewTextBoxColumn.Name = "uporabniskoImeDataGridViewTextBoxColumn";
            // 
            // gesloDataGridViewTextBoxColumn
            // 
            this.gesloDataGridViewTextBoxColumn.DataPropertyName = "geslo";
            this.gesloDataGridViewTextBoxColumn.HeaderText = "geslo";
            this.gesloDataGridViewTextBoxColumn.Name = "gesloDataGridViewTextBoxColumn";
            // 
            // dgvZaposleni
            // 
            this.dgvZaposleni.AutoGenerateColumns = false;
            this.dgvZaposleni.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvZaposleni.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.zaposleniIDDataGridViewTextBoxColumn,
            this.imeDataGridViewTextBoxColumn1,
            this.priimekDataGridViewTextBoxColumn1,
            this.vlogaDataGridViewTextBoxColumn,
            this.uporabniskoImeDataGridViewTextBoxColumn1,
            this.gesloDataGridViewTextBoxColumn1});
            this.dgvZaposleni.DataSource = this.zaposleniBindingSource;
            this.dgvZaposleni.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvZaposleni.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvZaposleni.Location = new System.Drawing.Point(542, 52);
            this.dgvZaposleni.Name = "dgvZaposleni";
            this.dgvZaposleni.RowHeadersVisible = false;
            this.dgvZaposleni.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvZaposleni.Size = new System.Drawing.Size(506, 490);
            this.dgvZaposleni.TabIndex = 3;
            this.dgvZaposleni.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvZaposleni_DataError);
            // 
            // zaposleniIDDataGridViewTextBoxColumn
            // 
            this.zaposleniIDDataGridViewTextBoxColumn.DataPropertyName = "zaposleniID";
            this.zaposleniIDDataGridViewTextBoxColumn.HeaderText = "zaposleniID";
            this.zaposleniIDDataGridViewTextBoxColumn.Name = "zaposleniIDDataGridViewTextBoxColumn";
            this.zaposleniIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // imeDataGridViewTextBoxColumn1
            // 
            this.imeDataGridViewTextBoxColumn1.DataPropertyName = "ime";
            this.imeDataGridViewTextBoxColumn1.HeaderText = "ime";
            this.imeDataGridViewTextBoxColumn1.Name = "imeDataGridViewTextBoxColumn1";
            // 
            // priimekDataGridViewTextBoxColumn1
            // 
            this.priimekDataGridViewTextBoxColumn1.DataPropertyName = "priimek";
            this.priimekDataGridViewTextBoxColumn1.HeaderText = "priimek";
            this.priimekDataGridViewTextBoxColumn1.Name = "priimekDataGridViewTextBoxColumn1";
            // 
            // vlogaDataGridViewTextBoxColumn
            // 
            this.vlogaDataGridViewTextBoxColumn.DataPropertyName = "vloga";
            this.vlogaDataGridViewTextBoxColumn.HeaderText = "vloga";
            this.vlogaDataGridViewTextBoxColumn.Name = "vlogaDataGridViewTextBoxColumn";
            // 
            // uporabniskoImeDataGridViewTextBoxColumn1
            // 
            this.uporabniskoImeDataGridViewTextBoxColumn1.DataPropertyName = "uporabniskoIme";
            this.uporabniskoImeDataGridViewTextBoxColumn1.HeaderText = "uporabniskoIme";
            this.uporabniskoImeDataGridViewTextBoxColumn1.Name = "uporabniskoImeDataGridViewTextBoxColumn1";
            // 
            // gesloDataGridViewTextBoxColumn1
            // 
            this.gesloDataGridViewTextBoxColumn1.DataPropertyName = "geslo";
            this.gesloDataGridViewTextBoxColumn1.HeaderText = "geslo";
            this.gesloDataGridViewTextBoxColumn1.Name = "gesloDataGridViewTextBoxColumn1";
            // 
            // lblClan
            // 
            this.lblClan.AutoSize = true;
            this.lblClan.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblClan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblClan.Location = new System.Drawing.Point(12, 8);
            this.lblClan.Name = "lblClan";
            this.lblClan.Size = new System.Drawing.Size(40, 13);
            this.lblClan.TabIndex = 2;
            this.lblClan.Text = "ČLANI";
            // 
            // lblZaposleni
            // 
            this.lblZaposleni.AutoSize = true;
            this.lblZaposleni.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblZaposleni.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblZaposleni.Location = new System.Drawing.Point(542, 8);
            this.lblZaposleni.Name = "lblZaposleni";
            this.lblZaposleni.Size = new System.Drawing.Size(80, 13);
            this.lblZaposleni.TabIndex = 3;
            this.lblZaposleni.Text = "KNJIŽNIČARJI";
            // 
            // UsersUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblClan);
            this.Controls.Add(this.clanBindingNavigator);
            this.Controls.Add(this.dgvClan);
            this.Controls.Add(this.lblZaposleni);
            this.Controls.Add(this.zaposleniBindingNavigator);
            this.Controls.Add(this.dgvZaposleni);
            this.Name = "UsersUserControl";
            this.Size = new System.Drawing.Size(1060, 554);
            this.Load += new System.EventHandler(this.UsersUserControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sistemVodenjaKnjizniceDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clanBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zaposleniBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clanBindingNavigator)).EndInit();
            this.clanBindingNavigator.ResumeLayout(false);
            this.clanBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.zaposleniBindingNavigator)).EndInit();
            this.zaposleniBindingNavigator.ResumeLayout(false);
            this.zaposleniBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZaposleni)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SistemVodenjaKnjizniceDataSet sistemVodenjaKnjizniceDataSet;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ClanTableAdapter clanTableAdapter;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.ZaposleniTableAdapter zaposleniTableAdapter;
        private SistemVodenjaKnjiznice.SistemVodenjaKnjizniceDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingSource clanBindingSource;
        private System.Windows.Forms.BindingSource zaposleniBindingSource;
        private System.Windows.Forms.BindingNavigator clanBindingNavigator;
        private System.Windows.Forms.ToolStripButton clanBindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel clanBindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton clanBindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton clanBindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton clanBindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator clanBindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox clanBindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator clanBindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton clanBindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton clanBindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator clanBindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton clanBindingNavigatorSaveItem;
        private System.Windows.Forms.BindingNavigator zaposleniBindingNavigator;
        private System.Windows.Forms.ToolStripButton zaposleniBindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel zaposleniBindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton zaposleniBindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton zaposleniBindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton zaposleniBindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator zaposleniBindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox zaposleniBindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator zaposleniBindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton zaposleniBindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton zaposleniBindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator zaposleniBindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton zaposleniBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView dgvClan;
        private System.Windows.Forms.DataGridView dgvZaposleni;
        private System.Windows.Forms.Label lblClan;
        private System.Windows.Forms.Label lblZaposleni;
        private System.Windows.Forms.DataGridViewTextBoxColumn clanIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn imeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priimekDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telefonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn datumVpisaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn uporabniskoImeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gesloDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn zaposleniIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn imeDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn priimekDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn vlogaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn uporabniskoImeDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gesloDataGridViewTextBoxColumn1;
    }
}