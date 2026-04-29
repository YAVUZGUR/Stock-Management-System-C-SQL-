using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StokTakipSistemi
{
    public partial class Form1 : Form
    {
       
      
        string baglantiMetni = @"Data Source=.\SQLEXPRESS;Initial Catalog=StokTakipDB;Integrated Security=True";
        int secilenId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Urunler ORDER BY UrunID DESC", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private bool AlanlarDogruMu()
        {
            if (txtUrunAdi.Text.Trim() == "" || txtKategori.Text.Trim() == "" || txtStok.Text.Trim() == "" || txtFiyat.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return false;
            }

            if (!int.TryParse(txtStok.Text, out _))
            {
                MessageBox.Show("Stok sayısal olmalıdır.");
                return false;
            }

            if (!decimal.TryParse(txtFiyat.Text, out _))
            {
                MessageBox.Show("Fiyat sayısal olmalıdır. Örnek: 150 veya 150,50");
                return false;
            }

            return true;
        }

        private void Temizle()
        {
            txtUrunAdi.Clear();
            txtKategori.Clear();
            txtStok.Clear();
            txtFiyat.Clear();
            txtArama.Clear();
            secilenId = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!AlanlarDogruMu()) return;

            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO Urunler (UrunAdi, Kategori, Stok, Fiyat) VALUES (@ad, @kategori, @stok, @fiyat)", baglanti);
                komut.Parameters.AddWithValue("@ad", txtUrunAdi.Text.Trim());
                komut.Parameters.AddWithValue("@kategori", txtKategori.Text.Trim());
                komut.Parameters.AddWithValue("@stok", int.Parse(txtStok.Text));
                komut.Parameters.AddWithValue("@fiyat", decimal.Parse(txtFiyat.Text));
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Ürün eklendi.");
            Temizle();
            Listele();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Güncellemek için tablodan bir ürün seçin.");
                return;
            }

            if (!AlanlarDogruMu()) return;

            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE Urunler SET UrunAdi=@ad, Kategori=@kategori, Stok=@stok, Fiyat=@fiyat WHERE UrunID=@id", baglanti);
                komut.Parameters.AddWithValue("@ad", txtUrunAdi.Text.Trim());
                komut.Parameters.AddWithValue("@kategori", txtKategori.Text.Trim());
                komut.Parameters.AddWithValue("@stok", int.Parse(txtStok.Text));
                komut.Parameters.AddWithValue("@fiyat", decimal.Parse(txtFiyat.Text));
                komut.Parameters.AddWithValue("@id", secilenId);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Ürün güncellendi.");
            Temizle();
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Silmek için tablodan bir ürün seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili ürünü silmek istiyor musunuz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("DELETE FROM Urunler WHERE UrunID=@id", baglanti);
                komut.Parameters.AddWithValue("@id", secilenId);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Ürün silindi.");
            Temizle();
            Listele();
        }

        private void btnSatis_Click(object sender, EventArgs e)
        {
            if (secilenId == 0)
            {
                MessageBox.Show("Satış yapmak için tablodan bir ürün seçin.");
                return;
            }

            int mevcutStok = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Stok"].Value);
            if (mevcutStok <= 0)
            {
                MessageBox.Show("Bu ürünün stoğu kalmadı.");
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE Urunler SET Stok = Stok - 1 WHERE UrunID=@id", baglanti);
                komut.Parameters.AddWithValue("@id", secilenId);
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Satış yapıldı. Stok 1 adet azaldı.");
            Listele();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Urunler WHERE UrunAdi LIKE @arama OR Kategori LIKE @arama", baglanti);
                da.SelectCommand.Parameters.AddWithValue("@arama", "%" + txtArama.Text.Trim() + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];
            secilenId = Convert.ToInt32(satir.Cells["UrunID"].Value);
            txtUrunAdi.Text = satir.Cells["UrunAdi"].Value.ToString();
            txtKategori.Text = satir.Cells["Kategori"].Value.ToString();
            txtStok.Text = satir.Cells["Stok"].Value.ToString();
            txtFiyat.Text = satir.Cells["Fiyat"].Value.ToString();
        }
    }
}
