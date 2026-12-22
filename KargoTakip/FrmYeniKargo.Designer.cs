namespace KargoTakip
{
    partial class FrmYeniKargo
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
            this.grpGonderici = new System.Windows.Forms.GroupBox();
            this.lblGAd = new System.Windows.Forms.Label();
            this.txtGAd = new System.Windows.Forms.TextBox();
            this.lblGTel = new System.Windows.Forms.Label();
            this.txtGTel = new System.Windows.Forms.TextBox();
            this.lblGIl = new System.Windows.Forms.Label();
            this.txtGIl = new System.Windows.Forms.TextBox();
            this.lblGIlce = new System.Windows.Forms.Label();
            this.txtGIlce = new System.Windows.Forms.TextBox();
            this.lblGAdres = new System.Windows.Forms.Label();
            this.txtGAdres = new System.Windows.Forms.TextBox();
            this.grpAlici = new System.Windows.Forms.GroupBox();
            this.lblAAd = new System.Windows.Forms.Label();
            this.txtAAd = new System.Windows.Forms.TextBox();
            this.lblATel = new System.Windows.Forms.Label();
            this.txtATel = new System.Windows.Forms.TextBox();
            this.lblAIl = new System.Windows.Forms.Label();
            this.txtAIl = new System.Windows.Forms.TextBox();
            this.lblAIlce = new System.Windows.Forms.Label();
            this.txtAIlce = new System.Windows.Forms.TextBox();
            this.lblAAdres = new System.Windows.Forms.Label();
            this.txtAAdres = new System.Windows.Forms.TextBox();
            this.grpKargo = new System.Windows.Forms.GroupBox();
            this.lblSube = new System.Windows.Forms.Label();
            this.cmbSube = new System.Windows.Forms.ComboBox();
            this.lblOdeme = new System.Windows.Forms.Label();
            this.cmbOdeme = new System.Windows.Forms.ComboBox();
            this.lblAgirlik = new System.Windows.Forms.Label();
            this.numAgirlik = new System.Windows.Forms.NumericUpDown();
            this.lblDesi = new System.Windows.Forms.Label();
            this.numDesi = new System.Windows.Forms.NumericUpDown();
            this.lblUcret = new System.Windows.Forms.Label();
            this.numUcret = new System.Windows.Forms.NumericUpDown();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.grpGonderici.SuspendLayout();
            this.grpAlici.SuspendLayout();
            this.grpKargo.SuspendLayout();
            this.SuspendLayout();
            // grpGonderici
            this.grpGonderici.Text = "Gönderici";
            this.grpGonderici.Location = new System.Drawing.Point(20, 15);
            this.grpGonderici.Name = "grpGonderici";
            this.grpGonderici.TabIndex = 0;
            this.grpGonderici.Size = new System.Drawing.Size(350, 290);
            this.grpGonderici.Controls.Add(this.lblGAd);
            this.grpGonderici.Controls.Add(this.txtGAd);
            this.grpGonderici.Controls.Add(this.lblGTel);
            this.grpGonderici.Controls.Add(this.txtGTel);
            this.grpGonderici.Controls.Add(this.lblGIl);
            this.grpGonderici.Controls.Add(this.txtGIl);
            this.grpGonderici.Controls.Add(this.lblGIlce);
            this.grpGonderici.Controls.Add(this.txtGIlce);
            this.grpGonderici.Controls.Add(this.lblGAdres);
            this.grpGonderici.Controls.Add(this.txtGAdres);
            // lblGAd
            this.lblGAd.Text = "Ad soyad";
            this.lblGAd.Location = new System.Drawing.Point(15, 33);
            this.lblGAd.Name = "lblGAd";
            this.lblGAd.TabIndex = 1;
            this.lblGAd.AutoSize = true;
            // txtGAd
            this.txtGAd.MaxLength = 100;
            this.txtGAd.Location = new System.Drawing.Point(110, 30);
            this.txtGAd.Name = "txtGAd";
            this.txtGAd.TabIndex = 2;
            this.txtGAd.Size = new System.Drawing.Size(220, 27);
            // lblGTel
            this.lblGTel.Text = "Telefon";
            this.lblGTel.Location = new System.Drawing.Point(15, 71);
            this.lblGTel.Name = "lblGTel";
            this.lblGTel.TabIndex = 3;
            this.lblGTel.AutoSize = true;
            // txtGTel
            this.txtGTel.MaxLength = 15;
            this.txtGTel.Location = new System.Drawing.Point(110, 68);
            this.txtGTel.Name = "txtGTel";
            this.txtGTel.TabIndex = 4;
            this.txtGTel.Size = new System.Drawing.Size(220, 27);
            // lblGIl
            this.lblGIl.Text = "İl";
            this.lblGIl.Location = new System.Drawing.Point(15, 109);
            this.lblGIl.Name = "lblGIl";
            this.lblGIl.TabIndex = 5;
            this.lblGIl.AutoSize = true;
            // txtGIl
            this.txtGIl.MaxLength = 50;
            this.txtGIl.Location = new System.Drawing.Point(110, 106);
            this.txtGIl.Name = "txtGIl";
            this.txtGIl.TabIndex = 6;
            this.txtGIl.Size = new System.Drawing.Size(220, 27);
            // lblGIlce
            this.lblGIlce.Text = "İlçe";
            this.lblGIlce.Location = new System.Drawing.Point(15, 147);
            this.lblGIlce.Name = "lblGIlce";
            this.lblGIlce.TabIndex = 7;
            this.lblGIlce.AutoSize = true;
            // txtGIlce
            this.txtGIlce.MaxLength = 50;
            this.txtGIlce.Location = new System.Drawing.Point(110, 144);
            this.txtGIlce.Name = "txtGIlce";
            this.txtGIlce.TabIndex = 8;
            this.txtGIlce.Size = new System.Drawing.Size(220, 27);
            // lblGAdres
            this.lblGAdres.Text = "Adres";
            this.lblGAdres.Location = new System.Drawing.Point(15, 185);
            this.lblGAdres.Name = "lblGAdres";
            this.lblGAdres.TabIndex = 9;
            this.lblGAdres.AutoSize = true;
            // txtGAdres
            this.txtGAdres.MaxLength = 250;
            this.txtGAdres.Multiline = true;
            this.txtGAdres.Location = new System.Drawing.Point(110, 182);
            this.txtGAdres.Name = "txtGAdres";
            this.txtGAdres.TabIndex = 10;
            this.txtGAdres.Size = new System.Drawing.Size(220, 80);
            // grpAlici
            this.grpAlici.Text = "Alıcı";
            this.grpAlici.Location = new System.Drawing.Point(390, 15);
            this.grpAlici.Name = "grpAlici";
            this.grpAlici.TabIndex = 11;
            this.grpAlici.Size = new System.Drawing.Size(350, 290);
            this.grpAlici.Controls.Add(this.lblAAd);
            this.grpAlici.Controls.Add(this.txtAAd);
            this.grpAlici.Controls.Add(this.lblATel);
            this.grpAlici.Controls.Add(this.txtATel);
            this.grpAlici.Controls.Add(this.lblAIl);
            this.grpAlici.Controls.Add(this.txtAIl);
            this.grpAlici.Controls.Add(this.lblAIlce);
            this.grpAlici.Controls.Add(this.txtAIlce);
            this.grpAlici.Controls.Add(this.lblAAdres);
            this.grpAlici.Controls.Add(this.txtAAdres);
            // lblAAd
            this.lblAAd.Text = "Ad soyad";
            this.lblAAd.Location = new System.Drawing.Point(15, 33);
            this.lblAAd.Name = "lblAAd";
            this.lblAAd.TabIndex = 12;
            this.lblAAd.AutoSize = true;
            // txtAAd
            this.txtAAd.MaxLength = 100;
            this.txtAAd.Location = new System.Drawing.Point(110, 30);
            this.txtAAd.Name = "txtAAd";
            this.txtAAd.TabIndex = 13;
            this.txtAAd.Size = new System.Drawing.Size(220, 27);
            // lblATel
            this.lblATel.Text = "Telefon";
            this.lblATel.Location = new System.Drawing.Point(15, 71);
            this.lblATel.Name = "lblATel";
            this.lblATel.TabIndex = 14;
            this.lblATel.AutoSize = true;
            // txtATel
            this.txtATel.MaxLength = 15;
            this.txtATel.Location = new System.Drawing.Point(110, 68);
            this.txtATel.Name = "txtATel";
            this.txtATel.TabIndex = 15;
            this.txtATel.Size = new System.Drawing.Size(220, 27);
            // lblAIl
            this.lblAIl.Text = "İl";
            this.lblAIl.Location = new System.Drawing.Point(15, 109);
            this.lblAIl.Name = "lblAIl";
            this.lblAIl.TabIndex = 16;
            this.lblAIl.AutoSize = true;
            // txtAIl
            this.txtAIl.MaxLength = 50;
            this.txtAIl.Location = new System.Drawing.Point(110, 106);
            this.txtAIl.Name = "txtAIl";
            this.txtAIl.TabIndex = 17;
            this.txtAIl.Size = new System.Drawing.Size(220, 27);
            // lblAIlce
            this.lblAIlce.Text = "İlçe";
            this.lblAIlce.Location = new System.Drawing.Point(15, 147);
            this.lblAIlce.Name = "lblAIlce";
            this.lblAIlce.TabIndex = 18;
            this.lblAIlce.AutoSize = true;
            // txtAIlce
            this.txtAIlce.MaxLength = 50;
            this.txtAIlce.Location = new System.Drawing.Point(110, 144);
            this.txtAIlce.Name = "txtAIlce";
            this.txtAIlce.TabIndex = 19;
            this.txtAIlce.Size = new System.Drawing.Size(220, 27);
            // lblAAdres
            this.lblAAdres.Text = "Adres";
            this.lblAAdres.Location = new System.Drawing.Point(15, 185);
            this.lblAAdres.Name = "lblAAdres";
            this.lblAAdres.TabIndex = 20;
            this.lblAAdres.AutoSize = true;
            // txtAAdres
            this.txtAAdres.MaxLength = 250;
            this.txtAAdres.Multiline = true;
            this.txtAAdres.Location = new System.Drawing.Point(110, 182);
            this.txtAAdres.Name = "txtAAdres";
            this.txtAAdres.TabIndex = 21;
            this.txtAAdres.Size = new System.Drawing.Size(220, 80);
            // grpKargo
            this.grpKargo.Text = "Kargo bilgileri";
            this.grpKargo.Location = new System.Drawing.Point(20, 315);
            this.grpKargo.Name = "grpKargo";
            this.grpKargo.TabIndex = 22;
            this.grpKargo.Size = new System.Drawing.Size(720, 115);
            this.grpKargo.Controls.Add(this.lblSube);
            this.grpKargo.Controls.Add(this.cmbSube);
            this.grpKargo.Controls.Add(this.lblOdeme);
            this.grpKargo.Controls.Add(this.cmbOdeme);
            this.grpKargo.Controls.Add(this.lblAgirlik);
            this.grpKargo.Controls.Add(this.numAgirlik);
            this.grpKargo.Controls.Add(this.lblDesi);
            this.grpKargo.Controls.Add(this.numDesi);
            this.grpKargo.Controls.Add(this.lblUcret);
            this.grpKargo.Controls.Add(this.numUcret);
            // lblSube
            this.lblSube.Text = "Varış şubesi";
            this.lblSube.Location = new System.Drawing.Point(15, 33);
            this.lblSube.Name = "lblSube";
            this.lblSube.TabIndex = 23;
            this.lblSube.AutoSize = true;
            // cmbSube
            this.cmbSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSube.Location = new System.Drawing.Point(120, 30);
            this.cmbSube.Name = "cmbSube";
            this.cmbSube.TabIndex = 24;
            this.cmbSube.Size = new System.Drawing.Size(220, 27);
            // lblOdeme
            this.lblOdeme.Text = "Ödeme tipi";
            this.lblOdeme.Location = new System.Drawing.Point(385, 33);
            this.lblOdeme.Name = "lblOdeme";
            this.lblOdeme.TabIndex = 25;
            this.lblOdeme.AutoSize = true;
            // cmbOdeme
            this.cmbOdeme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdeme.Items.AddRange(new object[] { "Gönderici Ödemeli", "Alıcı Ödemeli" });
            this.cmbOdeme.Location = new System.Drawing.Point(480, 30);
            this.cmbOdeme.Name = "cmbOdeme";
            this.cmbOdeme.TabIndex = 26;
            this.cmbOdeme.Size = new System.Drawing.Size(220, 27);
            // lblAgirlik
            this.lblAgirlik.Text = "Ağırlık (kg)";
            this.lblAgirlik.Location = new System.Drawing.Point(15, 73);
            this.lblAgirlik.Name = "lblAgirlik";
            this.lblAgirlik.TabIndex = 27;
            this.lblAgirlik.AutoSize = true;
            // numAgirlik
            this.numAgirlik.DecimalPlaces = 2;
            this.numAgirlik.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numAgirlik.Location = new System.Drawing.Point(120, 70);
            this.numAgirlik.Name = "numAgirlik";
            this.numAgirlik.TabIndex = 28;
            this.numAgirlik.Size = new System.Drawing.Size(90, 27);
            // lblDesi
            this.lblDesi.Text = "Desi";
            this.lblDesi.Location = new System.Drawing.Point(230, 73);
            this.lblDesi.Name = "lblDesi";
            this.lblDesi.TabIndex = 29;
            this.lblDesi.AutoSize = true;
            // numDesi
            this.numDesi.DecimalPlaces = 2;
            this.numDesi.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numDesi.Location = new System.Drawing.Point(280, 70);
            this.numDesi.Name = "numDesi";
            this.numDesi.TabIndex = 30;
            this.numDesi.Size = new System.Drawing.Size(80, 27);
            // lblUcret
            this.lblUcret.Text = "Ücret (TL)";
            this.lblUcret.Location = new System.Drawing.Point(385, 73);
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.TabIndex = 31;
            this.lblUcret.AutoSize = true;
            // numUcret
            this.numUcret.DecimalPlaces = 2;
            this.numUcret.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numUcret.Location = new System.Drawing.Point(480, 70);
            this.numUcret.Name = "numUcret";
            this.numUcret.TabIndex = 32;
            this.numUcret.Size = new System.Drawing.Size(120, 27);
            // btnKaydet
            this.btnKaydet.Text = "Kargoyu kaydet";
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(217, 84, 10);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            this.btnKaydet.Location = new System.Drawing.Point(540, 445);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.TabIndex = 33;
            this.btnKaydet.Size = new System.Drawing.Size(200, 44);
            // FrmYeniKargo
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 505);
            this.Controls.Add(this.grpGonderici);
            this.Controls.Add(this.grpAlici);
            this.Controls.Add(this.grpKargo);
            this.Controls.Add(this.btnKaydet);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmYeniKargo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yeni kargo kaydı";
            this.grpGonderici.ResumeLayout(false);
            this.grpGonderici.PerformLayout();
            this.grpAlici.ResumeLayout(false);
            this.grpAlici.PerformLayout();
            this.grpKargo.ResumeLayout(false);
            this.grpKargo.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.GroupBox grpGonderici;
        private System.Windows.Forms.Label lblGAd;
        private System.Windows.Forms.TextBox txtGAd;
        private System.Windows.Forms.Label lblGTel;
        private System.Windows.Forms.TextBox txtGTel;
        private System.Windows.Forms.Label lblGIl;
        private System.Windows.Forms.TextBox txtGIl;
        private System.Windows.Forms.Label lblGIlce;
        private System.Windows.Forms.TextBox txtGIlce;
        private System.Windows.Forms.Label lblGAdres;
        private System.Windows.Forms.TextBox txtGAdres;
        private System.Windows.Forms.GroupBox grpAlici;
        private System.Windows.Forms.Label lblAAd;
        private System.Windows.Forms.TextBox txtAAd;
        private System.Windows.Forms.Label lblATel;
        private System.Windows.Forms.TextBox txtATel;
        private System.Windows.Forms.Label lblAIl;
        private System.Windows.Forms.TextBox txtAIl;
        private System.Windows.Forms.Label lblAIlce;
        private System.Windows.Forms.TextBox txtAIlce;
        private System.Windows.Forms.Label lblAAdres;
        private System.Windows.Forms.TextBox txtAAdres;
        private System.Windows.Forms.GroupBox grpKargo;
        private System.Windows.Forms.Label lblSube;
        private System.Windows.Forms.ComboBox cmbSube;
        private System.Windows.Forms.Label lblOdeme;
        private System.Windows.Forms.ComboBox cmbOdeme;
        private System.Windows.Forms.Label lblAgirlik;
        private System.Windows.Forms.NumericUpDown numAgirlik;
        private System.Windows.Forms.Label lblDesi;
        private System.Windows.Forms.NumericUpDown numDesi;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.NumericUpDown numUcret;
        private System.Windows.Forms.Button btnKaydet;
    }
}