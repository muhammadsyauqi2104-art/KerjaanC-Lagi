using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.DirectoryServices;

namespace LatihanProyek01
{
    public class BarisLaporan
    {
        public DateTime Tanggal { get; set; }
        public string Kasir { get; set; } = "";
        public string KodeBarang { get; set; } = "";
        public string NamaBarang { get; set; } = "";
        public int Jumlah { get; set; }
        public long HargaSatuan { get; set; }
        public long Subtotal { get; set; }
        public long Modal { get; set; }
        public long Laba { get; set; }
    }
    public class DetailJual
    {
        public string Kode { get; set; } = "";
        public string Nama { get; set; } = "";
        public int Jumlah { get; set; }
        public long HargaSatuan { get; set; }
        public long Subtotal => Jumlah * HargaSatuan;
    }

    public class PerubahanHarga
    {
        public string KodeBarang { get; set; } = "";
        public string NamaBarang { get; set; } = "";
        public long HargaAwal { get; set; }
        public long HargaAkhir { get; set; }
        public long Selisih { get; set; }
        public string Perubahan { get; set; } = "Tetap";
    }

    public class RingkasanLaba
    {
        public long TotalPenjualan { get; set; }
        public long TotalPengeluaranRestock { get; set; }
        public long LabaKotor { get; set; }
        public long LabaBersih { get; set; }
    }

    public class RiwayatRestockItem
    {
        public string ID { get; set; } = "";
        public int Urut { get; set; }
        public string Tanggal { get; set; } = "";
        public int Ditambah { get; set; }
        public long HargaModal { get; set; }
    }
    public class Barang
    {
        public string NamaBarang { get; set; } = string.Empty;
        public int Stok { get; set; }
        public long Harga { get; set; }
        public int StokMinimum { get; set; }
        public int Kondisi { get; set; } = 1;

    }

    public class KerjaDatabase
    {
        public static string AmbilPathFile(string namaFile)
        {
            string folderProject = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\.."));
            return Path.Combine(folderProject, namaFile);
        }
        public static List<BarisLaporan> AmbilLaporan(DateTime mulai, DateTime sampai)
        {
            var hasil = new List<BarisLaporan>();
            string path = AmbilPathFile("Laporan.txt");
            if (!File.Exists(path)) return hasil;
            var stok = SpilStok("ADMIN");
            foreach (string line in File.ReadAllLines(path))
            {
                string[] p = line.Split('|');
                if (p.Length < 8 || !DateTime.TryParse(p[1], out DateTime waktu)) continue;
                if (waktu.Date < mulai.Date || waktu.Date > sampai.Date) continue;
                foreach (string item in p[7].Split('#', StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] b = item.Split(';'); if (b.Length < 5) continue;
                    int.TryParse(b[2], out int jumlah); long.TryParse(b[3], out long harga); long.TryParse(b[4], out long subtotal);
                    long.TryParse(b.Length > 5 ? b[5] : "0", out long modal);
                    hasil.Add(new BarisLaporan { Tanggal = waktu, Kasir = p[2], KodeBarang = b[0], NamaBarang = b[1], Jumlah = jumlah, HargaSatuan = harga, Subtotal = subtotal, Modal = modal, Laba = subtotal - modal });
                }
            }
            return hasil;
        }
        public static void SimpanTransaksi(string kasir, List<DetailJual> keranjang, long total, long uang, long kembalian)
        {
            string barang = string.Join("#", keranjang.Select(x => $"{x.Kode};{x.Nama.Replace("|", "/")};{x.Jumlah};{x.HargaSatuan};{x.Subtotal};{AmbilModalTerakhir(x.Kode, x.Jumlah)}"));
            File.AppendAllText(AmbilPathFile("Laporan.txt"), $"{DateTime.Now:yyyyMMddHHmmss}|{DateTime.Now:yyyy-MM-dd HH:mm}|{kasir}|{keranjang.Sum(x => x.Jumlah)}|{total}|{uang}|{kembalian}|{barang}{Environment.NewLine}");
            string struk = $"================ STRUK PEMBELIAN ================\r\nWaktu : {DateTime.Now:yyyy-MM-dd HH:mm:ss}\r\nKasir : {kasir}\r\n" + string.Join("\r\n", keranjang.Select(x => $"{x.Nama} x{x.Jumlah}  Rp {x.Subtotal:N0}")) + $"\r\n--------------------------------------------------\r\nTOTAL : Rp {total:N0}\r\nTUNAI : Rp {uang:N0}\r\nKEMBALI: Rp {kembalian:N0}\r\n==================================================\r\n";
            File.AppendAllText(AmbilPathFile("StrukPembelian.txt"), struk);
        }

