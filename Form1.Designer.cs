namespace StokTakipSistemi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.TextBox txtKategori;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnSatis;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Label lblBaslik;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.txtKategori = new System.Windows.Forms.TextBox();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.lblKategori = new System.Windows.Forms.Label();
            this.lblStok = new System.Windows.Forms.Label();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.lblArama = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnSatis = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(22, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(256, 32);
            this.lblBaslik.Text = "Stok Takip Sistemi";
            // 
            // labels and textboxes
            // 
            this.lblUrunAdi.Location = new System.Drawing.Point(25, 75);
            this.lblUrunAdi.Size = new System.Drawing.Size(100, 23);
            this.lblUrunAdi.Text = "Ürün Adı";
            this.txtUrunAdi.Location = new System.Drawing.Point(130, 72);
            this.txtUrunAdi.Size = new System.Drawing.Size(180, 23);

            this.lblKategori.Location = new System.Drawing.Point(25, 112);
            this.lblKategori.Size = new System.Drawing.Size(100, 23);
            this.lblKategori.Text = "Kategori";
            this.txtKategori.Location = new System.Drawing.Point(130, 109);
            this.txtKategori.Size = new System.Drawing.Size(180, 23);

            this.lblStok.Location = new System.Drawing.Point(25, 149);
            this.lblStok.Size = new System.Drawing.Size(100, 23);
            this.lblStok.Text = "Stok";
            this.txtStok.Location = new System.Drawing.Point(130, 146);
            this.txtStok.Size = new System.Drawing.Size(180, 23);

            this.lblFiyat.Location = new System.Drawing.Point(25, 186);
            this.lblFiyat.Size = new System.Drawing.Size(100, 23);
            this.lblFiyat.Text = "Fiyat";
            this.txtFiyat.Location = new System.Drawing.Point(130, 183);
            this.txtFiyat.Size = new System.Drawing.Size(180, 23);

            this.lblArama.Location = new System.Drawing.Point(350, 75);
            this.lblArama.Size = new System.Drawing.Size(100, 23);
            this.lblArama.Text = "Ürün Ara";
            this.txtArama.Location = new System.Drawing.Point(425, 72);
            this.txtArama.Size = new System.Drawing.Size(180, 23);
            // 
            // buttons
            // 
            this.btnEkle.Location = new System.Drawing.Point(30, 235);
            this.btnEkle.Size = new System.Drawing.Size(100, 35);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnListele.Location = new System.Drawing.Point(140, 235);
            this.btnListele.Size = new System.Drawing.Size(100, 35);
            this.btnListele.Text = "Listele";
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            this.btnGuncelle.Location = new System.Drawing.Point(250, 235);
            this.btnGuncelle.Size = new System.Drawing.Size(100, 35);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.Location = new System.Drawing.Point(360, 235);
            this.btnSil.Size = new System.Drawing.Size(100, 35);
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnSatis.Location = new System.Drawing.Point(470, 235);
            this.btnSatis.Size = new System.Drawing.Size(120, 35);
            this.btnSatis.Text = "Satış Yap";
            this.btnSatis.Click += new System.EventHandler(this.btnSatis_Click);

            this.btnAra.Location = new System.Drawing.Point(615, 68);
            this.btnAra.Size = new System.Drawing.Size(90, 30);
            this.btnAra.Text = "Ara";
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Location = new System.Drawing.Point(30, 295);
            this.dataGridView1.Size = new System.Drawing.Size(745, 300);
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(810, 625);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblUrunAdi);
            this.Controls.Add(this.txtUrunAdi);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.txtKategori);
            this.Controls.Add(this.lblStok);
            this.Controls.Add(this.txtStok);
            this.Controls.Add(this.lblFiyat);
            this.Controls.Add(this.txtFiyat);
            this.Controls.Add(this.lblArama);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnSatis);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stok Takip Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
