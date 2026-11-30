using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using LatihanProyek01;

namespace LatihanProyek1
{
    public partial class MenuGudang : Form
    {
        private readonly bool _IsAdmin;
        private readonly MenuAdmin? _MenuAdmin;
        private string Keluar = "";
        private List<StokViewModel> semuaDataBarang = new List<StokViewModel>();
        private string placeholdertext = "Cari Barang";

        public MenuGudang() : this(false, null)
        {
        }

        public MenuGudang(bool IsAdmin, MenuAdmin? menuAdmin)
        {
            InitializeComponent();
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
            _IsAdmin = IsAdmin;
            _MenuAdmin = menuAdmin;
            // Hanya admin yang boleh kembali ke MenuAdmin.
            roundedButton3.Visible = _IsAdmin;
            roundedButton1.Click += roundedButton1_Click;
            roundedButton2.Click += roundedButton2_Click;
        }

        private void KembaliAdminBtn_Click(object? sender, EventArgs e)
        {
            Keluar = "Admin";
            this.Close();
        }

        private void MenuGudang_Load(object sender, EventArgs e)
        {
            MuatDataStokGudang();
        }

        private void MuatDataStokGudang()
        {
            Dictionary<string, Dictionary<string, Barang>> dataStok = KerjaDatabase.SpilStok("Gudang");

            semuaDataBarang.Clear();

            foreach (var kategoriPair in dataStok)
            {
                string kategori = kategoriPair.Key;
                foreach (var barangPair in kategoriPair.Value)
                {
                    string kodeBarang = barangPair.Key;
                    Barang b = barangPair.Value;

                    semuaDataBarang.Add(new StokViewModel
                    {
                        Kategori = kategori,
                        Kode = kodeBarang,
                        NamaBarang = b.NamaBarang,
                        Stok = b.Stok,
                        Harga = b.Harga,
                        StokMinimum = b.StokMinimum
                    });
                }
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = semuaDataBarang;

            AturTampilanGrid();
        }

        private void AturTampilanGrid()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                if (dataGridView1.Columns["Kategori"] != null)
                    dataGridView1.Columns["Kategori"].HeaderText = "Kategori";

                if (dataGridView1.Columns["Kode"] != null)
                {
                    dataGridView1.Columns["Kode"].HeaderText = "Kode Barang";
                    dataGridView1.Columns["Kode"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (dataGridView1.Columns["NamaBarang"] != null)
                    dataGridView1.Columns["NamaBarang"].HeaderText = "Nama Barang";

                if (dataGridView1.Columns["Stok"] != null)
                {
                    dataGridView1.Columns["Stok"].HeaderText = "Stok";
                    dataGridView1.Columns["Stok"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (dataGridView1.Columns["Harga"] != null)
                {
                    dataGridView1.Columns["Harga"].HeaderText = "Harga (Rp)";
                    dataGridView1.Columns["Harga"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dataGridView1.Columns["Harga"].DefaultCellStyle.Format = "N0";
                }

                if (dataGridView1.Columns["StokMinimum"] != null)
                {
                    dataGridView1.Columns["StokMinimum"].HeaderText = "Min. Stok";
                    dataGridView1.Columns["StokMinimum"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == placeholdertext || textBox1.ForeColor == Color.Gray)
            {
                return;
            }
            string keyword = textBox1.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = semuaDataBarang;
            }
            else
            {
                var hasilFilter = semuaDataBarang.Where(x =>
                    x.Kode.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.NamaBarang.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.Kategori.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = hasilFilter;

                AturTampilanGrid();
            }
        }

        private void roundedButton3_Click(object sender, EventArgs e)
        {
            Keluar = "Login";
            this.Close();
        }

        private void roundedButton1_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not StokViewModel barang) { MessageBox.Show("Pilih barang terlebih dahulu."); return; }
            string jumlahText = Interaction.InputBox("Jumlah stok yang ditambah:", "Restock", "1");
            if (string.IsNullOrWhiteSpace(jumlahText)) return;
            string modalText = Interaction.InputBox("Harga modal barang:", "Restock", "0");
            if (string.IsNullOrWhiteSpace(modalText)) return;
            if (!int.TryParse(jumlahText, out int jumlah) || !long.TryParse(modalText, out long modal)) { MessageBox.Show("Jumlah dan modal harus berupa angka."); return; }
            string hasil = KerjaDatabase.RestockBarang(barang.Kode, jumlah, modal);
            MessageBox.Show(hasil == "Udah" ? "Berhasil restock!" : hasil);
            if (hasil == "Udah") MuatDataStokGudang();
        }

        private void roundedButton2_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not StokViewModel barang) { MessageBox.Show("Pilih barang terlebih dahulu."); return; }
            string jumlahText = Interaction.InputBox("Jumlah stok yang ingin dikurangi:", "Hapus Barang", "1");
            if (string.IsNullOrWhiteSpace(jumlahText)) return;
            if (!int.TryParse(jumlahText, out int jumlah) || jumlah <= 0) { MessageBox.Show("Jumlah harus berupa angka lebih dari 0."); return; }
            bool hapusPermanen = jumlah == barang.Stok && MessageBox.Show("Hapus barang ini secara permanen?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes;
            string hasil = KerjaDatabase.KurangiAtauHapusBarang(barang.Kode, jumlah, hapusPermanen);
            MessageBox.Show(hasil == "Dihapus" ? "ID Barang berhasil dihapus!" : hasil == "Dikurangi" ? "Barang berhasil dikurangi!" : hasil);
            if (hasil == "Dihapus" || hasil == "Dikurangi") MuatDataStokGudang();
        }

        private void TambahkanUser_Click(object sender, EventArgs e)
        {
            DialogResult kategoribaru = MessageBox.Show("Apakah anda ingin membuat kategori baru?\n(YES untuk tambah kategori baru NO untuk katgori yang sudah ada", "Kategori Barag",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            bool BuatKategori = (kategoribaru == DialogResult.Yes);
            string namakategori = "";
            string inisialbaru = "";

            if (BuatKategori)
            {
                namakategori = Microsoft.VisualBasic.Interaction.InputBox("Masukan nama kategori baru:", "Tambah Barang");
                if (string.IsNullOrWhiteSpace(namakategori)) return;

                inisialbaru = Microsoft.VisualBasic.Interaction.InputBox("Masukkan inisial baru:", "Tambah User");
                if (string.IsNullOrWhiteSpace(inisialbaru)) return;
            }
            else
            {
                Dictionary<string, string> daftarkategori = KerjaDatabase.SpilKategori();
                string pesanPilihan = "Daftar Kategori yang Tersedia:\n";
                foreach (var kat in daftarkategori)
                {
                    pesanPilihan += $"- {kat.Key} ({kat.Value})\n";
                }
                pesanPilihan += "\nMasukkan Nama Kategori yang ingin dipilih:";

                namakategori = Microsoft.VisualBasic.Interaction.InputBox(pesanPilihan, "Tambah Barang - Pilih Kategori", "".ToLower());
                if (string.IsNullOrWhiteSpace(namakategori)) return;
            }
            string namaBarang = Microsoft.VisualBasic.Interaction.InputBox("Masukkan Nama Barang:", "Tambah Barang", "");
            if (string.IsNullOrWhiteSpace(namaBarang)) return;

            string strStok = Microsoft.VisualBasic.Interaction.InputBox("Masukkan Jumlah Stok Awal:", "Tambah Barang", "0");
            if (!int.TryParse(strStok, out int stokAwal))
            {
                MessageBox.Show("Stok awal harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string strHarga = Microsoft.VisualBasic.Interaction.InputBox("Masukkan Harga Satuan (Rp):", "Tambah Barang", "0");
            if (!long.TryParse(strHarga, out long harga))
            {
                MessageBox.Show("Harga harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string strStokMin = Microsoft.VisualBasic.Interaction.InputBox("Masukkan Batas Stok Minimum:", "Tambah Barang", "10");
            if (!int.TryParse(strStokMin, out int stokMinimum))
            {
                MessageBox.Show("Stok minimum harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string hasilPesan = KerjaDatabase.TambahBarang(BuatKategori, namakategori, inisialbaru, namaBarang, stokAwal, harga, stokMinimum);

            MessageBox.Show(hasilPesan, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            MuatDataStokGudang();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == placeholdertext)
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                textBox1.Text = placeholdertext;
                textBox1.ForeColor = Color.Gray;
            }
        }

        private void MenuKasir_Load(object sender, EventArgs e)
        {
        }

        private void MenuGudang_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Keluar == "Admin")
            {
                if (_MenuAdmin != null && !_MenuAdmin.IsDisposed)
                {
                    _MenuAdmin.Show();
                }
                else
                {
                    MenuAdmin menunya = new();
                    menunya.Show();
                }
            }
            else if (Keluar == "Login")
            {
                if (_MenuAdmin != null && !_MenuAdmin.IsDisposed)
                {
                    _MenuAdmin.Close();
                }
                MenuLogin menunya = new();
                menunya.Show();
            }
            else
            {
                Application.Exit();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void tableLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {
        }

        private void sisiLengkungPanel4_Click(object sender, EventArgs e)
        {
        }

        private void roundedButton3_Click_1(object sender, EventArgs e)
        {
            KembaliAdminBtn_Click(sender, e);
        }

        private void bigLabel1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sisiLengkungPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