        private static long AmbilModalTerakhir(string idBarang, int jumlah)
        {
            var riwayat = AmbilRiwayatRestock().Where(x => x.ID == idBarang).OrderByDescending(x => x.Urut).FirstOrDefault();
            return riwayat == null ? 0 : riwayat.HargaModal * jumlah;
        }

        public static string RestockBarang(string idBarang, int jumlahTambah, long hargaModal)
        {
            if (jumlahTambah <= 0 || hargaModal < 0) return "Input restock tidak valid!";
            var stok = SpilStok("ADMIN");
            Barang? target = null;
            foreach (var kategori in stok.Values)
                if (kategori.TryGetValue(idBarang, out Barang? barang)) { target = barang; break; }
            if (target == null) return "Blum";

            target.Stok += jumlahTambah;
            simpanstok(stok);
            string path = AmbilPathFile("Ditelstok.txt");
            int urutan = 0;
            if (File.Exists(path))
                foreach (string line in File.ReadAllLines(path))
                {
                    string[] bagian = line.Split('|');
                    if (bagian.Length >= 2 && bagian[0] == idBarang && int.TryParse(bagian[1], out int nomor))
                        urutan = Math.Max(urutan, nomor);
                }
            File.AppendAllText(path, $"{idBarang}|{urutan + 1}|{DateTime.Now:yyyy-MM-dd}|{jumlahTambah}|{hargaModal}{Environment.NewLine}");
            return "Udah";
        }

        public static string KurangiAtauHapusBarang(string idBarang, int jumlah, bool hapusPermanen)
        {
            if (jumlah <= 0) return "Jumlah tidak valid!";
            Dictionary<string, Dictionary<string, Barang>> data = SpilStok("ADMIN");
            foreach (Dictionary<string, Barang> kategori in data.Values)
            {
                if (!kategori.TryGetValue(idBarang, out Barang? barang)) continue;
                if (jumlah > barang.Stok) return "Jumlah melebihi stok!";
                if (jumlah == barang.Stok && hapusPermanen) kategori.Remove(idBarang);
                else barang.Stok -= jumlah;
                simpanstok(data);
                return jumlah == barang.Stok && hapusPermanen ? "Dihapus" : "Dikurangi";
            }
            return "Blum";
        }

        public static bool KurangiStokPenjualan(string idBarang, int jumlah)
        {
            Dictionary<string, Dictionary<string, Barang>> data = SpilStok("ADMIN");
            foreach (Dictionary<string, Barang> kategori in data.Values)
            {
                if (!kategori.TryGetValue(idBarang, out Barang? barang)) continue;
                if (barang.Stok < jumlah) return false;
                barang.Stok -= jumlah;
                simpanstok(data);
                return true;
            }
            return false;
        }

        public static void KembalikanStokPenjualan(string idBarang, int jumlah)
        {
            if (jumlah <= 0) return;
            var data = SpilStok("ADMIN");
            foreach (var kategori in data.Values)
            {
                if (!kategori.TryGetValue(idBarang, out Barang? barang)) continue;
                barang.Stok += jumlah;
                List<string> lines = new();
                foreach (var pasanganKategori in data)
                    foreach (var pasanganBarang in pasanganKategori.Value)
                    {
                        Barang b = pasanganBarang.Value;
                        lines.Add($"{pasanganKategori.Key}|{pasanganBarang.Key}|{b.NamaBarang}|{b.Stok}|{b.Harga}|{b.StokMinimum}|{b.Kondisi}");
                    }
                File.WriteAllLines(AmbilPathFile("StokBarang.txt"), lines);
                return;
            }
        }

        public static List<RiwayatRestockItem> AmbilRiwayatRestock()
        {
            List<RiwayatRestockItem> hasil = new List<RiwayatRestockItem>();
            string path = AmbilPathFile("Ditelstok.txt");
            if (!File.Exists(path)) return hasil;
            foreach (string line in File.ReadAllLines(path))
            {
                string[] bagian = line.Split('|');
                if (bagian.Length < 5) continue;
                int.TryParse(bagian[1], out int urut);
                int.TryParse(bagian[3], out int jumlah);
                long.TryParse(bagian[4], out long modal);
                hasil.Add(new RiwayatRestockItem { ID = bagian[0], Urut = urut, Tanggal = bagian[2], Ditambah = jumlah, HargaModal = modal });
            }
            return hasil;
        }

