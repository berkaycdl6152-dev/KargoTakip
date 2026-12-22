namespace KargoTakip
{
    partial class FrmDurum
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
            this.lblTakip = new System.Windows.Forms.Label();
            this.txtTakipNo = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblSube = new System.Windows.Forms.Label();
            this.cmbSube = new System.Windows.Forms.ComboBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTakip
            this.lblTakip.Text = "Takip no";
            this.lblTakip.Location = new System.Drawing.Point(20, 28);
            this.lblTakip.Name = "lblTakip";
            this.lblTakip.TabIndex = 0;
            this.lblTakip.AutoSize = true;
            // txtTakipNo
            this.txtTakipNo.MaxLength = 10;
            this.txtTakipNo.Location = new System.Drawing.Point(140, 25);
            this.txtTakipNo.Name = "txtTakipNo";
            this.txtTakipNo.TabIndex = 1;
            this.txtTakipNo.Size = new System.Drawing.Size(280, 27);
            // lblDurum
            this.lblDurum.Text = "Yeni durum";
            this.lblDurum.Location = new System.Drawing.Point(20, 73);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.TabIndex = 2;
            this.lblDurum.AutoSize = true;
            // cmbDurum
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(140, 70);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.TabIndex = 3;
            this.cmbDurum.Size = new System.Drawing.Size(280, 27);
            // lblSube
            this.lblSube.Text = "İşlem şubesi";
            this.lblSube.Location = new System.Drawing.Point(20, 118);
            this.lblSube.Name = "lblSube";
            this.lblSube.TabIndex = 4;
            this.lblSube.AutoSize = true;
            // cmbSube
            this.cmbSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSube.Location = new System.Drawing.Point(140, 115);
            this.cmbSube.Name = "cmbSube";
            this.cmbSube.TabIndex = 5;
            this.cmbSube.Size = new System.Drawing.Size(280, 27);
            // lblAciklama
            this.lblAciklama.Text = "Açıklama";
            this.lblAciklama.Location = new System.Drawing.Point(20, 163);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.TabIndex = 6;
            this.lblAciklama.AutoSize = true;
            // txtAciklama
            this.txtAciklama.MaxLength = 250;
            this.txtAciklama.Location = new System.Drawing.Point(140, 160);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.TabIndex = 7;
            this.txtAciklama.Size = new System.Drawing.Size(280, 27);
            // btnGuncelle
            this.btnGuncelle.Text = "Durumu güncelle";
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(217, 84, 10);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Location = new System.Drawing.Point(220, 215);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Size = new System.Drawing.Size(200, 40);
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.AcceptButton = this.btnGuncelle;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(440, 280);
            this.Controls.Add(this.lblTakip);
            this.Controls.Add(this.txtTakipNo);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.lblSube);
            this.Controls.Add(this.cmbSube);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.btnGuncelle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmDurum";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Durum güncelleme";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTakip;
        private System.Windows.Forms.TextBox txtTakipNo;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblSube;
        private System.Windows.Forms.ComboBox cmbSube;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnGuncelle;
    }
}