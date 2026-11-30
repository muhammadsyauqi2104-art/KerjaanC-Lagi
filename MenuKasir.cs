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
        private readonly string _Username;
        private string Keluar = "";
        private List<StokViewModel> semuaDataBarang = new List<StokViewModel>();
        private readonly List<DetailJual> keranjang = new();
        private string placeholdertext = "Cari Barang";

        public MenuKasir() : this(false, null, "Kasir")
        {
        }

        public MenuKasir(string username) : this(false, null, username) { }

        public MenuKasir(bool IsAdmin, MenuAdmin? menuAdmin) : this(IsAdmin, menuAdmin, "Kasir") { }

        public MenuKasir(bool IsAdmin, MenuAdmin? menuAdmin, string username)
        {
            InitializeComponent();
            _IsAdmin = IsAdmin;
            _MenuAdmin = menuAdmin;
            _Username = string.IsNullOrWhiteSpace(username) ? "Kasir" : username;
            roundedButton1.Visible = _IsAdmin;
            KeyPreview = true;
            KeyDown += MenuKasir_KeyDown;
            textBox1.KeyDown += SearchTextBox_KeyDown;
            hapusbarangbtn.Click += hapusbarangbtn_Click;
            dataGridView2.KeyDown += dataGridView2_KeyDown;
            SiapkanGridKeranjang();
        }


        private void KembaliAdminBtn_Click(object? sender, EventArgs e)
        {
            Keluar = "Admin";
            this.Close();
        }

        private void SiapkanGridKeranjang()
        {
            dataGridView2.ReadOnly = true;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.EditMode = DataGridViewEditMode.EditProgrammatically;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TampilkanKeranjang();
        }

        private void TampilkanKeranjang()
        {
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = keranjang.Select(x => new KeranjangViewModel
            {
                Kode = x.Kode,
                NamaBarang = x.Nama,
                Jumlah = x.Jumlah,
                HargaSatuan = x.HargaSatuan,
                Subtotal = x.Subtotal
            }).ToList();
            label3.Text = $"Total Barang Dibeli: {keranjang.Sum(x => x.Jumlah):N0}";
            label4.Text = $"Total Harga: Rp {keranjang.Sum(x => x.Subtotal):N0}";
        }

        private bool HapusItemTerpilihDariKeranjang()
        {
            if (dataGridView2.CurrentRow?.DataBoundItem is not KeranjangViewModel pilihan)
            {
                MessageBox.Show("Pilih barang pada keranjang beli terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            DetailJual? item = keranjang.FirstOrDefault(x => x.Kode == pilihan.Kode);
            if (item == null) return false;

            if (MessageBox.Show("Hapus dari keranjang beli?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return false;

            KerjaDatabase.KembalikanStokPenjualan(item.Kode, item.Jumlah);
            keranjang.Remove(item);
            TampilkanKeranjang();
            return true;
        }

        private void hapusbarangbtn_Click(object? sender, EventArgs e)
        {
            HapusItemTerpilihDariKeranjang();
        }

        private void dataGridView2_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                HapusItemTerpilihDariKeranjang();
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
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

        private void SearchTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Up && e.KeyCode != Keys.Down)
                return;

            if (dataGridView1.Rows.Count == 0)
                return;

            int rowIndex = e.KeyCode == Keys.Down ? 0 : dataGridView1.Rows.Count - 1;
            dataGridView1.Focus();
            dataGridView1.CurrentCell = dataGridView1.Rows[rowIndex].Cells[0];
            dataGridView1.Rows[rowIndex].Selected = true;
            e.SuppressKeyPress = true;
            e.Handled = true;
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
            KembalikanFokusKePencarian();
        }

        private void roundedButton2_Click(object? sender, EventArgs e)
        {
            if (keranjang.Count == 0) { MessageBox.Show("Keranjang masih kosong."); return; }
            long total = keranjang.Sum(x => x.Subtotal);
            string ringkas = string.Join(Environment.NewLine, keranjang.Select(x => $"{x.Nama} x{x.Jumlah} = Rp {x.Subtotal:N0}"));
            string tunai = Microsoft.VisualBasic.Interaction.InputBox($"{ringkas}\r\n\r\nTotal: Rp {total:N0}\r\nMasukkan uang tunai:", "Pembayaran", total.ToString());
            if (string.IsNullOrWhiteSpace(tunai)) return;
            if (!long.TryParse(tunai, out long uang) || uang < total) { MessageBox.Show("Uang tunai kurang atau tidak valid."); return; }
            string struk = KerjaDatabase.BuatStruk(_Username, keranjang, total, uang, uang - total);
            KerjaDatabase.SimpanTransaksi(_Username, keranjang, total, uang, uang - total);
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

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void roundedButton1_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not StokViewModel barang)
            {
                MessageBox.Show("Pilih barang dari DataGridView1 terlebih dahulu.");
                return;
            }
            string input = Microsoft.VisualBasic.Interaction.InputBox($"Jumlah {barang.NamaBarang} (stok {barang.Stok}):", "Keranjang Jual", "1");
            if (string.IsNullOrWhiteSpace(input)) return;
            if (!int.TryParse(input, out int jumlah) || jumlah <= 0 || jumlah > barang.Stok)
            {
                MessageBox.Show("Jumlah tidak valid atau melebihi stok.");
                return;
            }
            if (!KerjaDatabase.KurangiStokPenjualan(barang.Kode, jumlah))
            {
                MessageBox.Show("Stok barang tidak cukup.");
                return;
            }
            barang.Stok -= jumlah;
            DetailJual? ada = keranjang.FirstOrDefault(x => x.Kode == barang.Kode);
            if (ada == null)
            {
                keranjang.Add(new DetailJual { Kode = barang.Kode, Nama = barang.NamaBarang, Jumlah = jumlah, HargaSatuan = barang.Harga });
            }
            else
            {
                ada.Jumlah += jumlah;
            }
            dataGridView1.Refresh();
            TampilkanKeranjang();
            KembalikanFokusKePencarian();
        }

        private void KembalikanFokusKePencarian()
        {
            textBox1.Focus();
            textBox1.SelectAll();
        }

        private void roundedButton2_Click_2(object sender, EventArgs e)
        {
            if (keranjang.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong.");
                return;
            }
            long total = keranjang.Sum(x => x.Subtotal);
            string daftar = string.Join(Environment.NewLine, keranjang.Select(x => $"{x.Nama} x{x.Jumlah} = Rp {x.Subtotal:N0}"));
            string tunai = Microsoft.VisualBasic.Interaction.InputBox($"{daftar}\r\n\r\nTotal: Rp {total:N0}\r\nMasukkan uang yang dibayar:", "Bayar", total.ToString());
            if (string.IsNullOrWhiteSpace(tunai)) return;
            if (!long.TryParse(tunai, out long uang) || uang < total)
            {
                MessageBox.Show("Uang pembayaran kurang atau tidak valid.");
                return;
            }
            long kembalian = uang - total;
            string struk = KerjaDatabase.BuatStruk(_Username, keranjang, total, uang, kembalian);
            KerjaDatabase.SimpanTransaksi(_Username, keranjang, total, uang, kembalian);
            keranjang.Clear();
            TampilkanKeranjang();
            MuatDataStokKasir();
            MessageBox.Show(struk, "Struk Pembelian");
        }

        private void t(object sender, KeyPressEventArgs e)
        {

        }

        private void dataGridView1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void roundedButton1_Click_2(object sender, EventArgs e)
        {
            Keluar = "Admin";
            Close();
        }

        private void MenuKasir_KeyDown(object? sender, KeyEventArgs e)
        {
            // Navigasi barang tetap memakai perilaku bawaan DataGridView.
            // Handler form hanya menangani aksi ketika grid barang sedang aktif.
            if (dataGridView1.ContainsFocus)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    Keranjangbtn.PerformClick();
                    return;
                }

                // Up/Down dibiarkan diproses oleh DataGridView agar seleksi/
                // scrolling tidak terjadi dua kali. Shortcut Space/F4 tetap
                // boleh diteruskan meskipun fokus sedang berada di grid.
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
                    return;
            }

            if (e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                Bayarbtn.PerformClick();
            }
            else if (e.KeyCode == Keys.F4)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                logoutbtn.PerformClick();
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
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

    public class KeranjangViewModel
    {
        public string Kode { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public int Jumlah { get; set; }
        public long HargaSatuan { get; set; }
        public long Subtotal { get; set; }
    }

}
