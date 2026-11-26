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
    public partial class LaporanKeuangan : Form
    {
        public LaporanKeuangan()
        {
            InitializeComponent();
            comboBox1.Items.AddRange(new object[] { "Laporan Keuangan", "Laporan Laba" });
            comboBox1.SelectedIndex = -1;
            button1.Click += button1_Click;
            button2.Click += (s, e) => Close();
            button3.Click += button3_Click;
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
            RingkasanLaba ringkasan = KerjaDatabase.AmbilRingkasanLaba(dateTimePicker1.Value, dateTimePicker2.Value);
            List<PerubahanHarga> perubahanHarga = KerjaDatabase.AmbilPerubahanHarga(dateTimePicker1.Value, dateTimePicker2.Value);
            List<object> baris = new List<object>();
            baris.Add(new { Keterangan = "Total Penjualan", Nilai = ringkasan.TotalPenjualan, Status = "" });
            baris.Add(new { Keterangan = "Total Pengeluaran Restock", Nilai = ringkasan.TotalPengeluaranRestock, Status = "" });
            baris.Add(new { Keterangan = "Laba Kotor", Nilai = ringkasan.LabaKotor, Status = "Penjualan - Restock" });
            baris.Add(new { Keterangan = "Laba Bersih", Nilai = ringkasan.LabaBersih, Status = "Belum ada biaya operasional lain" });
            foreach (PerubahanHarga harga in perubahanHarga)
                baris.Add(new { Keterangan = $"Harga {harga.KodeBarang} - {harga.NamaBarang}", Nilai = harga.Selisih, Status = $"{harga.Perubahan} (Rp {harga.HargaAwal:N0} menjadi Rp {harga.HargaAkhir:N0})" });
            dataGridView1.DataSource = baris;
            label1.Text = comboBox1.SelectedItem?.ToString() ?? "Laporan Keuangan";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (data.Count == 0) MessageBox.Show("Tidak ada data pada rentang tanggal tersebut.");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
