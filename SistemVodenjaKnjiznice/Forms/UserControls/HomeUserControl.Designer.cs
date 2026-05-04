namespace SistemVodenjaKnjiznice.Forms.UserControls
{
    partial class HomeUserControl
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblExtra = new System.Windows.Forms.Label();
            this.separatorUser = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblAppDesc = new System.Windows.Forms.Label();
            this.separatorApp = new System.Windows.Forms.Label();
            this.lblLibraryTitle = new System.Windows.Forms.Label();
            this.lblLibraryDesc = new System.Windows.Forms.Label();
            this.lblUserTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblWelcome.Location = new System.Drawing.Point(40, 40);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(200, 30);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Dobrodošel!";
            // 
            // lblUserTitle
            // 
            this.lblUserTitle.AutoSize = true;
            this.lblUserTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblUserTitle.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblUserTitle.Location = new System.Drawing.Point(40, 90);
            this.lblUserTitle.Name = "lblUserTitle";
            this.lblUserTitle.Size = new System.Drawing.Size(80, 13);
            this.lblUserTitle.TabIndex = 1;
            this.lblUserTitle.Text = "VAŠI PODATKI";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblUsername.Location = new System.Drawing.Point(40, 115);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(150, 19);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Uporabniško ime:";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblRole.Location = new System.Drawing.Point(40, 140);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(50, 19);
            this.lblRole.TabIndex = 3;
            this.lblRole.Text = "Vloga:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblEmail.Location = new System.Drawing.Point(40, 165);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(60, 19);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "E-pošta:";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblPhone.Location = new System.Drawing.Point(40, 190);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(60, 19);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "Telefon:";
            // 
            // lblExtra
            // 
            this.lblExtra.AutoSize = true;
            this.lblExtra.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExtra.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblExtra.Location = new System.Drawing.Point(40, 215);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(60, 19);
            this.lblExtra.TabIndex = 6;
            this.lblExtra.Text = "";
            // 
            // separatorUser
            // 
            this.separatorUser.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.separatorUser.Location = new System.Drawing.Point(40, 250);
            this.separatorUser.Name = "separatorUser";
            this.separatorUser.Size = new System.Drawing.Size(600, 2);
            this.separatorUser.TabIndex = 7;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblAppTitle.Location = new System.Drawing.Point(40, 265);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(80, 13);
            this.lblAppTitle.TabIndex = 8;
            this.lblAppTitle.Text = "O APLIKACIJI";
            // 
            // lblAppDesc
            // 
            this.lblAppDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAppDesc.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblAppDesc.Location = new System.Drawing.Point(40, 288);
            this.lblAppDesc.Name = "lblAppDesc";
            this.lblAppDesc.Size = new System.Drawing.Size(600, 60);
            this.lblAppDesc.TabIndex = 9;
            this.lblAppDesc.Text = "Sistem vodenja knjižnice je aplikacija za upravljanje z izposojo knjig, rezervacijami in evidenco članov. Omogoča enostavno delo knjižničarjem in pregleden dostop članom.";
            // 
            // separatorApp
            // 
            this.separatorApp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.separatorApp.Location = new System.Drawing.Point(40, 365);
            this.separatorApp.Name = "separatorApp";
            this.separatorApp.Size = new System.Drawing.Size(600, 2);
            this.separatorApp.TabIndex = 10;
            // 
            // lblLibraryTitle
            // 
            this.lblLibraryTitle.AutoSize = true;
            this.lblLibraryTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblLibraryTitle.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblLibraryTitle.Location = new System.Drawing.Point(40, 380);
            this.lblLibraryTitle.Name = "lblLibraryTitle";
            this.lblLibraryTitle.Size = new System.Drawing.Size(80, 13);
            this.lblLibraryTitle.TabIndex = 11;
            this.lblLibraryTitle.Text = "O KNJIŽNICI";
            // 
            // lblLibraryDesc
            // 
            this.lblLibraryDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLibraryDesc.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblLibraryDesc.Location = new System.Drawing.Point(40, 403);
            this.lblLibraryDesc.Name = "lblLibraryDesc";
            this.lblLibraryDesc.Size = new System.Drawing.Size(600, 60);
            this.lblLibraryDesc.TabIndex = 12;
            this.lblLibraryDesc.Text = "Naša knjižnica ponuja širok izbor knjig iz različnih žanrov. Člani lahko izposojajo in rezervirajo knjige, rok izposoje je 14 dni z možnostjo podaljšanja.";
            // 
            // HomeUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblUserTitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.separatorUser);
            this.Controls.Add(this.lblAppTitle);
            this.Controls.Add(this.lblAppDesc);
            this.Controls.Add(this.separatorApp);
            this.Controls.Add(this.lblLibraryTitle);
            this.Controls.Add(this.lblLibraryDesc);
            this.Name = "HomeUserControl";
            this.Size = new System.Drawing.Size(1060, 554);
            this.Load += new System.EventHandler(this.HomeUserControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblUserTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.Label separatorUser;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppDesc;
        private System.Windows.Forms.Label separatorApp;
        private System.Windows.Forms.Label lblLibraryTitle;
        private System.Windows.Forms.Label lblLibraryDesc;
    }
}