        public static string BuatStruk(string username, List<DetailJual> keranjang, long total, long uang, long kembalian)
        {
            StringBuilder struk = new StringBuilder();
            struk.AppendLine("================ STRUK PEMBELIAN =================");
            struk.AppendLine($"Kasir : {username}");
            int nomor = 1;
            foreach (DetailJual item in keranjang)
            {
                struk.AppendLine($"{nomor}. {item.Nama} (ID: {item.Kode})");
                struk.AppendLine($"    Jumlah        : {item.Jumlah}");
                struk.AppendLine($"    Harga Satuan  : Rp {item.HargaSatuan:N0}");
                struk.AppendLine($"    Subtotal      : Rp {item.Subtotal:N0}");
                nomor++;
            }
            struk.AppendLine("-------------------------------------------------------------------------------");
            struk.AppendLine($"TOTAL BELANJA   : Rp {total:N0}");
            struk.AppendLine($"TUNAI DIBAYAR   : Rp {uang:N0}");
            struk.AppendLine($"KEMBALIAN       : Rp {kembalian:N0}");
            struk.AppendLine();
            struk.AppendLine($"Waktu Pembelian : {DateTime.Now:yyyy-MM-dd HH:mm}");
            struk.AppendLine("==============================================\r\n");
            return struk.ToString();
        }

        public static long AmbilPengeluaranRestock(DateTime mulai, DateTime sampai)
        {
            long total = 0;
            string path = AmbilPathFile("Ditelstok.txt");
            if (!File.Exists(path)) return total;
            foreach (string line in File.ReadAllLines(path))
            {
                string[] bagian = line.Split('|');
                if (bagian.Length < 5 || !DateTime.TryParse(bagian[2], out DateTime tanggal)) continue;
                if (tanggal.Date < mulai.Date || tanggal.Date > sampai.Date) continue;
                if (long.TryParse(bagian[3], out long jumlah) && long.TryParse(bagian[4], out long modal)) total += jumlah * modal;
            }
            return total;
        }

        public static RingkasanLaba AmbilRingkasanLaba(DateTime mulai, DateTime sampai)
        {
            List<BarisLaporan> data = AmbilLaporan(mulai, sampai);
            long penjualan = data.Sum(x => x.Subtotal);
            long modal = data.Sum(x => x.Modal);
            long labaKotor = penjualan;
            return new RingkasanLaba
            {
                TotalPenjualan = penjualan,
                TotalPengeluaranRestock = modal,
                LabaKotor = labaKotor,
                LabaBersih = penjualan - modal
            };
        }

