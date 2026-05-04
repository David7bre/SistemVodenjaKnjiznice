using SistemVodenjaKnjiznice.Forms.UserControls;
using System.Windows.Forms;

namespace SistemVodenjaKnjiznice.Forms
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabHome = new System.Windows.Forms.TabPage();
            this.homeUserControl1 = new SistemVodenjaKnjiznice.Forms.UserControls.HomeUserControl();
            this.tabBooks = new System.Windows.Forms.TabPage();
            this.booksUserControl1 = new SistemVodenjaKnjiznice.Forms.UserControls.BooksUserControl();
            this.tabRezervation = new System.Windows.Forms.TabPage();
            this.rezervationUserControl1 = new SistemVodenjaKnjiznice.Forms.UserControls.RezervationUserControl();
            this.tabBorrow = new System.Windows.Forms.TabPage();
            this.borrowUserControl1 = new SistemVodenjaKnjiznice.Forms.UserControls.BorrowUserControl();
            this.tabCatalog = new System.Windows.Forms.TabPage();
            this.catalogUserControl1 = new SistemVodenjaKnjiznice.Forms.UserControls.CatalogUserControl();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.usersUserControl1 = new SistemVodenjaKnjiznice.Forms.UserControls.UsersUserControl();
            this.tabControl.SuspendLayout();
            this.tabHome.SuspendLayout();
            this.tabBooks.SuspendLayout();
            this.tabRezervation.SuspendLayout();
            this.tabBorrow.SuspendLayout();
            this.tabCatalog.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabHome);
            this.tabControl.Controls.Add(this.tabBooks);
            this.tabControl.Controls.Add(this.tabRezervation);
            this.tabControl.Controls.Add(this.tabBorrow);
            this.tabControl.Controls.Add(this.tabCatalog);
            this.tabControl.Controls.Add(this.tabUsers);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1235, 666);
            this.tabControl.TabIndex = 0;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // tabHome
            // 
            this.tabHome.Controls.Add(this.homeUserControl1);
            this.tabHome.Location = new System.Drawing.Point(4, 24);
            this.tabHome.Name = "tabHome";
            this.tabHome.Padding = new System.Windows.Forms.Padding(3);
            this.tabHome.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tabHome.Size = new System.Drawing.Size(1227, 638);
            this.tabHome.TabIndex = 0;
            this.tabHome.Text = "Dom";
            this.tabHome.UseVisualStyleBackColor = true;
            // 
            // homeUserControl1
            // 
            this.homeUserControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.homeUserControl1.Location = new System.Drawing.Point(3, 3);
            this.homeUserControl1.Name = "homeUserControl1";
            this.homeUserControl1.Size = new System.Drawing.Size(1221, 632);
            this.homeUserControl1.TabIndex = 0;
            // 
            // tabBooks
            // 
            this.tabBooks.Controls.Add(this.booksUserControl1);
            this.tabBooks.Location = new System.Drawing.Point(4, 24);
            this.tabBooks.Name = "tabBooks";
            this.tabBooks.Padding = new System.Windows.Forms.Padding(3);
            this.tabBooks.Size = new System.Drawing.Size(1227, 638);
            this.tabBooks.TabIndex = 1;
            this.tabBooks.Text = "Knjige";
            this.tabBooks.UseVisualStyleBackColor = true;
            // 
            // booksUserControl1
            // 
            this.booksUserControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.booksUserControl1.Location = new System.Drawing.Point(3, 3);
            this.booksUserControl1.Name = "booksUserControl1";
            this.booksUserControl1.Size = new System.Drawing.Size(1221, 632);
            this.booksUserControl1.TabIndex = 0;
            // 
            // tabRezervation
            // 
            this.tabRezervation.Controls.Add(this.rezervationUserControl1);
            this.tabRezervation.Location = new System.Drawing.Point(4, 24);
            this.tabRezervation.Name = "tabRezervation";
            this.tabRezervation.Padding = new System.Windows.Forms.Padding(3);
            this.tabRezervation.Size = new System.Drawing.Size(1227, 638);
            this.tabRezervation.TabIndex = 2;
            this.tabRezervation.Text = "Rezervacija";
            this.tabRezervation.UseVisualStyleBackColor = true;
            // 
            // rezervationUserControl1
            // 
            this.rezervationUserControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rezervationUserControl1.Location = new System.Drawing.Point(3, 3);
            this.rezervationUserControl1.Name = "rezervationUserControl1";
            this.rezervationUserControl1.Size = new System.Drawing.Size(1221, 632);
            this.rezervationUserControl1.TabIndex = 0;
            // 
            // tabBorrow
            // 
            this.tabBorrow.Controls.Add(this.borrowUserControl1);
            this.tabBorrow.Location = new System.Drawing.Point(4, 24);
            this.tabBorrow.Name = "tabBorrow";
            this.tabBorrow.Padding = new System.Windows.Forms.Padding(3);
            this.tabBorrow.Size = new System.Drawing.Size(1227, 638);
            this.tabBorrow.TabIndex = 3;
            this.tabBorrow.Text = "Izposoja";
            this.tabBorrow.UseVisualStyleBackColor = true;
            // 
            // borrowUserControl1
            // 
            this.borrowUserControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.borrowUserControl1.Location = new System.Drawing.Point(3, 3);
            this.borrowUserControl1.Name = "borrowUserControl1";
            this.borrowUserControl1.Size = new System.Drawing.Size(1221, 632);
            this.borrowUserControl1.TabIndex = 0;
            // 
            // tabCatalog
            // 
            this.tabCatalog.Controls.Add(this.catalogUserControl1);
            this.tabCatalog.Location = new System.Drawing.Point(4, 24);
            this.tabCatalog.Name = "tabCatalog";
            this.tabCatalog.Padding = new System.Windows.Forms.Padding(3);
            this.tabCatalog.Size = new System.Drawing.Size(1227, 638);
            this.tabCatalog.TabIndex = 4;
            this.tabCatalog.Text = "Katalog";
            this.tabCatalog.UseVisualStyleBackColor = true;
            // 
            // catalogUserControl1
            // 
            this.catalogUserControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.catalogUserControl1.Location = new System.Drawing.Point(3, 3);
            this.catalogUserControl1.Name = "catalogUserControl1";
            this.catalogUserControl1.Size = new System.Drawing.Size(1221, 632);
            this.catalogUserControl1.TabIndex = 0;
            // 
            // tabUsers
            // 
            this.tabUsers.Controls.Add(this.usersUserControl1);
            this.tabUsers.Location = new System.Drawing.Point(4, 24);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsers.Size = new System.Drawing.Size(1227, 638);
            this.tabUsers.TabIndex = 5;
            this.tabUsers.Text = "Uporabniki";
            this.tabUsers.UseVisualStyleBackColor = true;
            // 
            // usersUserControl1
            // 
            this.usersUserControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usersUserControl1.Location = new System.Drawing.Point(3, 3);
            this.usersUserControl1.Name = "usersUserControl1";
            this.usersUserControl1.Size = new System.Drawing.Size(1221, 632);
            this.usersUserControl1.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1235, 666);
            this.Controls.Add(this.tabControl);
            this.Name = "MainForm";
            this.Text = "Sistem vodenja knjižnice";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.Menu_Load);
            this.tabControl.ResumeLayout(false);
            this.tabHome.ResumeLayout(false);
            this.tabBooks.ResumeLayout(false);
            this.tabRezervation.ResumeLayout(false);
            this.tabBorrow.ResumeLayout(false);
            this.tabCatalog.ResumeLayout(false);
            this.tabUsers.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabHome;
        private System.Windows.Forms.TabPage tabBooks;
        private System.Windows.Forms.TabPage tabRezervation;
        private System.Windows.Forms.TabPage tabBorrow;
        private System.Windows.Forms.TabPage tabCatalog;
        private System.Windows.Forms.TabPage tabUsers;
        private SistemVodenjaKnjiznice.Forms.UserControls.HomeUserControl homeUserControl1;
        private SistemVodenjaKnjiznice.Forms.UserControls.BooksUserControl booksUserControl1;
        private SistemVodenjaKnjiznice.Forms.UserControls.RezervationUserControl rezervationUserControl1;
        private SistemVodenjaKnjiznice.Forms.UserControls.BorrowUserControl borrowUserControl1;
        private SistemVodenjaKnjiznice.Forms.UserControls.CatalogUserControl catalogUserControl1;
        private SistemVodenjaKnjiznice.Forms.UserControls.UsersUserControl usersUserControl1;
    }
}