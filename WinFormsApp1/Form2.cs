using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.Load += Form2_Load; // Pastikan event ini terhubung
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Fokus langsung ke kolom username saat form muncul
            Txtusername.Focus();

            // Optional: Bersihkan input kalau sebelumnya ada
            Txtusername.Clear();
            Txtpassword.Clear();

            // Optional: Set judul form secara dinamis
            this.Text = "Login Kasir";

            // Bisa ditambahkan styling atau logika lain di sini
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Login Berhasil!!");

            string username = Txtusername.Text;
            string password = Txtpassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Txtusername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Txtpassword.Focus();
                return;
            }

            if (password.Length > 8)
            {
                MessageBox.Show("Password maksimal 8 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Txtpassword.Focus();
                return;
            }

            if (username == "Lanno" && password == "10052008")
            {
                Form1 kasirForm = new Form1();
                kasirForm.FormClosed += (s, args) => this.Close();
                kasirForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Txtpassword.Clear();
                Txtpassword.Focus();
            }
        }
    }
}
