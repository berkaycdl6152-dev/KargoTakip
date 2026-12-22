namespace KargoTakip
{
    partial class FrmAnaMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.btnYeniKargo = new System.Windows.Forms.Button();
            this.btnSorgula = new System.Windows.Forms.Button();
            this.btnDurum = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();
            // pnlUst
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(23, 50, 77);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblKullanici);
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(720, 90);
            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(26, 24);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Kargo Takip";
            // lblKullanici
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKullanici.ForeColor = System.Drawing.Color.White;
            this.lblKullanici.Location = new System.Drawing.Point(390, 33);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(300, 24);
            this.lblKullanici.Text = "Kullanıcı (Rol)";
            this.lblKullanici.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // btnYeniKargo
            this.btnYeniKargo.BackColor = System.Drawing.Color.FromArgb(217, 84, 10);
            this.btnYeniKargo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniKargo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnYeniKargo.ForeColor = System.Drawing.Color.White;
            this.btnYeniKargo.Location = new System.Drawing.Point(30, 140);
            this.btnYeniKargo.Name = "btnYeniKargo";
            this.btnYeniKargo.Size = new System.Drawing.Size(206, 150);
            this.btnYeniKargo.TabIndex = 0;
            this.btnYeniKargo.Text = "Yeni kargo kaydı";
            this.btnYeniKargo.Click += new System.EventHandler(this.btnYeniKargo_Click);
            // btnSorgula
            this.btnSorgula.BackColor = System.Drawing.Color.FromArgb(23, 50, 77);
            this.btnSorgula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSorgula.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnSorgula.ForeColor = System.Drawing.Color.White;
            this.btnSorgula.Location = new System.Drawing.Point(257, 140);
            this.btnSorgula.Name = "btnSorgula";
            this.btnSorgula.Size = new System.Drawing.Size(206, 150);
            this.btnSorgula.TabIndex = 1;
            this.btnSorgula.Text = "Kargo sorgula";
            this.btnSorgula.Click += new System.EventHandler(this.btnSorgula_Click);
            // btnDurum
            this.btnDurum.BackColor = System.Drawing.Color.FromArgb(201, 162, 122);
            this.btnDurum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurum.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnDurum.ForeColor = System.Drawing.Color.FromArgb(23, 50, 77);
            this.btnDurum.Location = new System.Drawing.Point(484, 140);
            this.btnDurum.Name = "btnDurum";
            this.btnDurum.Size = new System.Drawing.Size(206, 150);
            this.btnDurum.TabIndex = 2;
            this.btnDurum.Text = "Durum güncelle";
            this.btnDurum.Click += new System.EventHandler(this.btnDurum_Click);
            // btnCikis
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.ForeColor = System.Drawing.Color.FromArgb(23, 50, 77);
            this.btnCikis.Location = new System.Drawing.Point(580, 360);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(110, 36);
            this.btnCikis.TabIndex = 3;
            this.btnCikis.Text = "Çıkış yap";
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // FrmAnaMenu
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(720, 420);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.btnYeniKargo);
            this.Controls.Add(this.btnSorgula);
            this.Controls.Add(this.btnDurum);
            this.Controls.Add(this.btnCikis);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kargo Takip - Ana menü";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Button btnYeniKargo;
        private System.Windows.Forms.Button btnSorgula;
        private System.Windows.Forms.Button btnDurum;
        private System.Windows.Forms.Button btnCikis;
    }
}