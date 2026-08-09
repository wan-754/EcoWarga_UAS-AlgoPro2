using System;
using System.Collections.Generic;
using System.Globalization;
using EcoWarga.Exceptions;

namespace EcoWarga.Models
{
    public abstract class LayananSampah
    {
        protected static readonly Dictionary<JenisSampah, double> HargaDasar = new()
        {
            { JenisSampah.Plastik, 3500 },
            { JenisSampah.Kertas, 2000 },
            { JenisSampah.Logam, 8000 },
            { JenisSampah.Kaca, 1500 },
            { JenisSampah.Organik, 500 }
        };

        public string IdTransaksi { get; protected set; }
        public Nasabah Nasabah { get; protected set; }
        public JenisSampah JenisSampah { get; protected set; }
        public double Berat { get; protected set; }
        public DateTime Tanggal { get; protected set; }
        public StatusLayanan StatusLayanan { get; set; }

        protected LayananSampah(string idTransaksi, Nasabah nasabah, JenisSampah jenisSampah, double berat)
        {
            if (berat <= 0)
            {
                throw new BeratTidakValidException(
                    $"Berat harus lebih dari 0 kg. Nilai yang dimasukkan: {berat}.");
            }

            IdTransaksi = idTransaksi;
            Nasabah = nasabah;
            JenisSampah = jenisSampah;
            Berat = berat;
            Tanggal = DateTime.Now;
            StatusLayanan = StatusLayanan.Diajukan;
        }

        protected double HargaDasarPerKg => HargaDasar[JenisSampah];

        public abstract double HitungInsentif();

        public abstract string GetTipeLayanan();

        public int HitungPoin()
        {
            double insentif = HitungInsentif();
            return (int)Math.Floor(insentif / 1000.0) * 10;
        }

        protected static string FormatRupiah(double nilai)
        {
            var budayaId = CultureInfo.GetCultureInfo("id-ID");
            return "Rp" + nilai.ToString("N0", budayaId);
        }

        public virtual string TampilkanRingkasan()
        {
            return $"[{GetTipeLayanan(),-17}] ID:{IdTransaksi,-8} Nasabah:{Nasabah.Nama,-15} " +
                   $"Jenis:{JenisSampah,-8} Berat:{Berat,6:0.##} kg  Insentif:{FormatRupiah(HitungInsentif()),-12} " +
                   $"Poin:{HitungPoin(),-5} Status:{StatusLayanan,-10} Tanggal:{Tanggal:dd-MM-yyyy HH:mm}";
        }

        public string ToCsvLine()
        {
            return string.Join(";",
                GetTipeLayanan(),
                IdTransaksi,
                Nasabah.IdNasabah,
                Nasabah.Nama,
                Nasabah.Alamat,
                JenisSampah,
                Berat.ToString(CultureInfo.InvariantCulture),
                HitungInsentif().ToString(CultureInfo.InvariantCulture),
                HitungPoin(),
                StatusLayanan,
                Tanggal.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        }
    }
}
