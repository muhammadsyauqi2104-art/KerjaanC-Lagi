using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LatihanProyek01;

namespace LatihanProyek1
{
    public partial class LaporanPenjualan : Form
    {
        public LaporanPenjualan()
        {
            InitializeComponent();
            // Ringkasan harus memakai seluruh lebar panel agar informasinya tidak terpotong.
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel2, 1);
            label6.AutoSize = false;
            label6.Padding = new Padding(10, 0, 10, 0);
            comboBox1.Items.AddRange(new object[] { "Laporan Keuangan", "Laporan Laba" });
            comboBox1.SelectedIndex = -1;
            button1.Click += button1_Click;
            button2.Click += (s, e) => Close();
            button3.Click += button3_Click;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
            // Ringkasan laba ditampilkan di DataGridView, bukan pada panel bawah.
            label6.Visible = false;
            label7.Visible = false;
        }

        private void button3_Click(object? sender, EventArgs e)
        {
            RiwayatRestock riwayat = new RiwayatRestock();
            riwayat.ShowDialog(this);
        }
        private void button1_Click(object? sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex < 0) { MessageBox.Show("Pilih jenis laporan terlebih dahulu."); return; }
            if (dateTimePicker1.Value.Date > dateTimePicker2.Value.Date) { MessageBox.Show("Tanggal mulai tidak boleh melebihi tanggal sampai."); return; }
            var data = KerjaDatabase.AmbilLaporan(dateTimePicker1.Value, dateTimePicker2.Value);
            List<object> baris = new List<object>();
            if (comboBox1.SelectedItem?.ToString() == "Laporan Laba")
            {
                RingkasanLaba r = KerjaDatabase.AmbilRingkasanLaba(dateTimePicker1.Value, dateTimePicker2.Value);
                // Label di bagian atas memuat tanggal laporan yang dipilih.
                label1.Text = "Laporan Laba";
                label7.Text = $"Laporan Tanggal: {dateTimePicker1.Value:yyyy-MM-dd} s/d {dateTimePicker2.Value:yyyy-MM-dd}";
                label7.Visible = true;
                baris.Add(new { Keterangan = "Total Modal", Nilai = r.TotalPengeluaranRestock, Status = "" });
                baris.Add(new { Keterangan = "Total Harga Penjualan", Nilai = r.TotalPenjualan, Status = "" });
                baris.Add(new { Keterangan = "Laba Kotor", Nilai = r.LabaKotor, Status = "" });
                baris.Add(new { Keterangan = "Laba Bersih", Nilai = r.LabaBersih, Status = "" });
                label6.Visible = false;
            }
            else
            {
                foreach (var item in data)
                    baris.Add(new { Tanggal = item.Tanggal, Kasir = item.Kasir, KodeBarang = item.KodeBarang, NamaBarang = item.NamaBarang, Jumlah = item.Jumlah, HargaSatuan = item.HargaSatuan, Subtotal = item.Subtotal });
                label6.Visible = false;
            }
            dataGridView1.DataSource = baris;
            if (comboBox1.SelectedItem?.ToString() != "Laporan Laba")
                label1.Text = comboBox1.SelectedItem?.ToString() ?? "Laporan Keuangan";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            foreach (DataGridViewColumn c in dataGridView1.Columns)
            {
                c.DefaultCellStyle.Alignment = c.ValueType == typeof(long) || c.ValueType == typeof(int) ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
                if (c.ValueType == typeof(long)) c.DefaultCellStyle.Format = "N0";
                if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            }
            if (dataGridView1.Columns["Nilai"] != null) dataGridView1.Columns["Nilai"].HeaderText = "Nilai (Rp)";
            if (dataGridView1.Columns["Keterangan"] != null) dataGridView1.Columns["Keterangan"].FillWeight = 35;
            if (dataGridView1.Columns["Nilai"] != null) dataGridView1.Columns["Nilai"].FillWeight = 25;
            if (dataGridView1.Columns["Status"] != null) dataGridView1.Columns["Status"].FillWeight = 40;
            if (data.Count == 0) MessageBox.Show("Tidak ada data pada rentang tanggal tersebut.");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label6.Visible = false;
            label7.Visible = false;
            dataGridView1.DataSource = null;
        }

        private void LaporanPenjualan_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
