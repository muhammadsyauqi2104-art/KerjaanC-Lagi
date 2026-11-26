using LatihanProyek01;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LatihanProyek1
{
    public partial class MenuKasir : Form
    {
        private readonly bool _IsAdmin;
        private readonly MenuAdmin? _MenuAdmin;
        private LatihanProyek1.RoundedButton kembaliAdminBtn = null!;
        private string Keluar = "";
        private List<StokViewModel> semuaDataBarang = new List<StokViewModel>();
        private readonly List<DetailJual> keranjang = new();
        private string placeholdertext = "Cari Barang";

        public MenuKasir() : this(false, null)
        {
        }

        public MenuKasir(bool IsAdmin, MenuAdmin? menuAdmin)
        {
            InitializeComponent();
            _IsAdmin = IsAdmin;
            _MenuAdmin = menuAdmin;
            InisialisasiTombolAdmin();
            Bayarbtn.Click += roundedButton2_Click;
        }

        private void InisialisasiTombolAdmin()
        {
            kembaliAdminBtn = new LatihanProyek1.RoundedButton
            {
                Name = "kembaliAdminBtn",
                Text = "KembaliAdmin",
                CornerRadius = 10,
                Size = new Size(190, 36),
                Visible = _IsAdmin,
                UseVisualStyleBackColor = true
            };
            kembaliAdminBtn.Click += KembaliAdminBtn_Click;

            kembaliAdminBtn.Location = new Point(
                Math.Max(10, logoutbtn.Location.X - 50),
                Math.Max(10, logoutbtn.Location.Y - 44)
            );
            tableLayoutPanel5.Controls.Add(kembaliAdminBtn, 0, 1);
        }

        private void KembaliAdminBtn_Click(object? sender, EventArgs e)
        {
            Keluar = "Admin";
            this.Close();
        }

        private void MenuKasir_Load(object sender, EventArgs e)
        {
            MuatDataStokKasir();
        }

        private void MuatDataStokKasir()
        {
            Dictionary<string, Dictionary<string, Barang>> dataStok = KerjaDatabase.SpilStok("Kasir");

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
                if (dataGridView1.Columns["Kategori"] != null) dataGridView1.Columns["Kategori"].HeaderText = "Kategori";
                if (dataGridView1.Columns["Kode"] != null)
                {
                    dataGridView1.Columns["Kode"].HeaderText = "Kode Barang";
                    dataGridView1.Columns["Kode"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dataGridView1.Columns["NamaBarang"] != null) dataGridView1.Columns["NamaBarang"].HeaderText = "Nama Barang";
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void MenuKasir_Load_1(object sender, EventArgs e)
        {
            MuatDataStokKasir();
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
            }

            AturTampilanGrid();
        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not StokViewModel barang) { MessageBox.Show("Pilih barang dari tabel terlebih dahulu."); return; }
            string input = Microsoft.VisualBasic.Interaction.InputBox($"Jumlah {barang.NamaBarang} (stok {barang.Stok}):", "Tambah ke keranjang", "1");
            if (string.IsNullOrWhiteSpace(input)) return;
            if (!int.TryParse(input, out int jumlah) || jumlah <= 0 || jumlah > barang.Stok) { MessageBox.Show("Jumlah tidak valid atau melebihi stok."); return; }
            if (!KerjaDatabase.KurangiStokPenjualan(barang.Kode, jumlah)) { MessageBox.Show("Stok barang tidak cukup."); return; }
            barang.Stok -= jumlah;
            var ada = keranjang.FirstOrDefault(x => x.Kode == barang.Kode);
            if (ada == null) keranjang.Add(new DetailJual { Kode = barang.Kode, Nama = barang.NamaBarang, Jumlah = jumlah, HargaSatuan = barang.Harga });
            else ada.Jumlah += jumlah;
            dataGridView1.Refresh();
            MessageBox.Show("Barang ditambahkan ke keranjang.");
        }

        private void roundedButton2_Click(object? sender, EventArgs e)
        {
            if (keranjang.Count == 0) { MessageBox.Show("Keranjang masih kosong."); return; }
            long total = keranjang.Sum(x => x.Subtotal);
            string ringkas = string.Join(Environment.NewLine, keranjang.Select(x => $"{x.Nama} x{x.Jumlah} = Rp {x.Subtotal:N0}"));
            string tunai = Microsoft.VisualBasic.Interaction.InputBox($"{ringkas}\r\n\r\nTotal: Rp {total:N0}\r\nMasukkan uang tunai:", "Pembayaran", total.ToString());
            if (string.IsNullOrWhiteSpace(tunai)) return;
            if (!long.TryParse(tunai, out long uang) || uang < total) { MessageBox.Show("Uang tunai kurang atau tidak valid."); return; }
            string struk = KerjaDatabase.BuatStruk("Kasir", keranjang, total, uang, uang - total);
            KerjaDatabase.SimpanTransaksi("Kasir", keranjang, total, uang, uang - total);
            keranjang.Clear();
            MuatDataStokKasir();
            MessageBox.Show(struk, "Struk Pembelian");
        }

        private void roundedButton3_Click(object sender, EventArgs e)
        {
            Keluar = "Login";
            this.Close();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
        }

        private void MenuKasir_FormClosed(object sender, FormClosedEventArgs e)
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

        private void sisiLengkungPanel4_Click(object sender, EventArgs e)
        {
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sisiLengkungPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void roundedButton2_Click_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void roundedButton1_Click_1(object sender, EventArgs e)
        {

        }

        private void roundedButton2_Click_2(object sender, EventArgs e)
        {

        }
    }

    public class StokViewModel
    {
        public string Kategori { get; set; } = string.Empty;
        public string Kode { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public int Stok { get; set; }
        public long Harga { get; set; }
        public int StokMinimum { get; set; }
    }
}
