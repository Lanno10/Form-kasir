namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            Txttotal = new TextBox();
            label2 = new Label();
            Txtbayar = new TextBox();
            Txtkembali = new TextBox();
            label3 = new Label();
            Daftarmakanandanminuman = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            Txtminum = new ComboBox();
            Txtmakan = new ComboBox();
            groupBox2 = new GroupBox();
            Txthargaminum = new TextBox();
            Txthargamakan = new TextBox();
            Btntutup = new Button();
            Btnsebelumnya = new Button();
            Btntransaksi = new Button();
            Daftarmakanandanminuman.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(286, 174);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "TOTAL";
            // 
            // Txttotal
            // 
            Txttotal.Location = new Point(362, 171);
            Txttotal.Name = "Txttotal";
            Txttotal.Size = new Size(159, 23);
            Txttotal.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(283, 216);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 2;
            label2.Text = "BAYAR";
            // 
            // Txtbayar
            // 
            Txtbayar.Location = new Point(362, 213);
            Txtbayar.Name = "Txtbayar";
            Txtbayar.Size = new Size(159, 23);
            Txtbayar.TabIndex = 3;
            // 
            // Txtkembali
            // 
            Txtkembali.Location = new Point(362, 256);
            Txtkembali.Name = "Txtkembali";
            Txtkembali.Size = new Size(159, 23);
            Txtkembali.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(270, 259);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 5;
            label3.Text = "KEMBALI";
            // 
            // Daftarmakanandanminuman
            // 
            Daftarmakanandanminuman.Controls.Add(label5);
            Daftarmakanandanminuman.Controls.Add(label4);
            Daftarmakanandanminuman.Controls.Add(Txtminum);
            Daftarmakanandanminuman.Controls.Add(Txtmakan);
            Daftarmakanandanminuman.Location = new Point(12, 27);
            Daftarmakanandanminuman.Name = "Daftarmakanandanminuman";
            Daftarmakanandanminuman.Size = new Size(254, 116);
            Daftarmakanandanminuman.TabIndex = 6;
            Daftarmakanandanminuman.TabStop = false;
            Daftarmakanandanminuman.Text = "Daftar Makanan dan Minuman";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 79);
            label5.Name = "label5";
            label5.Size = new Size(85, 15);
            label5.TabIndex = 10;
            label5.Text = "Pilih Minuman";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 34);
            label4.Name = "label4";
            label4.Size = new Size(82, 15);
            label4.TabIndex = 9;
            label4.Text = "Pilih Makanan";
            // 
            // Txtminum
            // 
            Txtminum.FormattingEnabled = true;
            Txtminum.Items.AddRange(new object[] { "Es Goyobod", "Es Teh/Teh Hangat", "Jus Jeruk", "Soda Gembira", "Air Putih" });
            Txtminum.Location = new Point(127, 76);
            Txtminum.Name = "Txtminum";
            Txtminum.Size = new Size(121, 23);
            Txtminum.TabIndex = 8;
            // 
            // Txtmakan
            // 
            Txtmakan.FormattingEnabled = true;
            Txtmakan.Items.AddRange(new object[] { "Sosis Bakar", "Indomie Goreng", "Batagor", "Mie ayam ", "Bakso" });
            Txtmakan.Location = new Point(127, 31);
            Txtmakan.Name = "Txtmakan";
            Txtmakan.Size = new Size(121, 23);
            Txtmakan.TabIndex = 7;
            Txtmakan.SelectedIndexChanged += Txtmakan_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Txthargaminum);
            groupBox2.Controls.Add(Txthargamakan);
            groupBox2.Location = new Point(295, 27);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(192, 116);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Total Harga";
            // 
            // Txthargaminum
            // 
            Txthargaminum.Location = new Point(18, 71);
            Txthargaminum.Name = "Txthargaminum";
            Txthargaminum.Size = new Size(159, 23);
            Txthargaminum.TabIndex = 13;
            // 
            // Txthargamakan
            // 
            Txthargamakan.Location = new Point(18, 34);
            Txthargamakan.Name = "Txthargamakan";
            Txthargamakan.Size = new Size(159, 23);
            Txthargamakan.TabIndex = 12;
            Txthargamakan.TextChanged += Txtmakan_SelectedIndexChanged;
            // 
            // Btntutup
            // 
            Btntutup.Location = new Point(493, 12);
            Btntutup.Name = "Btntutup";
            Btntutup.Size = new Size(93, 23);
            Btntutup.TabIndex = 13;
            Btntutup.Text = "Tutup";
            Btntutup.UseVisualStyleBackColor = true;
            Btntutup.Click += BtnTutup_Click;
            // 
            // Btnsebelumnya
            // 
            Btnsebelumnya.Location = new Point(28, 309);
            Btnsebelumnya.Name = "Btnsebelumnya";
            Btnsebelumnya.Size = new Size(102, 23);
            Btnsebelumnya.TabIndex = 14;
            Btnsebelumnya.Text = "Sebelumnya ";
            Btnsebelumnya.UseVisualStyleBackColor = true;
            Btnsebelumnya.Click += BtnSebelumnya_Click;
            // 
            // Btntransaksi
            // 
            Btntransaksi.Location = new Point(397, 309);
            Btntransaksi.Name = "Btntransaksi";
            Btntransaksi.Size = new Size(75, 23);
            Btntransaksi.TabIndex = 15;
            Btntransaksi.Text = "Transaksi";
            Btntransaksi.UseVisualStyleBackColor = true;
            Btntransaksi.Click += BtnTransaksi_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(617, 364);
            Controls.Add(Btntransaksi);
            Controls.Add(Btnsebelumnya);
            Controls.Add(Btntutup);
            Controls.Add(groupBox2);
            Controls.Add(Daftarmakanandanminuman);
            Controls.Add(label3);
            Controls.Add(Txtkembali);
            Controls.Add(Txtbayar);
            Controls.Add(label2);
            Controls.Add(Txttotal);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Daftar makanan";
            Load += Form1_Load;
            Daftarmakanandanminuman.ResumeLayout(false);
            Daftarmakanandanminuman.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox Txttotal;
        private Label label2;
        private TextBox Txtbayar;
        private TextBox Txtkembali;
        private Label label3;
        private GroupBox Daftarmakanandanminuman;
        private Label label5;
        private Label label4;
        private ComboBox Txtminum;
        private ComboBox Txtmakan;
        private GroupBox groupBox2;
        private TextBox Txthargamakan;
        private TextBox Txthargaminum;
        private Button Btntutup;
        private Button Btnsebelumnya;
        private Button Btntransaksi;
    }
}