        public static List<PerubahanHarga> AmbilPerubahanHarga(DateTime mulai, DateTime sampai)
        {
            List<BarisLaporan> data = AmbilLaporan(mulai, sampai);
            Dictionary<string, List<BarisLaporan>> perBarang = data.GroupBy(x => x.KodeBarang).ToDictionary(x => x.Key, x => x.OrderBy(y => y.Tanggal).ToList());
            List<PerubahanHarga> hasil = new List<PerubahanHarga>();
            foreach (var pasangan in perBarang)
            {
                BarisLaporan awal = pasangan.Value.First();
                BarisLaporan akhir = pasangan.Value.Last();
                long selisih = akhir.HargaSatuan - awal.HargaSatuan;
                hasil.Add(new PerubahanHarga
                {
                    KodeBarang = awal.KodeBarang,
                    NamaBarang = akhir.NamaBarang,
                    HargaAwal = awal.HargaSatuan,
                    HargaAkhir = akhir.HargaSatuan,
                    Selisih = selisih,
                    Perubahan = selisih > 0 ? "Naik" : selisih < 0 ? "Turun" : "Tetap"
                });
            }
            return hasil;
        }
        public static List<string[]> SpilUser()
        {
            List<string[]> users = new();
            string Fileuser = AmbilPathFile("User.txt");
            if (File.Exists(Fileuser))
            {
                string[] datauser = File.ReadAllLines(Fileuser);
                foreach (string baris in datauser)
                {
                    if (string.IsNullOrWhiteSpace(baris)) continue;
                    string[] part = baris.Split('|');
                    if (part.Length >= 4)
                    {
                        users.Add(part);
                    }

                }
            }
            return users;
        }
        public static string Login(string username, string password)
        {
            List<string[]> loginkan = SpilUser();
            string tumbal = "Gagal";
            foreach (string[] detailuser in loginkan)
            {
                if (detailuser[1].Trim() == username && detailuser[3].Trim() == password && detailuser[2].Trim().ToUpper()== "ADMIN")
                {
                    tumbal = "Admin";
                    return tumbal;
                }
                else if (detailuser[1].Trim() == username && detailuser[3].Trim() == password && detailuser[2].Trim().ToUpper() == "KASIR")
                {
                    tumbal = "Kasir";
                    return tumbal;
                }
                else if (detailuser[1].Trim() == username && detailuser[3].Trim() == password && detailuser[2].Trim().ToUpper() == "PENGELOLA GUDANG")
                {
                    tumbal = "Gudang";
                    return tumbal;
                }
                else
                {
                    tumbal = "Gagal";
                }
            }
            return tumbal;
        }
        public static Dictionary<string, Dictionary<string, Barang>> SpilStok(string Job)
        {
            Dictionary<string, Dictionary<string, Barang>> stok = new();
            string Filestoknya = AmbilPathFile("StokBarang.txt");
            if (File.Exists(Filestoknya))
            {
                string[] datanya = File.ReadAllLines(Filestoknya);
                foreach (string baris in datanya)
                {
                    if (string.IsNullOrWhiteSpace(baris)) continue;
                    string[] part = baris.Split('|');

                    string kat = part[0].Trim();
                    string aidi = part[1].Trim();
                    string nama = part[2].Trim();
                    int stok_jml = int.Parse(part[3].Trim());
                    long harga = long.Parse(part[4].Trim());
                    int stok_min = int.Parse(part[5].Trim());

                    int aktif = part.Length >= 7 ? int.Parse(part[6].Trim()) : 1;
                    if (Job != "ADMIN" && Job!="EXC" && aktif == 0 || Job=="EXC" && aktif==1)
                    {
                        continue;
                    }
                    if (!stok.ContainsKey(kat))
                    {
                        stok[kat] = new Dictionary<string, Barang>();
                    }
                    stok[kat][aidi] = new Barang
                    {
                        NamaBarang = nama,
                        Stok = stok_jml,
                        Harga = harga,
                        StokMinimum = stok_min,
                        Kondisi = aktif
                    };
                }
            }
            return stok;
        }
        public static Dictionary<string, string> SpilKategori()
        {
            Dictionary<string, string> kategori = new Dictionary<string, string>();
            string filekategorinya = AmbilPathFile("Kategori.txt");
            if (File.Exists(filekategorinya))
            {
                string[] datakategorinya = File.ReadAllLines(filekategorinya);
                foreach (string baris in datakategorinya)
                {
                    if (string.IsNullOrWhiteSpace(baris))
                    {
                        continue;
                    }
                    string[] part = baris.Split('|');
                    if (part.Length < 2)
                    {
                        continue;
                    }
                    string namakat = part[0].Trim().ToLower();
                    string inisial = part[1].Trim().ToUpper();
                    if (namakat.Length == 0 || inisial.Length == 0)
                    {
                        continue;
                    }
                    kategori[namakat] = inisial;
                }
            }
            return kategori;
        }
        public static void simpanstok(Dictionary<string, Dictionary<string, Barang>> data)
        {
            using (StreamWriter file = new StreamWriter(AmbilPathFile("StokBarang.txt")))
            {
                foreach (var kategori in data)
                {
                    foreach (var barang in kategori.Value)
                    {
                        Barang detail = barang.Value;
                        file.WriteLine($"{kategori.Key}|{barang.Key}|{detail.NamaBarang}|{detail.Stok}|{detail.Harga}|{detail.StokMinimum}|{detail.Kondisi}");
                    }
                }
            }
        }
        public static string TambahBarang(bool kategoriBaru, string namaKategori, string inisialBaru, string namaBarang, int stokAwal, long harga, int stokMinimum)
        {
            namaKategori = namaKategori.Trim().ToLower();
            inisialBaru = inisialBaru.Trim().ToUpper();
            namaBarang = namaBarang.Trim();
            string pathKategori = AmbilPathFile("Kategori.txt");
            if (!File.Exists(pathKategori))
            {
                return "File Kategori.txt tidak ditemukan!";
            }
            Dictionary<string, string> kategori = SpilKategori();
            string inisial;

            if (kategoriBaru)
            {
                if (kategori.ContainsKey(namaKategori))
                {
                    inisial = kategori[namaKategori];
                }
                else
                {
                    if (inisialBaru.Length == 0)
                    {
                        return "Inisial tidak boleh kosong!";
                    }
                    foreach (string kode in kategori.Values)
                    {
                        if (kode == inisialBaru)
                        {
                            return "Inisial tersebut sudah digunakan!";
                        }
                    }
                    File.AppendAllText(pathKategori, $"{namaKategori}|{inisialBaru}|{Environment.NewLine}");
                    inisial = inisialBaru;
                }
            }
            else
            {
                if (!kategori.ContainsKey(namaKategori))
                {
                    return "Nama Kategori tidak valid/tidak terdaftar!";
                }
                inisial = kategori[namaKategori];
            }
            Dictionary<string, Dictionary<string, Barang>> stok = SpilStok("ADMIN");
            int maksID = 0;
            if (stok.ContainsKey(namaKategori))
            {
                foreach (string idLama in stok[namaKategori].Keys)
                {
                    if (idLama.Length <= inisial.Length)
                    {
                        continue;
                    }
                    string bagianAngka = idLama.Substring(inisial.Length);
                    if (int.TryParse(bagianAngka, out int angka))
                    {
                        if (angka > maksID)
                        {
                            maksID = angka;
                        }
                    }
                }
            }
            string idBaru = inisial + (maksID + 1).ToString("D3");
            if (!stok.ContainsKey(namaKategori))
            {
                stok[namaKategori] = new Dictionary<string, Barang>();
            }
            stok[namaKategori][idBaru] = new Barang
            {
                NamaBarang = namaBarang,
                Stok = stokAwal,
                Harga = harga,
                StokMinimum = stokMinimum,
                Kondisi = 1
            };
            simpanstok(stok);
            return $"Barang berhasil ditambahkan! ID Barang: {idBaru}";
        }
        public static bool HapusUser(string id)
        {
            string filenya = AmbilPathFile("User.txt");
            if (!File.Exists(filenya))
            {
                return false;
            }
            List<string> dataUser = new();
            bool ditemukan = false;
            foreach (string baris in File.ReadAllLines(filenya))
            {
                if (string.IsNullOrWhiteSpace(baris))
                {
                    dataUser.Add(baris);
                    continue;
                }
                string[] part = baris.Split('|');
                if (part[0].Trim() == id.Trim())
                {
                    ditemukan = true;
                    continue;
                }
                dataUser.Add(baris);
            }
            if (!ditemukan)
            {
                return false;
            }
            File.WriteAllLines(filenya, dataUser);
            return true;
        }
        public static string TambahUser(string username, string password, string role, out string idbaru)
        {
            idbaru = "";
            username = username.Trim();
            password = password.Trim();
            role = role.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                return "Semua kolom harus diisi!";
            }
            if (username.Contains("|") || password.Contains("|"))
            {
                return "Nama dan Password tidak boleh mengandung '|'";
            }
            string path = AmbilPathFile("User.txt");
            List<string[]> users = SpilUser();
            bool already;
            do
            {
                idbaru = Random.Shared.Next(100000, 1000000).ToString();
                already = false;

                foreach (string[] user in users)
                {
                    if (user[0].Trim() == idbaru)
                    {
                        already = true;
                        break;
                    }
                }
            } while (already);
            string isiFile = File.Exists(path)
                ? File.ReadAllText(path)
                : "";

