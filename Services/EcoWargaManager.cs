using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using EcoWarga.Exceptions;
using EcoWarga.Interfaces;
using EcoWarga.Models;

namespace EcoWarga.Services
{
    public class EcoWargaManager : IValidasiData, IPersistensiData, ILaporan
    {
        private readonly List<Nasabah> _daftarNasabah = new();
        private readonly List<LayananSampah> _daftarLayanan = new();
        private int _counterTransaksi = 0;

        public const string FileTransaksiDefault = "data_transaksi.csv";
        public const string FileLogDefault = "log_aplikasi.txt";

        public IReadOnlyList<Nasabah> DaftarNasabah => _daftarNasabah;
        public IReadOnlyList<LayananSampah> DaftarLayanan => _daftarLayanan;


        public bool ValidasiBerat(double berat, out string pesanKesalahan)
        {
            if (berat <= 0)
            {
                pesanKesalahan = "Berat harus berupa angka lebih dari 0.";
                return false;
            }
            pesanKesalahan = string.Empty;
            return true;
        }

        public bool ValidasiNasabah(string idNasabah, string nama, string alamat, out string pesanKesalahan)
        {
            if (string.IsNullOrWhiteSpace(idNasabah) ||
                string.IsNullOrWhiteSpace(nama) ||
                string.IsNullOrWhiteSpace(alamat))
            {
                pesanKesalahan = "ID nasabah, nama, dan alamat tidak boleh kosong.";
                return false;
            }
            pesanKesalahan = string.Empty;
            return true;
        }

        public bool ValidasiIdTransaksiUnik(string idTransaksi)
        {
            return !_daftarLayanan.Any(l =>
                l.IdTransaksi.Equals(idTransaksi, StringComparison.OrdinalIgnoreCase));
        }


