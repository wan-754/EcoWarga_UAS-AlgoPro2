using System;
using System.Globalization;
using EcoWarga.Models;

namespace EcoWarga.Services
{
    public static class InputHelper
    {
        public static string BacaStringWajib(string label)
        {
            while (true)
            {
                Console.Write(label);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("  -> Input tidak boleh kosong. Silakan ulangi.");
            }
        }

        public static double BacaBerat(string label)
        {
            while (true)
            {
                Console.Write(label);
                string? input = Console.ReadLine();
                try
                {
                    double berat = double.Parse(input ?? string.Empty, CultureInfo.InvariantCulture);
                    if (berat <= 0)
                    {
                        Console.WriteLine("  -> Berat harus lebih dari 0. Silakan ulangi.");
                        continue;
                    }
                    return berat;
                }
                catch (FormatException)
                {
                    Console.WriteLine("  -> Input bukan angka yang valid (contoh benar: 2.5). Silakan ulangi.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("  -> Angka terlalu besar. Silakan ulangi.");
                }
            }
        }

        public static JenisSampah BacaJenisSampah()
        {
            var nilai = Enum.GetValues<JenisSampah>();
            while (true)
            {
                Console.WriteLine("Pilih jenis sampah:");
                for (int i = 0; i < nilai.Length; i++)
                    Console.WriteLine($"  {i + 1}. {nilai[i]}");
                Console.Write("Pilihan: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int pilihan) && pilihan >= 1 && pilihan <= nilai.Length)
                {
                    return nilai[pilihan - 1];
                }
                Console.WriteLine("  -> Pilihan tidak valid. Silakan ulangi.\n");
            }
        }

        public static StatusLayanan BacaStatusLayanan()
        {
            var nilai = Enum.GetValues<StatusLayanan>();
            while (true)
            {
                Console.WriteLine("Pilih status layanan baru:");
                for (int i = 0; i < nilai.Length; i++)
                    Console.WriteLine($"  {i + 1}. {nilai[i]}");
                Console.Write("Pilihan: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int pilihan) && pilihan >= 1 && pilihan <= nilai.Length)
                {
                    return nilai[pilihan - 1];
                }
                Console.WriteLine("  -> Pilihan tidak valid. Silakan ulangi.\n");
            }
        }

        public static int BacaPilihanMenu(string label, int min, int max)
        {
            while (true)
            {
                Console.Write(label);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int pilihan) && pilihan >= min && pilihan <= max)
                    return pilihan;
                Console.WriteLine($"  -> Masukkan angka antara {min} dan {max}.");
            }
        }
    }
}