            string newlineAwal = "";

            if (isiFile.Length > 0 &&
                !isiFile.EndsWith("\n") &&
                !isiFile.EndsWith("\r"))
            {
                newlineAwal = Environment.NewLine;
            }

            File.AppendAllText(
                path,
                $"{newlineAwal}{idbaru}|{username}|{role}|{password}|1{Environment.NewLine}"
            ); return "User berhasil ditambahkan!";
        }
        public static string EditUser(string id, string username, string password, string role, int kondisi)
        {
            id = id.Trim();
            username = username.Trim();
            password = password.Trim();
            role = role.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                return "Seemua kolom harus diisi!";
            }
            if (username.Contains("|") || password.Contains("|"))
            {
                return "Nama dan Password tidak boleh meengandung '|";
            }

            string path = AmbilPathFile("User.txt");
            if (!File.Exists(path)) return "User tidak ditemukan";
            var lines = File.ReadAllLines(path);
            bool ditemukan = false;
            List<string> updatedLines = new List<string>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    updatedLines.Add(line);
                    continue;
                }

                string[] parts = line.Split('|');
                if (parts.Length >= 4 && parts[0].Trim() == id)
                {
                    ditemukan = true;
                    updatedLines.Add($"{id}|{username}|{role}|{password}|{kondisi}");
                }
                else
                {
                    updatedLines.Add(line);
                }
            }

            if (!ditemukan)
            {
                return "User tidak ditemukan";
            }

            File.WriteAllLines(path, updatedLines);
            return "User berhasil diedit";
        }
    }
}
