namespace KargoTakip
{
    partial class FrmGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGiris));
            pnlSol = new Panel();
            pnlEtiket = new Panel();
            lblAlt = new Label();
            lblGiris = new Label();
            lblKullanici = new Label();
            txtKullanici = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            chkGoster = new CheckBox();
            btnGiris = new Button();
            lblHata = new Label();
            pictureBox1 = new PictureBox();
            pnlSol.SuspendLayout();
            pnlEtiket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlSol
            // 
            pnlSol.BackColor = Color.FromArgb(23, 43, 69);
            pnlSol.Controls.Add(pnlEtiket);
            pnlSol.Location = new Point(0, 0);
            pnlSol.Margin = new Padding(4);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(375, 525);
            pnlSol.TabIndex = 0;
            // 
            // pnlEtiket
            // 
            pnlEtiket.BackColor = Color.FromArgb(23, 43, 69);
            pnlEtiket.Controls.Add(pictureBox1);
            pnlEtiket.Location = new Point(44, 13);
            pnlEtiket.Margin = new Padding(4);
            pnlEtiket.Name = "pnlEtiket";
            pnlEtiket.Size = new Size(288, 487);
            pnlEtiket.TabIndex = 0;
            // 
            // lblAlt
            // 
            lblAlt.AutoSize = true;
            lblAlt.Font = new Font("Segoe UI", 10F);
            lblAlt.ForeColor = Color.FromArgb(23, 50, 77);
            lblAlt.Location = new Point(559, 96);
            lblAlt.Margin = new Padding(4, 0, 4, 0);
            lblAlt.Name = "lblAlt";
            lblAlt.Size = new Size(158, 23);
            lblAlt.TabIndex = 1;
            lblAlt.Text = "Şube personel girişi";
            // 
            // lblGiris
            // 
            lblGiris.AutoSize = true;
            lblGiris.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGiris.ForeColor = Color.FromArgb(23, 50, 77);
            lblGiris.Location = new Point(559, 41);
            lblGiris.Margin = new Padding(4, 0, 4, 0);
            lblGiris.Name = "lblGiris";
            lblGiris.Size = new Size(159, 46);
            lblGiris.TabIndex = 1;
            lblGiris.Text = "Giriş yap";
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Font = new Font("Segoe UI", 10F);
            lblKullanici.ForeColor = Color.FromArgb(23, 50, 77);
            lblKullanici.Location = new Point(452, 152);
            lblKullanici.Margin = new Padding(4, 0, 4, 0);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(101, 23);
            lblKullanici.TabIndex = 2;
            lblKullanici.Text = "Kullanıcı adı";
            // 
            // txtKullanici
            // 
            txtKullanici.Font = new Font("Segoe UI", 12F);
            txtKullanici.Location = new Point(456, 182);
            txtKullanici.Margin = new Padding(4);
            txtKullanici.MaxLength = 50;
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(374, 34);
            txtKullanici.TabIndex = 0;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 10F);
            lblSifre.ForeColor = Color.FromArgb(23, 50, 77);
            lblSifre.Location = new Point(452, 240);
            lblSifre.Margin = new Padding(4, 0, 4, 0);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(43, 23);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.Font = new Font("Segoe UI", 12F);
            txtSifre.Location = new Point(456, 270);
            txtSifre.Margin = new Padding(4);
            txtSifre.MaxLength = 50;
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(374, 34);
            txtSifre.TabIndex = 1;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // chkGoster
            // 
            chkGoster.AutoSize = true;
            chkGoster.Location = new Point(456, 316);
            chkGoster.Margin = new Padding(4);
            chkGoster.Name = "chkGoster";
            chkGoster.Size = new Size(118, 24);
            chkGoster.TabIndex = 2;
            chkGoster.Text = "Şifreyi göster";
            chkGoster.CheckedChanged += chkGoster_CheckedChanged;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.FromArgb(230, 107, 32);
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(456, 362);
            btnGiris.Margin = new Padding(4);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(375, 55);
            btnGiris.TabIndex = 3;
            btnGiris.Text = "Giriş yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += GirisYap;
            // 
            // lblHata
            // 
            lblHata.ForeColor = Color.Firebrick;
            lblHata.Location = new Point(452, 431);
            lblHata.Margin = new Padding(4, 0, 4, 0);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(388, 50);
            lblHata.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(282, 428);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // FrmGiris
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(882, 513);
            Controls.Add(pnlSol);
            Controls.Add(lblAlt);
            Controls.Add(lblGiris);
            Controls.Add(lblKullanici);
            Controls.Add(txtKullanici);
            Controls.Add(lblSifre);
            Controls.Add(txtSifre);
            Controls.Add(chkGoster);
            Controls.Add(btnGiris);
            Controls.Add(lblHata);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kargo Takip - Giriş";
            pnlSol.ResumeLayout(false);
            pnlEtiket.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Panel pnlEtiket;
        private System.Windows.Forms.Label lblAlt;
        private System.Windows.Forms.Label lblGiris;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.CheckBox chkGoster;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label lblHata;
        private PictureBox pictureBox1;
    }
}