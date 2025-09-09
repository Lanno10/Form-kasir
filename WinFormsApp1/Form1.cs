using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, int> makananPrices = new()
        {
            { "Sosis Bakar", 12000 },
            { "Indomie Goreng", 10000 },
            { "Batagor", 15000 },
            { "Mie ayam", 13000 },
            { "Bakso", 14000 }
        };

        private readonly Dictionary<string, int> minumanPrices = new()
        {
            { "Es Goyobod", 8000 },
            { "Es Teh/Teh Hangat", 5000 },
            { "Jus Jeruk", 9000 },
            { "Soda Gembira", 10000 },
            { "Air Putih", 3000 }
        };

        private int hargaMakanan = 0;
        private int hargaMinuman = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Isi combobox makanan
            Txtmakan.Items.Clear();
            foreach (var item in makananPrices.Keys)
                Txtmakan.Items.Add(item);

            // Isi combobox minuman
            Txtminum.Items.Clear();
            foreach (var item in minumanPrices.Keys)
                Txtminum.Items.Add(item);

            // Event combobox
            Txtmakan.SelectedIndexChanged += Txtmakan_SelectedIndexChanged;
            Txtminum.SelectedIndexChanged += Txtminum_SelectedIndexChanged;
        }

        private void Txtmakan_SelectedIndexChanged(object sender, EventArgs e)
        {
            hargaMakanan = Txtmakan.SelectedItem != null ? makananPrices[Txtmakan.SelectedItem.ToString()!] : 0;
            Txthargamakan.Text = hargaMakanan.ToString();
            UpdateTotal();
        }

        private void Txtminum_SelectedIndexChanged(object sender, EventArgs e)
        {
            hargaMinuman = Txtminum.SelectedItem != null ? minumanPrices[Txtminum.SelectedItem.ToString()!] : 0;
            Txthargaminum.Text = hargaMinuman.ToString();
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            int total = hargaMakanan + hargaMinuman;
            Txttotal.Text = total.ToString();
        }

        private void BtnTransaksi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Txttotal.Text) || string.IsNullOrWhiteSpace(Txtbayar.Text))
            {
                MessageBox.Show("Masukkan total harga dan jumlah bayar terlebih dahulu!",
                                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(Txttotal.Text, out decimal total) || !decimal.TryParse(Txtbayar.Text, out decimal bayar))
            {
                MessageBox.Show("Input harus berupa angka!",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bayar >= total && total > 0)
            {
                decimal kembali = bayar - total;
                Txtkembali.Text = kembali.ToString("N0");
                MessageBox.Show("✅ Transaksi Berhasil!",
                                "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (total == 0)
            {
                MessageBox.Show("Silakan pilih makanan dan minuman terlebih dahulu.");
            }
            else
            {
                MessageBox.Show("❌ Transaksi Gagal! Uang tidak cukup.",
                                "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Txtkembali.Text = "0";
            }
        }

        private void BtnTutup_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnSebelumnya_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 loginForm = new Form2();
            loginForm.ShowDialog(); // modal supaya tidak dobel
            this.Close();
        }
    }
}