        public Nasabah TambahNasabah(string idNasabah, string nama, string alamat)
        {
            if (!ValidasiNasabah(idNasabah, nama, alamat, out string pesan))
                throw new ArgumentException(pesan);

            if (_daftarNasabah.Any(n => n.IdNasabah.Equals(idNasabah.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"ID nasabah '{idNasabah}' sudah terdaftar.");

            var nasabah = new Nasabah(idNasabah, nama, alamat);
            _daftarNasabah.Add(nasabah);
            TulisLog($"Nasabah baru ditambahkan: {nasabah.IdNasabah} - {nasabah.Nama}");
            return nasabah;
        }

        public Nasabah? CariNasabahById(string idNasabah)
        {
            return _daftarNasabah.FirstOrDefault(n =>
                n.IdNasabah.Equals(idNasabah.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private string GenerateIdTransaksi()
        {
            string id;
            do
            {
                _counterTransaksi++;
                id = "TRX" + _counterTransaksi.ToString("D4", CultureInfo.InvariantCulture);
            } while (!ValidasiIdTransaksiUnik(id));
            return id;
        }

        public SetoranLangsung CatatSetoranLangsung(string idNasabah, JenisSampah jenis, double berat)
        {
            var nasabah = CariNasabahById(idNasabah)
                ?? throw new ArgumentException($"Nasabah dengan ID '{idNasabah}' tidak ditemukan.");

            if (!ValidasiBerat(berat, out string pesan))
                throw new BeratTidakValidException(pesan);

            string idTransaksi = GenerateIdTransaksi();
            var layanan = new SetoranLangsung(idTransaksi, nasabah, jenis, berat);
            _daftarLayanan.Add(layanan);
            nasabah.TotalPoin += layanan.HitungPoin();
            TulisLog($"Setoran langsung dicatat: {layanan.IdTransaksi} - {nasabah.IdNasabah} - {jenis} {berat} kg");
            return layanan;
        }

        public PenjemputanRumah CatatPenjemputanRumah(string idNasabah, JenisSampah jenis, double berat)
        {
            var nasabah = CariNasabahById(idNasabah)
                ?? throw new ArgumentException($"Nasabah dengan ID '{idNasabah}' tidak ditemukan.");

            if (!ValidasiBerat(berat, out string pesan))
                throw new BeratTidakValidException(pesan);

            string idTransaksi = GenerateIdTransaksi();
            var layanan = new PenjemputanRumah(idTransaksi, nasabah, jenis, berat);
            _daftarLayanan.Add(layanan);
            nasabah.TotalPoin += layanan.HitungPoin();
            TulisLog($"Penjemputan rumah dicatat: {layanan.IdTransaksi} - {nasabah.IdNasabah} - {jenis} {berat} kg");
            return layanan;
        }

        public void TampilkanSemuaLayanan()
        {
            if (_daftarLayanan.Count == 0)
            {
                Console.WriteLine("Belum ada data layanan.");
                return;
            }

            foreach (LayananSampah layanan in _daftarLayanan)
            {
                Console.WriteLine(layanan.TampilkanRingkasan());
            }
        }

        public List<LayananSampah> CariTransaksi(string kueri)
        {
            kueri = kueri.Trim();
            return _daftarLayanan.Where(l =>
                l.IdTransaksi.Equals(kueri, StringComparison.OrdinalIgnoreCase) ||
                l.Nasabah.IdNasabah.Equals(kueri, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public bool UbahStatusLayanan(string idTransaksi, StatusLayanan statusBaru)
        {
            var layanan = _daftarLayanan.FirstOrDefault(l =>
                l.IdTransaksi.Equals(idTransaksi.Trim(), StringComparison.OrdinalIgnoreCase));

            if (layanan == null)
                return false;

            layanan.StatusLayanan = statusBaru;
            TulisLog($"Status layanan {layanan.IdTransaksi} diubah menjadi {statusBaru}");
            return true;
        }


        public void SimpanData(List<LayananSampah> daftarLayanan, string pathFile)
        {
            StreamWriter? writer = null;
            try
            {
                writer = new StreamWriter(pathFile, append: false);
                writer.WriteLine("Tipe;IdTransaksi;IdNasabah;Nama;Alamat;JenisSampah;Berat;Insentif;Poin;Status;Tanggal");
                foreach (LayananSampah layanan in daftarLayanan)
                {
                    writer.WriteLine(layanan.ToCsvLine());
                }
                Console.WriteLine($"Data berhasil disimpan ke '{pathFile}' ({daftarLayanan.Count} transaksi).");
                TulisLog($"Data transaksi disimpan ke file '{pathFile}' ({daftarLayanan.Count} baris).");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Gagal menyimpan data ke file: {ex.Message}");
                TulisLog($"ERROR saat menyimpan data: {ex.Message}", error: true);
            }
            finally
            {
                writer?.Close();
            }
        }

        public List<string> BacaData(string pathFile)
        {
            var hasil = new List<string>();
            StreamReader? reader = null;
            try
            {
                if (!File.Exists(pathFile))
                {
                    Console.WriteLine($"Berkas '{pathFile}' belum ada. Simpan data terlebih dahulu.");
                    return hasil;
                }

                reader = new StreamReader(pathFile);
                string? baris;
                bool lewatiHeader = true;
                while ((baris = reader.ReadLine()) != null)
                {
                    if (lewatiHeader) { lewatiHeader = false; continue; }
                    if (!string.IsNullOrWhiteSpace(baris))
                        hasil.Add(baris);
                }
                TulisLog($"Data berhasil dibaca kembali dari file '{pathFile}' ({hasil.Count} baris).");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Gagal membaca data dari file: {ex.Message}");
                TulisLog($"ERROR saat membaca data: {ex.Message}", error: true);
            }
            finally
            {
                reader?.Close();
            }
            return hasil;
        }


        public void CetakLaporanRingkas(List<LayananSampah> daftarLayanan)
        {
            int jumlahTransaksi = daftarLayanan.Count;
            double totalBerat = daftarLayanan.Sum(l => l.Berat);
            double totalInsentif = daftarLayanan.Sum(l => l.HitungInsentif());
            int totalPoin = daftarLayanan.Sum(l => l.HitungPoin());
            var budayaId = CultureInfo.GetCultureInfo("id-ID");

            Console.WriteLine("===== LAPORAN RINGKAS ECOWARGA =====");
            Console.WriteLine($"Jumlah transaksi : {jumlahTransaksi}");
            Console.WriteLine($"Total berat      : {totalBerat:0.##} kg");
            Console.WriteLine($"Total insentif   : Rp{totalInsentif.ToString("N0", budayaId)}");
            Console.WriteLine($"Total poin       : {totalPoin}");
            Console.WriteLine("=====================================");
        }


        public void TulisLog(string pesan, bool error = false)
        {
            try
            {
                using var writer = new StreamWriter(FileLogDefault, append: true);
                string label = error ? "ERROR" : "INFO";
                writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{label}] {pesan}");
            }
            catch (IOException)
            {
                Console.WriteLine("Peringatan: gagal menulis ke log_aplikasi.txt.");
            }
        }
    }
}
