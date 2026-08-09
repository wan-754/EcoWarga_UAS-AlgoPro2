using System;
using System.Collections.Generic;
using EcoWarga.Exceptions;
using EcoWarga.Models;
using EcoWarga.Services;

namespace EcoWarga
{
    internal static class Program
    {
        private static readonly EcoWargaManager Manager = new();

        private static void Main()
        {
            Console.WriteLine("=====================================================");
            Console.WriteLine("   ECOWARGA - SISTEM BANK SAMPAH DIGITAL KELURAHAN   ");
            Console.WriteLine("=====================================================");
            Manager.TulisLog("Aplikasi EcoWarga dijalankan.");

            bool berjalan = true;
            while (berjalan)
            {
                TampilkanMenu();
                int pilihan = InputHelper.BacaPilihanMenu("Pilih menu: ", 0, 9);

                try
                {
                    switch (pilihan)
                    {
                        case 1: TambahNasabah(); break;
                        case 2: CatatSetoranLangsung(); break;
                        case 3: CatatPenjemputanRumah(); break;
                        case 4: TampilkanSemuaLayanan(); break;
                        case 5: CariTransaksi(); break;
                        case 6: UbahStatusLayanan(); break;
                        case 7: SimpanKeFile(); break;
                        case 8: BacaDariFile(); break;
                        case 9: TampilkanLaporan(); break;
                        case 0:
                            berjalan = false;
                            Console.WriteLine("Terima kasih telah menggunakan EcoWarga. Sampai jumpa!");
                            Manager.TulisLog("Aplikasi EcoWarga ditutup dengan aman oleh pengguna.");
                            break;
                    }
                }
                catch (BeratTidakValidException ex)
                {
                    Console.WriteLine($"Kesalahan berat: {ex.Message}");
                    Manager.TulisLog($"BeratTidakValidException: {ex.Message}", error: true);
                }
                catch (MinimumPenjemputanException ex)
                {
                    Console.WriteLine($"Penjemputan tidak dapat diproses: {ex.Message}");
                    Manager.TulisLog($"MinimumPenjemputanException: {ex.Message}", error: true);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Data tidak valid: {ex.Message}");
                    Manager.TulisLog($"ArgumentException: {ex.Message}", error: true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Terjadi kesalahan tak terduga: {ex.Message}");
                    Manager.TulisLog($"UNEXPECTED ERROR: {ex.Message}", error: true);
                }

                if (berjalan)
                {
                    Console.WriteLine();
                    Console.WriteLine("Tekan ENTER untuk kembali ke menu...");
                    Console.ReadLine();
                }
            }
        }

        private static void TampilkanMenu()
        {
            Console.WriteLine();
            Console.WriteLine("---------------------- MENU ----------------------");
            Console.WriteLine("1. Tambah data nasabah");
            Console.WriteLine("2. Catat setoran langsung");
            Console.WriteLine("3. Catat penjemputan rumah");
            Console.WriteLine("4. Tampilkan seluruh layanan");
            Console.WriteLine("5. Cari transaksi (ID transaksi / ID nasabah)");
            Console.WriteLine("6. Ubah status layanan");
            Console.WriteLine("7. Simpan data ke file");
            Console.WriteLine("8. Baca data dari file");
            Console.WriteLine("9. Tampilkan laporan ringkas");
            Console.WriteLine("0. Keluar");
            Console.WriteLine("----------------------------------------------------");
        }

        private static void TambahNasabah()
        {
            Console.WriteLine("--- Tambah Data Nasabah ---");
            string id = InputHelper.BacaStringWajib("ID Nasabah: ");
            string nama = InputHelper.BacaStringWajib("Nama: ");
            string alamat = InputHelper.BacaStringWajib("Alamat: ");

            var nasabah = Manager.TambahNasabah(id, nama, alamat);
            Console.WriteLine($"Nasabah berhasil ditambahkan: {nasabah}");
        }

        private static void CatatSetoranLangsung()
        {
            Console.WriteLine("--- Catat Setoran Langsung ---");
            string idNasabah = InputHelper.BacaStringWajib("ID Nasabah: ");
            JenisSampah jenis = InputHelper.BacaJenisSampah();
            double berat = InputHelper.BacaBerat("Berat (kg): ");

            var layanan = Manager.CatatSetoranLangsung(idNasabah, jenis, berat);
            Console.WriteLine("Setoran langsung berhasil dicatat:");
            Console.WriteLine(layanan.TampilkanRingkasan());
        }

        private static void CatatPenjemputanRumah()
        {
            Console.WriteLine("--- Catat Penjemputan Rumah ---");
            string idNasabah = InputHelper.BacaStringWajib("ID Nasabah: ");
            JenisSampah jenis = InputHelper.BacaJenisSampah();
            double berat = InputHelper.BacaBerat("Berat (kg, minimum 2 kg): ");

            var layanan = Manager.CatatPenjemputanRumah(idNasabah, jenis, berat);
            Console.WriteLine("Penjemputan rumah berhasil dicatat:");
            Console.WriteLine(layanan.TampilkanRingkasan());
        }

        private static void TampilkanSemuaLayanan()
        {
            Console.WriteLine("--- Seluruh Layanan ---");
            Manager.TampilkanSemuaLayanan();
        }

        private static void CariTransaksi()
        {
            Console.WriteLine("--- Cari Transaksi ---");
            string kueri = InputHelper.BacaStringWajib("Masukkan ID Transaksi atau ID Nasabah: ");
            List<LayananSampah> hasil = Manager.CariTransaksi(kueri);

            if (hasil.Count == 0)
            {
                Console.WriteLine("Transaksi tidak ditemukan.");
                return;
            }

            foreach (var layanan in hasil)
                Console.WriteLine(layanan.TampilkanRingkasan());
        }

        private static void UbahStatusLayanan()
        {
            Console.WriteLine("--- Ubah Status Layanan ---");
            string idTransaksi = InputHelper.BacaStringWajib("ID Transaksi: ");
            StatusLayanan statusBaru = InputHelper.BacaStatusLayanan();

            bool berhasil = Manager.UbahStatusLayanan(idTransaksi, statusBaru);
            Console.WriteLine(berhasil
                ? $"Status transaksi {idTransaksi} berhasil diubah menjadi {statusBaru}."
                : $"Transaksi dengan ID '{idTransaksi}' tidak ditemukan.");
        }

        private static void SimpanKeFile()
        {
            Console.WriteLine("--- Simpan Data ke File ---");
            Manager.SimpanData(new List<LayananSampah>(Manager.DaftarLayanan), EcoWargaManager.FileTransaksiDefault);
        }

        private static void BacaDariFile()
        {
            Console.WriteLine("--- Baca Data dari File ---");
            List<string> baris = Manager.BacaData(EcoWargaManager.FileTransaksiDefault);

            if (baris.Count == 0)
            {
                Console.WriteLine("Tidak ada data yang dapat ditampilkan.");
                return;
            }

            Console.WriteLine("Tipe;IdTransaksi;IdNasabah;Nama;Alamat;JenisSampah;Berat;Insentif;Poin;Status;Tanggal");
            foreach (var b in baris)
                Console.WriteLine(b);
        }

        private static void TampilkanLaporan()
        {
            Manager.CetakLaporanRingkas(new List<LayananSampah>(Manager.DaftarLayanan));
        }
    }
}
