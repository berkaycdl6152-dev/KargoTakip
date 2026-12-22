namespace KargoTakip
{
    partial class FrmSorgula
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTakip = new Label();
            txtTakipNo = new TextBox();
            btnSorgula = new Button();
            lblBilgi = new Label();
            dgvHareket = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHareket).BeginInit();
            SuspendLayout();
            // 
            // lblTakip
            // 
            lblTakip.AutoSize = true;
            lblTakip.ForeColor = Color.Transparent;
            lblTakip.Location = new Point(20, 23);
            lblTakip.Name = "lblTakip";
            lblTakip.Size = new Size(73, 23);
            lblTakip.TabIndex = 0;
            lblTakip.Text = "Takip no";
            // 
            // txtTakipNo
            // 
            txtTakipNo.Location = new Point(110, 20);
            txtTakipNo.MaxLength = 10;
            txtTakipNo.Name = "txtTakipNo";
            txtTakipNo.Size = new Size(220, 30);
            txtTakipNo.TabIndex = 0;
            // 
            // btnSorgula
            // 
            btnSorgula.BackColor = Color.FromArgb(23, 50, 77);
            btnSorgula.FlatStyle = FlatStyle.Flat;
            btnSorgula.ForeColor = Color.White;
            btnSorgula.Location = new Point(345, 17);
            btnSorgula.Name = "btnSorgula";
            btnSorgula.Size = new Size(110, 33);
            btnSorgula.TabIndex = 1;
            btnSorgula.Text = "Sorgula";
            btnSorgula.UseVisualStyleBackColor = false;
            btnSorgula.Click += btnSorgula_Click;
            // 
            // lblBilgi
            // 
            lblBilgi.BackColor = Color.White;
            lblBilgi.BorderStyle = BorderStyle.FixedSingle;
            lblBilgi.Location = new Point(20, 65);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(885, 140);
            lblBilgi.TabIndex = 2;
            // 
            // dgvHareket
            // 
            dgvHareket.AllowUserToAddRows = false;
            dgvHareket.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(244, 246, 249);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(38, 52, 69);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(244, 249, 249);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(38, 52, 69);
            dgvHareket.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvHareket.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHareket.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(23, 43, 69);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvHareket.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvHareket.ColumnHeadersHeight = 40;
            dgvHareket.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(38, 52, 69);
            dataGridViewCellStyle3.Padding = new Padding(5);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(244, 246, 249);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(38, 52, 69);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvHareket.DefaultCellStyle = dataGridViewCellStyle3;
            dgvHareket.GridColor = Color.FromArgb(220, 226, 233);
            dgvHareket.Location = new Point(20, 215);
            dgvHareket.Name = "dgvHareket";
            dgvHareket.ReadOnly = true;
            dgvHareket.RowHeadersVisible = false;
            dgvHareket.RowHeadersWidth = 51;
            dgvHareket.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHareket.RowTemplate.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dgvHareket.RowTemplate.DefaultCellStyle.Padding = new Padding(5);
            dgvHareket.RowTemplate.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvHareket.RowTemplate.Height = 35;
            dgvHareket.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHareket.Size = new Size(885, 260);
            dgvHareket.TabIndex = 2;
            // 
            // FrmSorgula
            // 
            AcceptButton = btnSorgula;
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(23, 43, 69);
            ClientSize = new Size(917, 495);
            Controls.Add(lblTakip);
            Controls.Add(txtTakipNo);
            Controls.Add(btnSorgula);
            Controls.Add(lblBilgi);
            Controls.Add(dgvHareket);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmSorgula";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kargo sorgulama";
            ((System.ComponentModel.ISupportInitialize)dgvHareket).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTakip;
        private System.Windows.Forms.TextBox txtTakipNo;
        private System.Windows.Forms.Button btnSorgula;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.DataGridView dgvHareket;
    }
}